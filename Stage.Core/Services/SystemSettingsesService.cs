using AutoMapper;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface ISystemSettingsesService
{
	Task<Response<SystemSettingsDTO>> Get();
	Task Update(SystemSettingsUpdateDTO update);
}

public class SystemSettingsesService : BaseService, ISystemSettingsesService
{
	public SystemSettingsesService(MasterDbContext context, IMapper mapper): base(context, mapper)
	{}

	public async Task<Response<SystemSettingsDTO>> Get()
	{
		var dto = await SystemSettings.GetDto(_context, _mapper);
		return new Response<SystemSettingsDTO>(dto, null, 200);
	}
	public async Task Update(SystemSettingsUpdateDTO update)
	{
		var entity = await SystemSettings.Get(_context, _mapper);
		_mapper.Map(update,entity);
		_context.Update(entity);
		await _context.SaveChangesAsync();
	}
}