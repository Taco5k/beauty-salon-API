using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface ICustomersService
{
	#region Cruds
	Task<Response<PagedList<CustomerDTO>>> GetAll(CustomerFilter filter);
	Task<Response<CustomerDTO>> GetById(Guid id);
	Task<Response<CustomerDTO>> Create(CustomerFormDTO form);
	Task Update(CustomerUpdateDTO update);
	Task Delete(Guid id);
	Task<bool> GenerateQrForCurrentCustomers();
	#endregion

	#region Wallet
	Task AddToWallet(Guid customerId, decimal amount,ItemCategoryBelongsTo belongsTo=ItemCategoryBelongsTo.SALON,bool? isAdvancedPayment = false);
	Task<Response<PagedList<CustomerWalletLogDTO>>> GetCustomerWalletLogs(CustomerWalletLogFilter filter);
	Task<Response<PagedList<WalletDepositLogDto>>> GetWalletDepositLogs(WalletDepositLogFilter filter);
	#endregion

	#region Erp
	Task SyncAll();
	#endregion

	#region Other
	Task<Response<bool>> IsPhoneTaken(string phone);
	Task<Response<CheckCustomerDebtDTO>> CheckCustomerDebt(Guid customerId);
	#endregion
}

public class CustomersService : BaseService, ICustomersService
{
	private readonly IHttpContextAccessor _httpContextAccessor;
	public CustomersService(MasterDbContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor): base(context, mapper)
	{
		_httpContextAccessor = httpContextAccessor;
	}

	#region CRUDs
	public async Task<Response<PagedList<CustomerDTO>>> GetAll(CustomerFilter filter)
	{
		var customers = await _context.Customers
			.WhereBaseFilter(filter)
			
			.Where(e => filter.CreatorId == null || e.CreatorId == filter.CreatorId)
			.Where(e => filter.CreatorName == null || e.Creator.Name.ToLower().Contains(filter.CreatorName))
			
			.Where(e => filter.GovernorateId == null || e.GovernorateId == filter.GovernorateId)
			.Where(e => filter.GovernorateName == null || e.Governorate.Name.ToLower().Contains(filter.GovernorateName))
			
			.Where(e => filter.CityId == null || e.CityId == filter.CityId)
			.Where(e => filter.CityName == null || e.City.Name.ToLower().Contains(filter.CityName))
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			.Where(e => filter.Phone == null || e.Phone.Contains(filter.Phone.ToLower()))
			.Where(e => filter.Email == null || e.Email.ToLower().Contains(filter.Email.ToLower()))
			
			.Where(e => filter.Gender == null || e.Gender == filter.Gender)
			
			.Where(e => filter.MinBirthdate == null || e.Birthdate >= filter.MinBirthdate)
			.Where(e => filter.MaxBirthdate == null || e.Birthdate <= filter.MaxBirthdate)
			.Where(e => filter.Type == null || e.Type == filter.Type)
			.Where(e => filter.NameOrPhone == null || e.Name.ToLower().Contains(filter.NameOrPhone) || e.Phone.ToLower().Contains(filter.NameOrPhone))
			
			.OrderByCreationDate()
			.ProjectTo<CustomerDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CustomerDTO>>(customers, null, 200);
	}

	public async Task<Response<CustomerDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<Customer, CustomerDTO>(id);
		return new Response<CustomerDTO>(dto, null, 200);
	}

	public async Task<Response<CustomerDTO>> Create(CustomerFormDTO form)
	{
		await _context.EnsureCustomerPhoneIsUnique(form.Phone);
		await _context.EnsureEntitiesIdsExists<CustomerTag>(form.TagsIds, "Customer tag ID not found");
		await _context.EnsureEntityExists<Governorate>(form.GovernorateId, "Governorate not found");
		await _context.EnsureEntityExists<City>(form.CityId, "Governorate not found");
		
		form.Serial = await _context.GetNextCustomerSerial();

		var customer = _mapper.Map<Customer>(form, opt => opt.Items["DbContext"] = _context);
		await _context.AddAsync(customer);
		//customer.FrappeId = await FrappeClient.Sync(_mapper.Map<CustomerDTOFrappe>(customer), "Customer");
		await _context.SaveChangesAsync();

		customer.Qr = await QrGenerator.GenAndSaveQr(customer.Id.ToString());
		_context.Update(customer);
		
		await _context.SaveChangesAsync();
		if(form.Wallet.Balance!=0 && form.Wallet.Balance!=null)
		{
			var transactionLog = new AllTransactionsLogs()
			{
				CustomerId =customer.Id,
				Amount = form.Wallet.Balance.Value,
				Type = AllTransactionsLogType.Deposit,
				BelongsTo = form.DepositBelongsTo
			};
			_context.Add(transactionLog);
			
			
			var ResaultCustomer= await _context.Customers
				.Include(e => e.Wallet)
				.FirstOrDefaultAsync(e => e.Id == customer.Id);
			await CustomerWalletLog.CaptureWalletActionAddLog(
				_httpContextAccessor.HttpContext.GetCurUserId().GetValueOrDefault(),
				ResaultCustomer.Wallet.Id,
				null,
				form.Wallet.Balance.Value,
				CustomerWalletLogAction.ADD,
				_context);
			
		}
		

		var dto = await _context.GetById<Customer, CustomerDTO>(customer.Id);

		return new Response<CustomerDTO>(dto, null, 200);
	}

	public async Task Update(CustomerUpdateDTO update)
	{
		await _context.EnsureEntitiesIdsExists<CustomerTag>(update.TagsIds, "Customer tag not found");
		await _context.EnsureEntityExists<Governorate>(update.GovernorateId, "Governorate not found");
		await _context.EnsureEntityExists<City>(update.CityId, "Governorate not found");
		
		var customer = await _context.GetOrException<Customer>(e =>
				e.Id == update.Id,
			i => i
				.Include(e => e.Tags)
			);

		if (customer.Phone != update.Phone)
		{
			await _context.EnsureCustomerPhoneIsUnique(update.Phone);
		}
		else
		{
			update.Phone = null;
		}
		
		_mapper.Map(update, customer, opts: opts => opts.Items["DbContext"] = _context);

		_context.Update(customer);
		// customer.FrappeId = await FrappeClient.Sync(
		// 	_mapper.Map<CustomerDTOFrappe>(customer),
		// 	"Customer",
		// 	customer.FrappeId
		// 	);
		_context.Update(customer);
		await _context.SaveChangesAsync();
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<Customer>(id);
	#endregion

	#region Wallet
	public async Task AddToWallet(Guid customerId, decimal amount,ItemCategoryBelongsTo belongsTo=ItemCategoryBelongsTo.SALON, bool? isAdvancedPayment = false)
	{
		var wallet = await _context.GetOrException<CustomerWallet>(
			e => e.CustomerId == customerId,
			"Customer not found");

		wallet.Balance += amount;
		_context.Update(wallet);
		await _context.SaveChangesAsync();

		#region Logs

		
		if(isAdvancedPayment == true)
		{
			var transactionLog = new AllTransactionsLogs()
			{
				Amount = amount,
				CustomerId = customerId,
				Type = AllTransactionsLogType.AdvancedPayment
			};
			_context.AllTransactionsLogs.Add(transactionLog);
			
		}
		else
		{
			var transactionLog = new AllTransactionsLogs()
			{
				Amount = amount,
				CustomerId = customerId,
				Type = AllTransactionsLogType.Deposit,
				BelongsTo = belongsTo
			};
			_context.AllTransactionsLogs.Add(transactionLog);
		}

		
		await _context.SaveChangesAsync();

		#endregion
	}

	public async Task<Response<PagedList<CustomerWalletLogDTO>>> GetCustomerWalletLogs(CustomerWalletLogFilter filter)
	{
		var dtos = await _context.CustomerWalletLogs
			.WhereBaseFilter(filter)
			
			.Where(e => filter.CustomerId == null || e.Wallet.CustomerId == filter.CustomerId)
			
			.OrderByCreationDate()
			.ProjectTo<CustomerWalletLogDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CustomerWalletLogDTO>>(dtos, null, 200);
	}

	public async Task SyncAll()
	{
		var customersToSync = await _context.Customers
			.Where(e => !e.IsDeleted)
			.Where(e => String.IsNullOrEmpty(e.FrappeId))
			.ToListAsync();
		foreach (var customer in customersToSync)
		{
			// customer.FrappeId = await FrappeClient.Sync(
			// 	_mapper.Map<CustomerDTOFrappe>(customer),
			// 	"Customer",
			// 	customer.FrappeId
			// );
			_context.Update(customer);
			await _context.SaveChangesAsync();
		}
	}

	public async Task<Response<bool>> IsPhoneTaken(string phone)
	{
		bool isTaken = await _context.Customers
			.AnyAsync(e => e.Phone == phone);
		return new Response<bool>(isTaken, null, 200);
	}

	#endregion
	public async Task<bool> GenerateQrForCurrentCustomers()
	{
		var customers = await _context.Customers
			.Where(c => c.Qr == null)
			.ToListAsync();

		foreach (var customer in customers)
		{
			customer.Qr = await QrGenerator.GenAndSaveQr(customer.Id.ToString());
			_context.Update(customer);
		}

		await _context.SaveChangesAsync();

		return true;



	}
	public async Task<Response<CheckCustomerDebtDTO>> CheckCustomerDebt(Guid customerId)
	{
		await _context.EnsureEntityExists<Customer>(customerId, "Customer not found");
		var customer = await _context.Customers
			.Include(e => e.Carts)
			.FirstOrDefaultAsync(e => e.Id == customerId);
		CheckCustomerDebtDTO dto = new CheckCustomerDebtDTO{CustomerId = customerId};
		var debtInvoices = customer.Carts
			.Where(e => e.State == CartState.UNPAID || e.State == CartState.INVOICE).ToList();

		if (debtInvoices.Count == 0)  return new Response<CheckCustomerDebtDTO>(dto, null, 200);
		dto.HasDebt = true;
		dto.DebtAmount = debtInvoices.Sum(e => e.PriceTotal.Value - e.PricePaid.Value);
		dto.Carts=_mapper.Map<List<CartDTOSimplified>>(debtInvoices);
		return new Response<CheckCustomerDebtDTO>(dto, null, 200);

	}
	public async Task<Response<PagedList<WalletDepositLogDto>>> GetWalletDepositLogs(WalletDepositLogFilter filter)
	{
		var dtos = await _context.AllTransactionsLogs
			.Include(e => e.Customer)
			.WhereBaseFilter(filter)
			.Where(e=>filter.BelongsTo==null|| filter.BelongsTo.Contains(e.BelongsTo.Value))
			.Where(e=>filter.FromDate==null || e.CreatedAt >= filter.FromDate)
			.Where(e=>filter.ToDate==null || e.CreatedAt <= filter.ToDate)
			.Where(e => filter.CustomerId == null || e.CustomerId == filter.CustomerId)
			.Where(e=>e.Type == AllTransactionsLogType.AdvancedPayment || e.Type == AllTransactionsLogType.Deposit)
			.Where(e => filter.IsAdvancedPayment == null  ||
			            e.Type == (filter.IsAdvancedPayment == true ? AllTransactionsLogType.AdvancedPayment : AllTransactionsLogType.Deposit))
			
			.OrderByCreationDate()
			.ProjectTo<WalletDepositLogDto>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<WalletDepositLogDto>>(dtos, null, 200);
	}
}