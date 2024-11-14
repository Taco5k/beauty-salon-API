using System.ComponentModel.DataAnnotations;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Models.Entities;

public class SystemSettings : BaseEntity
{
    #region One-To-N
    #endregion
    
    #region Functional
    #endregion
    
    #region Non-Functional
    [MaxLength(256)]
    public string? UrlWebsite { get; set; }
    [MaxLength(256)]
    public string? UrlFacebook { get; set; }
    [MaxLength(256)]
    public string? UrlLinkedin { get; set; }
    [MaxLength(256)]
    public string? UrlInstagram { get; set; }
    [MaxLength(16)]
    public string? PhoneWhatsapp { get; set; }
    #endregion

    #region Serials
    public long SerialLastItem { get; set; } = 0;
    public long SerialLastCustomer { get; set; } = 0;
    public long SerialLastEmployee { get; set; } = 0;
    public long SerialLastReservation { get; set; } = 0;
    public long SerialLastCart { get; set; } = 0;
    #endregion
    
    #region Many-To-N
    #endregion

    #region Helper methods

    public static async Task<SystemSettings> Get(MasterDbContext _dbContext)
    {
        var entity = await _dbContext.SystemSettings
            .FirstOrDefaultAsync();
        if (entity == null)
        {
            var newSysSettings = new SystemSettings();
            await _dbContext.AddAsync(newSysSettings);
            await _dbContext.SaveChangesAsync();

            entity = newSysSettings;
        }

        return entity;
    }
    public static async Task<SystemSettingsDTO> GetDto(MasterDbContext _dbContext, IMapper _mapper)
    {
        var dto = await _dbContext.SystemSettings
            .ProjectTo<SystemSettingsDTO>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (dto == null)
        {
            var newSysSettings = new SystemSettings();
            await _dbContext.AddAsync(newSysSettings);
            await _dbContext.SaveChangesAsync();
            
            dto = await _dbContext.SystemSettings
                .ProjectTo<SystemSettingsDTO>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        return dto;
    }

    #endregion
}