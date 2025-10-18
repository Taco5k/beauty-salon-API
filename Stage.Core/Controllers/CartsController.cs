using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.Entities;
using Stage.Core.Services;
using YourNamespace.Services;
using Task = DocumentFormat.OpenXml.Office2021.DocumentTasks.Task;

namespace Stage.Core.Controllers;

/// <summary>
/// Basic cruds and reservation carts OPS
/// </summary>
public class CartsController : BaseController
{
	private readonly ICartsService _cartsService;
	private readonly IQrSenderService _qrSenderService;
	private readonly IInvoiceExcelService _invoiceExcelService;

	public CartsController(ICartsService cartsService, IQrSenderService qrSenderService, IInvoiceExcelService invoiceExcelService)
	{
		_cartsService = cartsService;
		_qrSenderService = qrSenderService;
		_invoiceExcelService = invoiceExcelService;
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
	/// State
	/// - PENDING = 0
	/// - PROCESSING = 2
	/// - CLOSED = 3
	/// - INVOICE = 4
	/// - COMPLETED = 10
	/// - CANCELED = 12
	/// </remarks>
//	[Authorize]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<CartDTO>>>> GetAll([FromQuery] CartFilter filter) =>
		Ok(await _cartsService.GetAll(filter));

	/// <summary>
	/// Retrieves a single instance by its ID
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	///
	/// Enums
	/// ---
	/// State
	/// - PENDING = 0
	/// - PROCESSING = 2
	/// - CLOSED = 3
	/// - INVOICE = 4
	/// - COMPLETED = 10
	/// - CANCELED = 12
	/// </remarks>
//	[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<CartDTO>>> GetById(Guid id) =>
		Ok(await _cartsService.GetById(id));

	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin` `Rec`
	///
	/// Enums
	/// ---
	/// State
	/// - PENDING = 0
	/// - PROCESSING = 2
	/// - CLOSED = 3
	/// - INVOICE = 4
	/// - COMPLETED = 10
	/// - CANCELED = 12
	/// </remarks>
//	[Authorize(Roles = "super-admin,admin,rec")]
	[HttpPost]
	public async Task<ActionResult<Response<CustomerDTO>>> Create([Required] [FromBody] CartFormDTO form)
	{
		if (form.NewCustomer != null)
		{
			form.NewCustomer.CreatorId = CurId;
			form.NewCustomer.CreationType = CreationType.BY_ANOTHER_FORM;
		}

		return Ok(await _cartsService.Create(form));
	}

	/// <summary>
	/// Updates an instance by its ID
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
	[HttpPut("{id}")]
	[ProducesResponseType(404)]
	public async Task<ActionResult<Response<CartDTO>>> Update([Required] [FromBody] CartUpdateDTO update, Guid id)
	{
		update.Id = id;
		update.ActorId = CurId;
		return Ok(await _cartsService.Update(update));
	}

	#endregion

	#region Acts

	/// <summary>
	/// Acts upon a cart, such as converting it to an invoice
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin` `Rec`
	///
	/// Actions
	/// ---
	/// 1. Converting a cart of state `PROCESSING` to `CLOSED`
	/// ```
	/// {
	///     "action": 0
	/// }    
	/// ```
	/// 
	/// 2. Converting a cart of state `CLOSED` to `INVOICE`
	/// ```
	/// {
	///     "action": 1,
	///		"amountToPay": 1000,
	///		"amountToPayByWallet": 500
	/// }    
	/// ```
	/// 
	/// 3. Paying for a cart of state `INVOICE`
	/// ```
	/// {
	///		"action": 2,
	///		"amountToPay": 1000,
	///		"amountToPayByWallet": 500
	/// }
	/// ```
	///
	/// Enums
	/// ---
	/// State
	/// - PENDING = 0
	/// - PROCESSING = 2
	/// - CLOSED = 3
	/// - INVOICE = 4
	/// - COMPLETED = 10
	/// - CANCELED = 12
	///
	/// Action
	/// - SET_TO_INVOICE = 0 (Results in converting the cart from state `PENDING` to `INVOICE`, in which it won't be modifiable anymore and can only be paid)
	/// - PAY = 2 (Results in converting the cart from state `PENDING` to `INVOICE`, in which it won't be modifiable anymore and can only be paid)
	/// </remarks>
	// [Authorize(Roles = "super-admin,admin,rec")]
	[HttpPut("{id}/act")]
	public async Task<ActionResult<CartDTO>> Act([Required] [FromBody] CartActionForm actionForm, Guid id)
	{
		actionForm.Id = id;
		actionForm.ActorId = CurId;

		return Ok(await _cartsService.Act(actionForm));
	}

	#endregion

	#region Other

	/// <summary>
	/// Sets a discount for a cart item
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	/// </remarks>
	//[Authorize]
	[HttpPut("items/{id}/set-discount")]
	public async Task<IActionResult> SetDiscountToCartItem(Guid id, [FromBody] DiscountFormDTO form)
	{
		await _cartsService.SetDiscountToCartItem(new CartItemDiscountForm()
		{
			Id = id,
			Discount = form
		});
		return Ok();
	}

	#endregion

	#region Send Qr

	/// <summary>
	/// Sends the invoice qr and details
	/// </summary>
	/// <remarks>
	/// Required Roles: `Any`
	/// </remarks>
	//[Authorize]
	[HttpPost("{id}/send-sms")]
	public async Task<IActionResult> SendSms(Guid id)
	{
		await _qrSenderService.SendInvoiceQr(id);
		return Ok();
	}

	#endregion

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(Guid id)
	{
		await _cartsService.EmptyAndHideCart(id);
		return Ok();
	}

	[HttpGet("CartItems")]
	public async Task<ActionResult<Response<PagedList<CartItemDTO>>>> GetCartItems([FromQuery] CartItemFilter filter)
	{
		return Ok(await _cartsService.GetAllCartItems(filter));
	}

	[HttpGet("Invoices-Excel")]
	public async Task<ActionResult<string>> GetInvoicesExcel([FromQuery] InvoiceExcelFilter filter)
	{
		var excel= await _invoiceExcelService.ExportInvoicesToExcel(null,filter);
		if(excel.error != null)
		{
			return excel.error;
		}

		return excel.file;
	}
	
	
}
