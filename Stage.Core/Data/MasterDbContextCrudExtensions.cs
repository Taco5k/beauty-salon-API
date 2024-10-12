using System.Linq.Expressions;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Data;

public static class MasterDbContextCrudCreateExtensions
{
    public static async Task<TDto> CreateWithMapper<TEntity,TDto>(
        this MasterDbContext ctx,
        object form,
        IMapper mapper
    )
        where TEntity : BaseEntity
    {
        var entity = mapper.Map<TEntity>(form);
        await ctx.Set<TEntity>().AddAsync(entity);
        await ctx.SaveChangesAsync();

        var dto = await ctx.Set<TEntity>()
            .Where(e => e.Id == entity.Id)
            .ProjectTo<TDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        return dto;
    }
}

public static class MasterDbContextCrudReadExtensions
{
     public static async Task<T> GetOrException<T>(
         this MasterDbContext ctx,
         Expression<Func<T, bool>> predicate,
         string errMsgKey = null)
         where T : BaseEntity
     {
         return await ctx.GetOrException(predicate, null, errMsgKey);
     }
 
     public static async Task<T> GetOrException<T>(
         this MasterDbContext ctx,
         Expression<Func<T, bool>> predicate,
         Expression<Func<IQueryable<T>, IQueryable<T>>> includes,
         string errMsgKey = null)
         where T : BaseEntity
     {
         var query = ctx.Set<T>().Where(predicate).Where(e => !e.IsDeleted);
         
         if (includes != null)
         {
             query = includes.Compile()(query);
         }
 
         var entity = await query.FirstOrDefaultAsync();
         if (entity == null)
             ErrResponseThrower.NotFound(errMsgKey);
 
         return entity;
     }
 
     public static async Task<TDto> GetOrException<T, TDto>(
         this MasterDbContext ctx,
         Expression<Func<T, bool>> predicate,
         string errMsgKey = null)
         where T : BaseEntity
         where TDto : BaseDTO
     {
         var dto = await ctx.Set<T>()
             .Where(predicate)
             .Where(e => !e.IsDeleted)
             .ProjectTo<TDto>(ctx._mapper.ConfigurationProvider)
             .FirstOrDefaultAsync();

         if (dto == null)
             ErrResponseThrower.NotFound(errMsgKey);
 
         return dto;
     }
     
     public static async Task<T> GetByIdOrException<T>(
         this MasterDbContext ctx,
         Guid id,
         string errMsgKey = null)
         where T : BaseEntity
     {
         return await ctx.GetByIdOrException<T>(id, null, errMsgKey);
     }
 
     public static async Task<T> GetByIdOrException<T>(
         this MasterDbContext ctx,
         Guid id,
         Expression<Func<IQueryable<T>, IQueryable<T>>> includes,
         string errMsgKey = null)
         where T : BaseEntity
     {
         var query = ctx.Set<T>().Where(e => e.Id == id && !e.IsDeleted);
 
         if (includes != null)
             query = includes.Compile()(query);
 
         var entity = await query.FirstOrDefaultAsync();
         if (entity == null)
             ErrResponseThrower.NotFound(errMsgKey);
 
         return entity;
     }
 
     public static async Task<TDto> GetByIdOrException<T, TDto>(
         this MasterDbContext ctx,
         Guid id,
         string errMsgKey = null)
         where T : BaseEntity
         where TDto : BaseDTO
     {
         var dto = await ctx.Set<T>()
             .Where(e => e.Id == id && !e.IsDeleted)
             .ProjectTo<TDto>(ctx._mapper.ConfigurationProvider)
             .FirstOrDefaultAsync();
 
         if (dto == null)
             ErrResponseThrower.NotFound(errMsgKey);
 
         return dto;
     }
     
     public static async Task<T> GetById<T>(
         this MasterDbContext ctx,
         Guid id) 
         where T : BaseEntity
     {
         return await ctx.GetById<T>(id, null);
     }
 
     public static async Task<T> GetById<T>(
         this MasterDbContext ctx,
         Guid id,
         Expression<Func<IQueryable<T>, IQueryable<T>>> includes)
         where T : BaseEntity
     {
         var query = ctx.Set<T>().Where(e => e.Id == id && !e.IsDeleted);
 
         if (includes != null)
             query = includes.Compile()(query);
 
         var entity = await query.FirstOrDefaultAsync();
         return entity;
     }
     
     public static async Task<TDto> GetById<T,TDto>(
         this MasterDbContext ctx,
         Guid id)
         where T : BaseEntity
     {
         var dto = await ctx.Set<T>()
             .Where(e => e.Id == id)
             .ProjectTo<TDto>(ctx._mapper.ConfigurationProvider)
             .FirstOrDefaultAsync();
         return dto;
     }   
}

public static class MasterDbContextCrudUpdateExtensions
{
    public static async Task UpdateWithMapperOrException<TEntity, TUpdate>(
        this MasterDbContext ctx,
        TUpdate update,
        IMapper mapper)
        where TEntity : BaseEntity
        where TUpdate : BaseUpdateDTO
    {
        var entity = await ctx.Set<TEntity>().FindAsync(update.Id);
        if (entity == null) 
            ErrResponseThrower.NotFound();
        mapper.Map(update, entity);
        ctx.Update(entity);
        await ctx.SaveChangesAsync();
    }
}

public static class MasterDbContextCrudDeleteExtensions
{
    public static async Task SoftDeleteOrException<T>(
        this MasterDbContext ctx,
        Guid id,
        string? errMsgEn = null,
        string? errMsgAr = null,
        string? errMsgKu = null)
        where T : BaseEntity
    {
        var entity = await ctx.Set<T>()
            .Where(e => e.Id == id && !e.IsDeleted)
            .FirstOrDefaultAsync();
        if (entity == null)
            ErrResponseThrower.NotFound();

        await entity.Delete(ctx);
        ctx.Update(entity);
        await ctx.SaveChangesAsync();
    }
}