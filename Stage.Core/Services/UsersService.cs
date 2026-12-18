using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Extensions;
using Stage.Core.Data;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public interface IUsersService
{
    Task<Response<PagedList<UserDTO>>> GetAll(UserFilterDTO filter);
    Task<Response<UserDTO>> GetById(Guid id);
    Task<Response<UserDTO>> Create(UserFormDTO form);
    Task Update(UserUpdateDTO update);
    Task Delete(Guid id);

}

public class UsersService : BaseService, IUsersService
{
    public UsersService(MasterDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public async Task<Response<PagedList<UserDTO>>> GetAll(UserFilterDTO filter)
    {
        var users = await _context.Users
            .WhereBaseFilter(filter)
            
            .Where(e => filter.Role == null || e.Role == filter.Role)
            
            .Where(e => filter.Email == null || e.Email.ToLower().Contains(filter.Email))
            .Where(e => filter.Name == null || e.Name.ToLower().Contains(filter.Name))
            

            .OrderByCreationDate()
            .ProjectTo<UserDTO>(_mapper.ConfigurationProvider)
            .Paginate(filter);
        
        return new Response<PagedList<UserDTO>>(users, null, 200);
    }

    public async Task<Response<UserDTO>> GetById(Guid id)
    {
        var dto = await _context.GetByIdOrException<User, UserDTO>(id);
        return new Response<UserDTO>(dto, null, 200);
    }

    public async Task<Response<UserDTO>> Create(UserFormDTO form)
    {
        await _context.EnsureUserEmailIsUnique(form.Email);
        
        if (form.Role == StaticRole.SUPER_ADMIN)
            ErrResponseThrower.BadRequest("You can't create other super admins");

        var dto = await _context.CreateWithMapper<User, UserDTO>(form, _mapper);
        return new Response<UserDTO>(dto, null, 200);
    }

    public async Task Update(UserUpdateDTO update)
    {
        if (DemoGuard.IsDemoAccount(await _context.Users.FindAsync(update.Id)))
            ErrResponseThrower.BadRequest("Demo accounts can't be edited");
        await _context.UpdateWithMapperOrException<User,UserUpdateDTO>(update, _mapper);
    }

    public async Task Delete(Guid id)
    {
        if (DemoGuard.IsDemoAccount(await _context.Users.FindAsync(id)))
            ErrResponseThrower.BadRequest("Demo accounts can't be deleted");
        var userIsSuperAdmin = await _context.Users
            .AnyAsync(e => e.Id == id && e.Role == StaticRole.SUPER_ADMIN);
        if (userIsSuperAdmin)
            ErrResponseThrower.BadRequest("Deleting super admins is not premitted");
        
	    await _context.SoftDeleteOrException<User>(id);
    }
}