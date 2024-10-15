using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Razor.Hosting;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Models.DTOs;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IReservationTagsService
{
	Task<Response<PagedList<ReservationTagDTO>>> GetAll(ReservationTagFilter filter);
	Task<Response<ReservationTagDTO>> GetById(Guid id);
	Task<Response<ReservationTagDTO>> Create(ReservationTagFormDTO form);
	Task Update(ReservationTagUpdateDTO update);
	Task Delete(Guid id);
}

public class ReservationTagsService : BaseService, IReservationTagsService
{
	public ReservationTagsService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<PagedList<ReservationTagDTO>>> GetAll(ReservationTagFilter filter)
	{
		var reservationTags = await _context.ReservationTags
			.WhereBaseFilter(filter)
			
			.Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name.ToLower()))
			
			.OrderByCreationDate()
			.ProjectTo<ReservationTagDTO>(_mapper.ConfigurationProvider)
			.Paginate(filter);

		return new Response<PagedList<ReservationTagDTO>>(reservationTags, null, 200);
	}

	public async Task<Response<ReservationTagDTO>> GetById(Guid id)
	{
        var dto = await _context.GetByIdOrException<ReservationTag, ReservationTagDTO>(id);
		return new Response<ReservationTagDTO>(dto, null, 200);
	}

	public async Task<Response<ReservationTagDTO>> Create(ReservationTagFormDTO form)
	{
	    var dto = await _context.CreateWithMapper<ReservationTag,ReservationTagDTO>(form, _mapper);

		return new Response<ReservationTagDTO>(dto, null, 200);
	}

	public async Task Update(ReservationTagUpdateDTO update)
	{
	    await _context.UpdateWithMapperOrException<ReservationTag,ReservationTagUpdateDTO>(update, _mapper);
	}

	public async Task Delete(Guid id) =>
	    await _context.SoftDeleteOrException<ReservationTag>(id);
}
