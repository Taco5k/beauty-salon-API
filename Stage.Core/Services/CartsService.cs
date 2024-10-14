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

public interface ICartsService
{
	Task<Response<PagedList<CartDTO>>> GetAll(CartFilter filter);
	Task<Response<CartDTO>> GetById(Guid id);
}

public class CartsService : BaseService, ICartsService
{
	public CartsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<CartDTO>>> GetAll(CartFilter filter)
	{
		var carts = await _context.Carts
			.WhereBaseFilter(filter)
			
			.Where(e => filter.ReservationId == null || e.ReservationId == filter.ReservationId)
			
			.Where(e => filter.State == null || e.State == filter.State)
			
			.OrderByCreationDate()
			.ProjectTo<CartDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<CartDTO>>(carts, null, 200);
	}

	public async Task<Response<CartDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<Cart, CartDTO>(id);
		return new Response<CartDTO>(dto, null, 200);
	}
}
