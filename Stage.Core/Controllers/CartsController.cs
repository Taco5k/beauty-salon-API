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
/// Basic cruds and reservation carts OPS
/// </summary>
public class CartsController : BaseController
{
	private readonly ICartsService _cartsService;

	public CartsController(ICartsService cartsService)
	{
		_cartsService = cartsService;
	}
	
	#region CRUDs
	/// <summary>
	/// Creates a new instance
	/// </summary>
	/// <remarks>
	/// Required Roles: `Super Admin` `Admin` `Cashier` `Rec`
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
	[Authorize(Roles = "super-admin,admin,cashier,rec")]
	[HttpPost]
	public async Task<ActionResult<Response<CustomerDTO>>> Create([Required][FromBody] CartFormDTO form)
	{
		if (form.NewCustomer != null)
		{
			form.NewCustomer.CreatorId = CurId;
			form.NewCustomer.CreationType = CreationType.BY_ANOTHER_FORM;
		}
		return Ok(await _cartsService.Create(form));
	}
	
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
    /// - INVOICE = 4
    /// - COMPLETED = 10
    /// - CANCELED = 12
    /// </remarks>
	[Authorize]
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
    /// - INVOICE = 4
    /// - COMPLETED = 10
    /// - CANCELED = 12
    /// </remarks>
	[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<CartDTO>>> GetById(Guid id) =>
		Ok(await _cartsService.GetById(id));

    /// <summary>
    /// Updates an instance determined by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin` `Dep` `Cashier`
    ///
    /// Notes:
    /// - You can only update a cart of state `PROCESSING`, such as adding or removing items.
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
	[Authorize(Roles = "super-admin,admin,dep,cashier")]
	[HttpPut("{id}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> Update([Required][FromBody] CartUpdateDTO update, Guid id)
	{
		update.Id = id;

		await _cartsService.Update(update);
		
		return Ok();
	}
	#endregion

	#region Acts
    /// <summary>
    /// Acts upon a cart, such as converting it to an invoice
    /// </summary>
    /// <remarks>
    /// Required Roles: `Super Admin` `Admin` `Cashier`
    ///
    /// Actions
    /// ---
    /// 1. Converting a cart of state `PROCESSING` to `INVOICE`
    /// ```
    /// {
	///     "action": 0,
	///     "discount": {
	/// 	    "percentage": 0.3,
	/// 	    "amount": 100
	///     }
    /// }    
    /// ```
    /// 
    /// 2. Paying for a cart of state `INVOICE`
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
    /// - INVOICE = 4
    /// - COMPLETED = 10
    /// - CANCELED = 12
    ///
    /// Action
    /// - SET_TO_INVOICE = 0 (Results in converting the cart from state `PENDING` to `INVOICE`, in which it won't be modifiable anymore and can only be paid)
    /// - PAY = 2 (Results in converting the cart from state `PENDING` to `INVOICE`, in which it won't be modifiable anymore and can only be paid)
    /// </remarks>
    [Authorize(Roles = "super-admin,admin,cashier")]
    [HttpPut("{id}/act")]
	public async Task<IActionResult> Act([Required][FromBody] CartActionForm actionForm, Guid id)
	{
		actionForm.Id = id;

		await _cartsService.Act(actionForm);
			
		return Ok();
	}
	#endregion
}
