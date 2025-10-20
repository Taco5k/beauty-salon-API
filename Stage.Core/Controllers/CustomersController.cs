using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Basic cruds
/// </summary>
public class CustomersController : BaseController
{
	private readonly ICustomersService _customersService;
	private readonly ICartsService _cartsService;
	private readonly PhoneNumberNormalizer _phoneNumberNormalizer;
	private readonly IQrSenderService _qrSenderService;

	public CustomersController(ICustomersService customersService, ICartsService cartsService, PhoneNumberNormalizer phoneNumberNormalizer, IQrSenderService qrSenderService)
	{
		_customersService = customersService;
		_cartsService = cartsService;
		_phoneNumberNormalizer = phoneNumberNormalizer;
		_qrSenderService = qrSenderService;
	}
	
	#region CRUDs
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    /// </remarks>
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
//	[Authorize]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<CustomerDTO>>>> GetAll([FromQuery] CustomerFilter filter) =>
		Ok(await _customersService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
    /// </remarks>
	//[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<CustomerDTO>>> GetById(Guid id) =>
		Ok(await _customersService.GetById(id));

	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
	/// </remarks>
	//[Authorize]
	[HttpPost]
	public async Task<ActionResult<Response<CustomerDTO>>> Create([FromBody] CustomerFormDTO form)
	{
		form.CreatorId = CurId;
		form.CreationType = CreationType.NORMAL_CRUD;
		
		if (form.Phone != null)
			form.Phone = _phoneNumberNormalizer.Normalize(form.Phone);
		if (form.PhoneCountryCode != null)
			form.PhoneCountryCode = _phoneNumberNormalizer.Normalize(form.PhoneCountryCode);
		
		return Ok(await _customersService.Create(form));
	}

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
    /// </remarks>
	//[Authorize]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	public async Task<IActionResult> Update([Required][FromBody] CustomerUpdateDTO update, Guid id)
	{
		update.Id = id;
		await _customersService.Update(update);
		
		return Ok();
	}

    /// <summary>
    /// Deletes an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin`
    /// 
    /// Enums
    /// ---
    /// Creation Type:
    /// - SEEDED = 0
    /// - NORMAL_CRUD = 2
    /// - BY_ANOTHER_FORM = 4
    ///
    /// Gender
    /// - MALE = 0
    /// - FEMALE = 1
    /// </remarks>
	//[Authorize(Roles = "super-admin,admin")]
	[HttpDelete("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Delete(Guid id)
	{
	    await _customersService.Delete(id);
	    return Ok();
	}
	#endregion

	#region Wallet

	/// <summary>
	/// Add amount to a customer wallet
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	/// </remarks>
	//[Authorize]
	[HttpPost("{id}/wallet/{amount}")]
	public async Task<IActionResult> AddToWallet(Guid id, decimal amount,ItemCategoryBelongsTo belongsTo=ItemCategoryBelongsTo.SALON,[FromQuery] bool? isAdvancePayment=false)
	{
		await _customersService.AddToWallet(id, amount,belongsTo, isAdvancePayment);
		return Ok();
	}

	/// <summary>
	/// Retrieves a paged list
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	///
	/// Enums
	/// ---
	/// Action
    /// - ADD = 0
    /// - PAY = 2
	/// </remarks>
	//[Authorize]
	[HttpGet("{id}/wallet/logs")]
	public async Task<ActionResult<CustomerWalletLogDTO>> GetWalletLogs(Guid id,
		[FromQuery] CustomerWalletLogFilter filter)
	{
		filter.CustomerId = id;
		return Ok(await _customersService.GetCustomerWalletLogs(filter));
	}
	#endregion

	#region Cart

	/// <summary>
	/// Retrieves the customer's active cart
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	///
    /// Enums
    /// ---
    /// State
    /// - PENDING = 0
    /// - PROCESSING = 2
    /// - INVOICE = 4
    /// - COMPLETED = 10
    /// - CANCELED = 12
	/// </remarks>
	//[Authorize]
	[HttpGet("{id}/cart")]
	public async Task<ActionResult<Response<CartDTO>>> GetCustomerCart(Guid id) =>
		Ok(await _cartsService.GetByCustomerId(id));
	
    /// <summary>
    /// Updates a customer's cart
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin` `Dep` `Rec`
    ///
    /// Notes:
    /// - To modify existing cart items; pass its `id` in its respected element.
    /// - To add new cart items; keep `id` null.
    /// - To remove existing cart items; don't send them in the array.
    /// - You can't add/remove/ items to a cart of state that isn't `PROCESSING`.
    /// - You can't modify the item id of a cart of state that isn't `PROCESSING`.
    ///
    /// Enums
    /// ---
    /// State
    /// - PENDING = 0
    /// - PROCESSING = 2
    /// - INVOICE = 4
    /// - COMPLETED = 10
    /// - CANCELED = 12
    /// </remarks>
	//[Authorize(Roles = "super-admin,admin,dep,rec")]
	[HttpPut("{id}/cart")]
	[ProducesResponseType(404)]
	public async Task<ActionResult<Response<CartDTO>>> Update([Required][FromBody] CartUpdateDTO update, Guid id)
	{
		update.CustomerId = id;
		update.ActorId = CurId;
		return Ok(await _cartsService.Update(update));
	}
	#endregion

	#region Whatsapp
	/// <summary>
	/// Sends a qr to the customers phone number
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	///
	/// Notes:
	/// - This feature is just a placeholder for now
	/// </remarks>
	//[Authorize]
	[HttpPost("{id}/send-sms")]
	public async Task<IActionResult> SendSms(Guid id)
	{
		await _qrSenderService.SendCustomerQr(id);
		return Ok();
	}

	#endregion

	#region Other

	/// <summary>
	/// Is phone taken
	/// </summary>
	/// Required Roles: `Any`
	//[Authorize]
	[HttpGet("is-phone-taken")]
	public async Task<ActionResult<Response<bool>>> IsPhoneTaken(string phone)
	{
		phone = phone.Normalize();
		return Ok(await _customersService.IsPhoneTaken(phone));
	}
	#endregion
	[HttpGet("CheckCustomerDebt")]
	public async Task<ActionResult<Response<CheckCustomerDebtDTO>>> CheckCustomerDebt(Guid customerId)
	{
		return Ok(await _customersService.CheckCustomerDebt(customerId));
	}
	[HttpGet("Wallet/DepositLogs")]
	public async Task<ActionResult<Response<PagedList<CustomerWalletLogDTO>>>> GetWalletDepositLogs([FromQuery] WalletDepositLogFilter filter)
	{
		return Ok(await _customersService.GetWalletDepositLogs(filter));
	}
} 