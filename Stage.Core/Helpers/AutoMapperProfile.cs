using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Stage.Core.Extensions;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Helpers;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<User, UserDTO>();
        CreateMap<User, UserDTOSimplified>();
        CreateMap<UserFormDTO, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom((src, dest) => 
            {
                using var hmac = new HMACSHA512();
                dest.PasswordSalt = hmac.Key;
                return hmac.ComputeHash(Encoding.UTF8.GetBytes(src.Password));
            }));
        CreateMap<UserUpdateDTO, User>()
            .IgnoreNullAndEmptyGuids();

        CreateMap<NotificationForm, Notification>();
        
        
        //{{INSERTION_POINT}}
        
        CreateMap<Item,ItemDTO>();
        CreateMap<ItemFormDTO,Item>();
        CreateMap<ItemUpdateDTO,Item>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<ReservationLog,ReservationLogDTO>();
        
        CreateMap<Reservation,ReservationDTO>();
        CreateMap<ReservationFormDTO,Reservation>();
        CreateMap<ReservationUpdateDTO,Reservation>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<Employee,EmployeeDTO>();
        CreateMap<EmployeeFormDTO,Employee>();
        CreateMap<EmployeeUpdateDTO,Employee>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<Customer,CustomerDTO>();
        CreateMap<Customer,CustomerDTOSimplified>();
        CreateMap<CustomerFormDTO,Customer>();
        CreateMap<CustomerUpdateDTO,Customer>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<SystemSettings,SystemSettingsDTO>();
        CreateMap<SystemSettingsUpdateDTO,SystemSettings>()
            .IgnoreNullAndEmptyGuids();
        
        
        CreateMap<Permission,PermissionDTO>();
        
        CreateMap<Role,RoleDTO>();
        CreateMap<RoleFormDTO,Role>();
        CreateMap<RoleUpdateDTO,Role>()
            .IgnoreNullAndEmptyGuids();
    }
}