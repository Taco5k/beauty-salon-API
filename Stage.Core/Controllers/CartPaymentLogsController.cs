using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.ActionFilters;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Services;

namespace Stage.Core.Controllers;

/// <summary>
/// Read-Only
/// </summary>
public class CartPaymentLogsController : BaseController
{
	private readonly ICartPaymentLogsService _cartPaymentLogsService;

	public CartPaymentLogsController(ICartPaymentLogsService cartPaymentLogsService)
	{
		_cartPaymentLogsService = cartPaymentLogsService;
	}
	
	#region Read-Only
    /// <summary>
    /// Retrieves a paged list
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// Cart State
    /// - PENDING = 0,
    /// - PROCESSING = 2,
    /// - 
    /// - INVOICE = 4,
    /// - 
    /// - COMPLETED = 10,
    /// - CANCELED = 12
    /// </remarks>
	[Authorize]
	[TypeFilter(typeof(SoftDeleteAccessFilterActionFilter))]
	[HttpGet]
	public async Task<ActionResult<Response<PagedList<CartPaymentLogDTO>>>> GetAll([FromQuery] CartPaymentLogFilter filter) =>
		Ok(await _cartPaymentLogsService.GetAll(filter));

    /// <summary>
    /// Retrieves a single instance by its ID
    /// </summary>
    /// <remarks>
    /// Required Roles: `Any`
    ///
    /// Enums
    /// ---
    /// Cart State
    /// - PENDING = 0,
    /// - PROCESSING = 2,
    /// - 
    /// - INVOICE = 4,
    /// - 
    /// - COMPLETED = 10,
    /// - CANCELED = 12
    /// </remarks>
	[Authorize]
	[HttpGet("{id}")]
	public async Task<ActionResult<Response<CartPaymentLogDTO>>> GetById(Guid id) =>
		Ok(await _cartPaymentLogsService.GetById(id));
	#endregion
}
