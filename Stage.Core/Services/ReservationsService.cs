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
	Task<Response<PagedList<ReservationDTO>>> GetAll(ReservationFilter filter);
	Task<Response<ReservationDTO>> GetById(Guid id);
	Task<Response<ReservationDTO>> Create(ReservationFormDTO form);
	Task Update(ReservationUpdateDTO update);
	Task Delete(Guid id);

	Task Act(ReservationActionForm actionForm);
}

public class ReservationsService : BaseService, IReservationsService
{
	public ReservationsService(MasterDbContext context, IMapper mapper) : base(context, mapper)
	{
	}

	#region CRUDs

	public async Task<Response<PagedList<ReservationDTO>>> GetAll(ReservationFilter filter)
	{
		var reservations = await _context.Reservations
			.WhereBaseFilter(filter)
			
			.Where(e => filter.CreatorId == null || e.CreatorId == filter.CreatorId)
			.Where(e => filter.CustomerId == null || e.CustomerId == filter.CustomerId)
			
			.Where(e => filter.CustomerName == null || e.Customer.Name.ToLower().Contains(filter.CustomerName.ToLower()))
			
			.Where(e => filter.State == null || e.State == filter.State)
			.Where(e => filter.BelongsTo == null || e.BelongsTo == filter.BelongsTo)

			.Where(e => filter.MinDateStart == null || e.DateStart >= filter.MinDateStart)
			.Where(e => filter.MaxDateStart == null || e.DateStart <= filter.MaxDateStart)

			.Where(e => filter.MinDateEnd == null || e.DateEnd >= filter.MinDateEnd)
			.Where(e => filter.MaxDateEnd == null || e.DateEnd <= filter.MaxDateEnd)
			
			.OrderBy(e => filter.SortByStartDate ? e.DateStart : DateTime.MinValue)
			.ThenBy(e => filter.SortByEnd ? e.DateEnd : DateTime.MinValue)

			.OrderByCreationDate()
			.ProjectTo<ReservationDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<ReservationDTO>>(reservations, null, 200);
	}

	public async Task<Response<ReservationDTO>> GetById(Guid id)
	{
		var dto = await _context.GetByIdOrException<Reservation, ReservationDTO>(id);
		return new Response<ReservationDTO>(dto, null, 200);
	}

	public async Task<Response<ReservationDTO>> Create(ReservationFormDTO form)
	{
		await _context.EnsureEntitiesIdsExists<ReservationTag>(form.TagsIds, "Reservation tag not found");
		if (form.NewCustomer != null)
		{
			form.NewCustomer.CreationType = CreationType.BY_ANOTHER_FORM;
			var newCustomer = _mapper.Map<Customer>(form.NewCustomer, opt => opt.Items["DbContext"] = _context);
			await _context.AddAsync(newCustomer);
			await _context.SaveChangesAsync();
			form.CustomerId = newCustomer.Id;
		}
		await _context.EnsureEntityExists<Customer>(form.CustomerId.Value, "CUSTOMER_NOT_FOUND");
		
		form.Serial = await _context.GetNextReservationSerial();

		var reservation = _mapper.Map<Reservation>(form, opts => opts.Items["DbContext"] = _context);
		await _context.AddAsync(reservation);
		await _context.SaveChangesAsync();
		await ReservationLog.Capture(reservation.Id, form.CreatorId, _context);

		var dto = await _context.GetById<Reservation,ReservationDTO>(reservation.Id);
		return new Response<ReservationDTO>(dto, null, 200);
	}

	public async Task Update(ReservationUpdateDTO update)
	{
		await _context.EnsureEntitiesIdsExists<ReservationTag>(update.TagsIds, "Reservation tag not found");
		
		#region Stupid validation
		var reservation = await _context.GetByIdOrException<Reservation>(
			update.Id,
			includes: e => e.Include(e => e.Tags)
			);
		_mapper.Map(update, reservation, opts => opts.Items["DbContext"] = _context);
		if (reservation.DateEnd != null && reservation.DateEnd < reservation.DateStart)
			ErrResponseThrower.BadRequest("Reservation end date must be greater or equal to its start date");
		#endregion

		_context.Update(reservation);
		await _context.SaveChangesAsync();
	}

	public async Task Delete(Guid id) =>
		await _context.SoftDeleteOrException<Reservation>(id);

	#endregion

	public async Task Act(ReservationActionForm actionForm)
	{
		var reservation = await _context.GetByIdOrException<Reservation>(
			actionForm.Id,
			includes: e => e
				.Include(e => e.Cart)
				.ThenInclude(e => e.Items)
				.ThenInclude(e => e.Item)
				.ThenInclude(e => e.Discount)
			,"RESERVATION_NOT_FOUND");
		if (actionForm.Action == ReservationAction.CANCEL)
		{
			if (reservation.State != ReservationState.PENDING)
				ErrResponseThrower.BadRequest("This reservation is not pending");

			reservation.State = ReservationState.CANCELED;
			reservation.Cart.State = CartState.CANCELED;
			_context.Update(reservation);
			await _context.SaveChangesAsync();
		}
		else if (actionForm.Action == ReservationAction.SET_WAITING)
		{
			if (reservation.State != ReservationState.PENDING)
				ErrResponseThrower.BadRequest("This reservation is not pending");

			reservation.State = ReservationState.WAITING;
			_context.Update(reservation);
			await _context.SaveChangesAsync();
		}
		else if (actionForm.Action == ReservationAction.SET_PROCESSING)
		{
			if (reservation.State != ReservationState.PENDING && reservation.State != ReservationState.WAITING)
				ErrResponseThrower.BadRequest("This reservation is not pending nor waiting");

			reservation.State = ReservationState.PROCESSING;
			reservation.Cart.State = CartState.PROCESSING;
				
			_context.Update(reservation);
			await _context.SaveChangesAsync();
		}
		else if (actionForm.Action == ReservationAction.SET_DONE)
		{
			if (reservation.State == ReservationState.CANCELED)
				ErrResponseThrower.BadRequest("This reservation is canceled");

			reservation.State = ReservationState.DONE;
			_context.Update(reservation);
			await _context.SaveChangesAsync();
		}
		else
		{
			ErrResponseThrower.InternalServerErr("This action is not implemented yet");
		}
		
		await ReservationLog.Capture(reservation.Id, actionForm.ActorId, _context);
	}
}