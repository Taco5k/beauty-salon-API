using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IReservationsService
{
	#region CRUDs
	Task<ReservationResponse<PagedList<ReservationDTO>>> GetAll(ReservationFilter filter);
	Task<Response<ReservationDTO>> GetById(Guid id);
	Task<Response<ReservationDTO>> Create(ReservationFormDTO form,bool isBulk = false);
	Task Update(ReservationUpdateDTO update);
	Task Delete(Guid id);
	
	Task<Response<CustomerDTO>> CreateBulk(ReservationFormBulkDTO form);
	Task SetState(Guid reservationid, ReservationState state, Guid actorId);
	#endregion

	#region Other
	

	Task Excel(ReservationFilter filter);
	
	Task<List<EmployesReservationCountDTO>> GetEmployeesReservationsCount(ReservationCountFilter filter);
	Task<List<CategoriesReservationCountDTO>> GetCategoriesReservationsCount(ReservationCountFilter filter);

	#endregion
}

public class ReservationsService : BaseService, IReservationsService
{
	private readonly ICustomersService _customersService;
	private readonly IMasterHubService _masterHubService;
	private readonly IQrSenderService _qrSenderService;
	public ReservationsService(MasterDbContext context, IMapper mapper, ICustomersService customersService, IMasterHubService masterHubService, IQrSenderService qrSenderService) : base(context, mapper)
	{
		_customersService = customersService;
		_masterHubService = masterHubService;
		_qrSenderService = qrSenderService;
	}

	#region CRUDs

	public async Task<ReservationResponse<PagedList<ReservationDTO>>> GetAll(ReservationFilter filter)
	{
		var query = _context.Reservations
			.WhereBaseFilter(filter)
			
			.Where(e => filter.CreatorId == null || e.CreatorId == filter.CreatorId)
			.Where(e => filter.CustomerId == null || e.CustomerId == filter.CustomerId)
			.Where(e => filter.EmployeeId == null || e.EmployeeId == filter.EmployeeId)
			.Where(e => filter.ItemId == null || e.ItemId == filter.ItemId)
			
			.Where(e =>
				filter.ItemCategoryIds == null || !filter.ItemCategoryIds.Any() ||
				filter.ItemCategoryIds.Contains(e.Item.CategoryId) ||
				e.Item.Category.Parents.Any(p => filter.ItemCategoryIds.Contains(p.ParentId.Value)))

			.Where(e => filter.ItemCategoryDepth == null || 
			            (filter.ItemCategoryDepth == 0 && !e.Item.Category.Parents.Any(p => !p.IsDeleted)) || 
			            (filter.ItemCategoryDepth == 1 && e.Item.Category.Parents.Any(p => !p.IsDeleted)))
			.Include(e=>e.Customer)
			
			.Where(e => filter.CustomerName == null || e.Customer.Name.ToLower().Contains(filter.CustomerName.ToLower()))
			
			.Where(e => filter.State == null || e.State == filter.State)
			.Where(e => filter.BelongsTo == null || e.Item.Category.BelongsTo == filter.BelongsTo)

			.Where(e => filter.MinDateStart == null || e.DateStart >= filter.MinDateStart)
			.Where(e => filter.MaxDateStart == null || e.DateStart <= filter.MaxDateStart)

			.Where(e => filter.MinDateEnd == null || e.DateStart.AddMinutes(e.Duration.Value) >= filter.MinDateEnd)
			.Where(e => filter.MaxDateEnd == null ||  e.DateStart.AddMinutes(e.Duration.Value) <= filter.MaxDateEnd)
			
			.Where(e => filter.IsWedding == null || e.IsWedding == filter.IsWedding)
			
			.Where(e => filter.Referral == null || e.Referral == filter.Referral)
			.Include(e=>e.Item)
			.Where(e=>filter.ItemName==null||e.Item.Name.ToLower().Contains(filter.ItemName.ToLower()))
			.Include(e=>e.Employee) 
			.Where(e=>filter.EmployeeName==null||e.Employee.Name.ToLower().Contains(filter.EmployeeName.ToLower()))
			.OrderByDescending(e => 
				filter.SortByStartDate ? e.DateStart : 
				filter.SortByEnd ? e.DateStart.AddMinutes(e.Duration ?? 0) : 
				e.CreatedAt);
			
			var totalPrice=query.Sum(e=>e.Item!=null?e.Item.Price:0);

			 var reservations= await query.ProjectTo<ReservationDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);
		
		

		return new ReservationResponse<PagedList<ReservationDTO>>(reservations, null, 200,totalPrice);
	}

	public async Task<Response<ReservationDTO>> GetById(Guid id)
	{
		var dto = await _context.GetByIdOrException<Reservation, ReservationDTO>(id);
		return new Response<ReservationDTO>(dto, null, 200);
	}

	public async Task<Response<ReservationDTO>> Create(ReservationFormDTO form,bool isBulk = false)
	{
		await _context.EnsureEntityExists<Item>(form.ItemId, "Item not found");
		if (form.NewCustomer != null)
		{
			var newCustomer = await _customersService.Create(form.NewCustomer);
			form.CustomerId = newCustomer.Data.Id;
		}
		await _context.EnsureEntityExists<Customer>(form.CustomerId, "Customer not found");
		await _context.EnsureEntityExists<Employee>(form.EmployeeId, "Employee not found");
		
		form.Serial = await _context.GetNextReservationSerial();

		var reservation = _mapper.Map<Reservation>(form, opts => opts.Items["DbContext"] = _context);
		await _context.AddAsync(reservation);
		await _context.SaveChangesAsync();
		await ReservationLog.Capture(reservation.Id, form.CreatorId, _context);

		reservation.Qr = await QrGenerator.GenAndSaveQr(reservation.CustomerId.ToString());
		if (form.SendSms == true && !isBulk)
		{
			await _qrSenderService.SendReservationQr(reservation.Id);
			//await TexaClient
		}

		var dto = await _context.GetById<Reservation,ReservationDTO>(reservation.Id);
		return new Response<ReservationDTO>(dto, null, 200);
	}

	public async Task Update(ReservationUpdateDTO update)
	{
		await _context.EnsureEntityExists<Employee>(update.EmployeeId, "Employee not found");
		await _context.EnsureEntityExists<Item>(update.ItemId, "Item not found");
		
		
		var reservation = await _context.GetByIdOrException<Reservation>(update.Id);
		if(update.DateStart!=null) reservation.DateStart = update.DateStart.Value;
		if(update.Duration!=null && update.Duration!=reservation.Duration)
			update.DateEnd = reservation.DateStart.AddMinutes(update.Duration.Value);
		
	
		_mapper.Map(update, reservation, opts => opts.Items["DbContext"] = _context);

		_context.Update(reservation);
		await _context.SaveChangesAsync();
		
		await ReservationLog.Capture(reservation.Id, update.ActorId, _context);
		await _masterHubService.SendTableUpdate(TableUpdateType.RESERVATION);
	}

	public async Task Delete(Guid id)
	{
		await _context.SoftDeleteOrException<Reservation>(id);
		await _masterHubService.SendTableUpdate(TableUpdateType.RESERVATION);
	}
	
	public async Task<Response<CustomerDTO>> CreateBulk(ReservationFormBulkDTO form)
	{
		if (form.CustomerId == null && form.NewCustomer != null)
		{
			var newCustomer = await _customersService.Create(form.NewCustomer);
			form.CustomerId = newCustomer.Data.Id; // Assign the newly created CustomerId
		}

		// Map items to individual ReservationFormDTOs
		var reservations = form.Items.Select(item => new ReservationFormDTO
		{
			CreatorId = form.CreatorId,
			CustomerId = form.CustomerId,
			ItemId = item.ItemId,
			EmployeeId = item.EmployeeId,
			DateStart = item.DateStart,
			Duration = item.Duration,
			Notes = item.Notes,
			DateOfExit = item.DateOfExit,
			SendSms = item.SendSms,
			IsWedding = item.IsWedding
		});
		List<Guid> reservationsIds = new List<Guid>();

		// Process each reservation
		foreach (var reservationForm in reservations)
		{
			if (reservationForm.Duration.HasValue)
			{
				reservationForm.DateEnd = reservationForm.DateStart.AddMinutes(reservationForm.Duration.Value);
			}

			// Reuse the single reservation creation logic
			var reservationsObject=await Create(reservationForm,true);
			reservationsIds.Add(reservationsObject.Data.Id);
		}

		if(form.Items.Select(i=>i.SendSms).Any(e=>e==true))
		await _qrSenderService.SendBulkReservationQr(reservationsIds);
		
		
		await _masterHubService.SendTableUpdate(TableUpdateType.RESERVATION);

		var dto = await _context.GetById<Customer, CustomerDTO>(form.CustomerId.GetValueOrDefault());
		return new Response<CustomerDTO>(dto, null, 200);
	}

	public async Task SetState(Guid reservationid, ReservationState state, Guid actorId)
	{
		var reservation = await _context.GetByIdOrException<Reservation>(reservationid);
		reservation.State = state;
		switch (state)
		{
			case ReservationState.CONFIRMED:
				reservation.DateConfirmed = DateTime.UtcNow;
				break;
			case ReservationState.NOT_REACHED:
				reservation.DateNotReached = DateTime.UtcNow;
				break;
			case ReservationState.REACHED:
				reservation.DateReached = DateTime.UtcNow;
				break;
			case ReservationState.REACHED_LATE:
				reservation.DateReachedLate = DateTime.UtcNow;
				break;
			case ReservationState.DONE:
				reservation.DateDone = DateTime.UtcNow;
				break;
			case ReservationState.WAITING:
				reservation.DateWaiting = DateTime.UtcNow;
				break;
			case ReservationState.CANCELED :
				reservation.DateCanceled = DateTime.UtcNow;
				break;
			case ReservationState.PROCESSING:
				reservation.DateProcessing = DateTime.UtcNow;
				break;
			
		}
		_context.Update(reservation);
		await _context.SaveChangesAsync();
		await ReservationLog.Capture(reservation.Id, actorId, _context);
	}

	#endregion

	#region Other
	// public async Task Act(ReservationActionForm actionForm)
	// {
	// 	var reservation = await _context.GetByIdOrException<Reservation>(
	// 		actionForm.Id,
	// 		"RESERVATION_NOT_FOUND");
	// 	if (actionForm.Action == ReservationAction.CANCEL)
	// 	{
	// 		reservation.State = ReservationState.CANCELED;
	// 		reservation.DateCanceled = DateTime.UtcNow;
	// 		_context.Update(reservation);
	// 		await _context.SaveChangesAsync();
	// 	}
	// 	else if (actionForm.Action == ReservationAction.SET_WAITING)
	// 	{
	// 		reservation.State = ReservationState.WAITING;
	// 		reservation.DateWaiting = DateTime.UtcNow;
	// 		_context.Update(reservation);
	// 		await _context.SaveChangesAsync();
	// 	}
	// 	else if (actionForm.Action == ReservationAction.SET_PROCESSING)
	// 	{
	// 		reservation.State = ReservationState.PROCESSING;
	// 		reservation.DateProcessing = DateTime.UtcNow;
	// 		
	// 		_context.Update(reservation);
	// 		await _context.SaveChangesAsync();
	// 	}
	// 	else if (actionForm.Action == ReservationAction.SET_DONE)
	// 	{
	// 		reservation.State = ReservationState.DONE;
	// 		reservation.DateDone = DateTime.UtcNow;
	// 		_context.Update(reservation);
	// 		await _context.SaveChangesAsync();
	// 	}
	// 	else
	// 	{
	// 		ErrResponseThrower.InternalServerErr("This action is not implemented yet");
	// 	}
	// 	
	// 	await ReservationLog.Capture(reservation.Id, actionForm.ActorId, _context);
	// 	await _masterHubService.SendTableUpdate(TableUpdateType.RESERVATION);
	// }

	public async Task Excel(ReservationFilter filter)
	{
		var fileName = $"reservations_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
		var filePath = Path.Combine("wwwroot", "excels", fileName);

		var directory = Path.GetDirectoryName(filePath);
		if (!Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
		
        //TODO-FINISH
		//using (var workbook = ne)
	}
	#endregion
	public async Task<List<EmployesReservationCountDTO>> GetEmployeesReservationsCount(ReservationCountFilter filter)
	{
		var employees = await _context.Employees
			.Where(e => e.IsDeleted == false && e.ShowInReservationsCountStats == true)
			.ProjectTo<EmployesReservationCountDTO>(_mapper.ConfigurationProvider)
			.ToListAsync();

		foreach (var employee in employees)
		{
			employee.Count = await GetCount(filter,employeeId:employee.EmployeeId);
		}
		

		return employees.OrderByDescending(e => e.Count).ToList();
	}
	public async Task<List<CategoriesReservationCountDTO>> GetCategoriesReservationsCount(ReservationCountFilter filter)
	{
		var categories = await _context.ItemCategories
			.Where(e => e.IsDeleted == false&& e.ShowInReservationsCountStats == true)
			.Where(e=>e.Depth == 0)
			.ProjectTo<CategoriesReservationCountDTO>(_mapper.ConfigurationProvider)
			.ToListAsync();

		foreach (var category in categories)
		{
			category.Count = await GetCount(filter,categoryId:category.CategoryId);
		}
	

		return categories.OrderByDescending(c => c.Count).ToList();
	}
	
	private async Task<int> GetCount(ReservationCountFilter filter,Guid? employeeId = null,Guid? categoryId = null)
	{
		var count = await _context.Reservations
			.Where(e => (filter.MinDate == null || e.DateStart >= filter.MinDate) &&
			            (filter.MaxDate == null || e.DateStart <= filter.MaxDate))
			.Include(r=>r.Item)
			.ThenInclude(i=>i.Category)
			.ThenInclude(c=>c.Parents)
			.ThenInclude(p=>p.Parent)
		
			.Where(e => (employeeId== null || e.EmployeeId == employeeId)&&
				(categoryId == null || e.Item.Category.Parents.Any(p => p.Parent.Id == categoryId)))
			
			.CountAsync();
		return count;
	}
}