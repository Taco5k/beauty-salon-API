using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface ICartPaymentLogsService
{
	Task<Response<PagedList<CartPaymentLogDTO>>> GetAll(CartPaymentLogFilter filter);
	Task<Response<CartPaymentLogDTO>> GetById(Guid id);
}

public class CartPaymentLogsService : BaseService, ICartPaymentLogsService
{
	public CartPaymentLogsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<CartPaymentLogDTO>>> GetAll(CartPaymentLogFilter filter)
	{
		var cartPaymentLogs = await _context.CartPaymentLogs
			.WhereBaseFilter(filter)
			
			.Where(e => filter.CartId == null || e.CartId == filter.CartId)
			
			.Where(e => filter.MinPaidPrice == null || e.PricePaid <= filter.MinPaidPrice)
			.Where(e => filter.MaxPaidPrice == null || e.PricePaid >= filter.MaxPaidPrice)
			
			.OrderByCreationDate()
			.ProjectTo<CartPaymentLogDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CartPaymentLogDTO>>(cartPaymentLogs, null, 200);
	}

	public async Task<Response<CartPaymentLogDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<CartPaymentLog, CartPaymentLogDTO>(id);
		return new Response<CartPaymentLogDTO>(dto, null, 200);
	}
}
