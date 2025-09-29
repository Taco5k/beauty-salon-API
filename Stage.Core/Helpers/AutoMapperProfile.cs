using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Models.DTOs;
using Stage.Core.Models.Entities;

namespace Stage.Core.Helpers;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<AllTransactionsLogs, WalletDepositLogDto>()
            .ForMember(dest => dest.IsAdvancedPayment, opt =>
                opt.MapFrom(src => src.Type == AllTransactionsLogType.AdvancedPayment));
            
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

        CreateMap<Notification, NotificationDTO>();
        CreateMap<Notification, NotificationDTOSimplified>();
        CreateMap<NotificationForm, Notification>();
        
        
        //{{INSERTION_POINT}}
        CreateMap<Employee, EmployesReservationCountDTO>()
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest=>dest.EmployeeColorHex,opt=>opt.MapFrom(src=>src.ColorHex));
        CreateMap<ItemCategory,CategoriesReservationCountDTO>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest=>dest.CategoryColorHex,opt=>opt.MapFrom(src=>src.ColorHex));
        CreateMap<ItemCategoryRelationFormDTO, ItemCategoryRelation>();
        
        CreateMap<CustomerWalletLog,CustomerWalletLogDTO>();
        CreateMap<CustomerWalletLogFormDTO,CustomerWalletLog>();
        CreateMap<CustomerWalletLogUpdateDTO,CustomerWalletLog>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<City,CityDTO>();
        CreateMap<City,CityDTOSimplified>();
        
        CreateMap<Governorate,GovernorateDTO>();
        CreateMap<Governorate,GovernorateDTOSimplified>();

        CreateMap<EmployeesGroup, EmployeesGroupDTO>()
            .ForMember(dest => dest.Employees, opt => opt.MapFrom(src => src.Employees.Where(e => !e.IsDeleted)))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items.Where(e => !e.IsDeleted)));
        CreateMap<EmployeesGroupFormDTO, EmployeesGroup>()
            .ForMember(
                dest => dest.Employees,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.Employees.Where(e => src.EmployeesIds.Contains(e.Id)).ToList()
                        : new List<Employee>()))
            .ForMember(
                dest => dest.Items,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.Items.Where(e => src.ItemsIds.Contains(e.Id)).ToList()
                        : new List<Item>()));
        CreateMap<EmployeesGroupUpdateDTO,EmployeesGroup>()
            .ForMember(
                dest => dest.Employees,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.Employees.Where(e => src.EmployeesIds.Contains(e.Id)).ToList()
                        : new List<Employee>()))
            .ForMember(
                dest => dest.Items,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.Items.Where(e => src.ItemsIds.Contains(e.Id)).ToList()
                        : new List<Item>()))
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<CustomerWallet,CustomerWalletDTO>().ReverseMap();
        
        CreateMap<CartPaymentLog,CartPaymentLogDTO>();
        CreateMap<CartPaymentLog,CartPaymentLogDTO>();

        CreateMap<CartItem, CartItemDTO>()
            .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.Item))
            .ForMember(dest => dest.PriceOriginal, opt => opt.MapFrom(
                src => src.GetOriginalPrice()))
            .ForMember(dest => dest.PriceFinal, opt => opt.MapFrom(
                src => src.GetFinalPrice()))
            .ForMember(dest => dest.CartSerial,
                opt => opt.MapFrom(src => src.Cart.Serial))
            .ForMember(dest => dest.CartId,
                opt => opt.MapFrom(src => src.Cart.Id))
            .ForMember(dest => dest.Customer,
                opt => opt.MapFrom(src => src.Cart.Customer))
            .ForMember(dest => dest.ColorHexCategory,
                opt => opt.MapFrom(src => src.Item.Category.ColorHex))
            .ForMember(dest => dest.ColorHexParentCategorys,
                opt => opt.MapFrom(src => src.Item.Category.Parents.Select(p => p.Parent.ColorHex).ToList()))
            .ForMember(dest => dest.BelongsTo,
                opt => opt.MapFrom(src => src.Item.Category.BelongsTo));
         
        CreateMap<CartItemFormDTO,CartItem>()
            .IgnoreNullAndEmptyGuids();

        CreateMap<CartFormDTO, Cart>();
        CreateMap<Cart,CartDTO>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.PriceOriginal, opt => opt.MapFrom(
                src => src.GetOriginalPrice()))
            .ForMember(dest => dest.HasItemsBelongsToBoth, opt => opt.MapFrom(
                src => src.Items.Select(i => i.Item.Category.BelongsTo).Distinct().Count() > 1))
            .ForMember(dest => dest.PriceFinal, opt => opt.MapFrom(
                src => src.GetFinalPrice()));
        CreateMap<CartItem, CartDTOFrappeInvoiceItem>()
            .ForMember(dest => dest.Qty, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.ItemCode,
                opt => opt.MapFrom(src => src.Item.Serial.ToString().PadLeft(5, '0'))) // Use ItemCode for Frappe
            .ForMember(dest => dest.Rate, opt => opt.MapFrom(src => src.GetFinalPrice() / src.Quantity));
            
        CreateMap<Cart, CartDTOFrappeInvoice>()
            .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Customer.FrappeId))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));
        CreateMap<Cart, CartDTOSimplified>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')));
        CreateMap<CartUpdateDTO,Cart>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<EmployeeJobSpecification,EmployeeJobSpecificationDTO>();
        CreateMap<EmployeeJobSpecification,EmployeeJobSpecificationDTOSimplified>();
        CreateMap<EmployeeJobSpecificationFormDTO,EmployeeJobSpecification>();
        CreateMap<EmployeeJobSpecificationUpdateDTO,EmployeeJobSpecification>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<EmployeeJobTitle,EmployeeJobTitleDTO>();
        CreateMap<EmployeeJobTitle,EmployeeJobTitleDTOSimplified>();
        CreateMap<EmployeeJobTitleFormDTO,EmployeeJobTitle>();
        CreateMap<EmployeeJobTitleUpdateDTO,EmployeeJobTitle>()
            .IgnoreNullAndEmptyGuids();

        CreateMap<CustomerTag, CustomerTagDTO>();
        CreateMap<CustomerTag,CustomerTagDTOSimplified>();
        CreateMap<CustomerTagFormDTO,CustomerTag>();
        CreateMap<CustomerTagUpdateDTO,CustomerTag>()
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<Discount,DiscountDTO>();
        CreateMap<DiscountFormDTO,Discount>();
        CreateMap<DiscountUpdateDTO,Discount>()
            .IgnoreNullAndEmptyGuids();

        CreateMap<ItemCategory, ItemCategoryDTO>()
            .ForMember(dest => dest.Parents, opt => opt.MapFrom(src => src.Parents.Select(r => r.Parent)))
            .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children.Select(r => r.Child)));
        //    .ForMember(dest => dest.TotalReservations, opt => opt.MapFrom((src, dest, destMember, context) =>
        //        context.Items["IncludeTotalReservations"] is bool includeTotalReservations
        //            ? src.
        //            :));
            
        CreateMap<ItemCategory,ItemCategoryDTOSimplified>();
        CreateMap<ItemCategoryFormDTO, ItemCategory>();
        CreateMap<ItemCategoryUpdateDTO,ItemCategory>()
            .IgnoreNullAndEmptyGuids();

        CreateMap<Item, ItemDTO>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.PriceOriginal, opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.PriceFinal, opt => opt.MapFrom(src => src.GetFinalPrice()))
            .ForMember(dest => dest.EmployeesGroupsIds,
                opt => opt.MapFrom(src => src.EmployeesGroups.Select(e => e.Id).ToList()));
        CreateMap<Item, ItemDTOSimplified>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.PriceOriginal, opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.PriceFinal, opt => opt.MapFrom(src => src.GetFinalPrice()))
            .ForMember(dest=>dest.ParentCategoryNames,opt=>opt.MapFrom(src=>src.Category.Parents.Select(p=>p.Parent.Name).ToList()));
        CreateMap<Item, ItemPriceDTOFrappe>()
            .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.PriceListRate, opt => opt.MapFrom(src => src.Price));
        CreateMap<Item, ItemDTOFrappe>()
            .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.ItemName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.StandardRate, opt => opt.MapFrom(src => src.Price));
        CreateMap<ItemFormDTO, Item>()
            .ForMember(
                dest => dest.EmployeesGroups,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.EmployeesGroups.Where(e => src.EmployeesGroupsIds.Contains(e.Id)).ToList()
                        : new List<EmployeesGroup>()));
        CreateMap<ItemUpdateDTO, Item>()
            .ForMember(
                dest => dest.EmployeesGroups,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.EmployeesGroups.Where(e => src.EmployeesGroupsIds.Contains(e.Id)).ToList()
                        : new List<EmployeesGroup>()))
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<ReservationLog,ReservationLogDTO>();

        CreateMap<Reservation, ReservationDTO>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.BelongsTo, opt => opt.MapFrom(src => src.Item.Category.BelongsTo))
            .ForMember(dest => dest.DateEnd, opt => opt.MapFrom(src => src.DateStart.AddMinutes(src.Duration ?? 0)));
        CreateMap<Reservation, ReservationDTOSimplified>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.DateEnd, opt => opt.MapFrom(src => src.DateStart.AddMinutes(src.Duration ?? 0)));
        CreateMap<ReservationFormDTO, Reservation>();
        CreateMap<ReservationUpdateDTO,Reservation>()
            .IgnoreNullAndEmptyGuids();

        CreateMap<Employee, EmployeeDTO>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.GroupsIds, opt => opt.MapFrom(src => src.Groups.Select(e => e.Id).ToList()));
        CreateMap<Employee, EmployeeDTOSimplified>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.ItemCategoryName, opt => opt.MapFrom(src => src.ItemCategory.Name))
            .ForMember(dest => dest.ItemCategoryColorHex, opt => opt.MapFrom(src => src.ItemCategory.ColorHex));
        CreateMap<Employee, EmployeeDTOFrappe>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToGenderName()))
            .ForMember(desst => desst.DateOfBirth, opt => opt.MapFrom(src => DateTime.UtcNow.AddYears(-20).ToString("yyyy-MM-dd")))
            .ForMember(desst => desst.DateOfJoining, opt => opt.MapFrom(src => DateTime.UtcNow.AddYears(-1).ToString("yyyy-MM-dd")));
        CreateMap<EmployeeFormDTO,Employee>()
            .ForMember(
                dest => dest.JobSpecifications,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.EmployeeJobSpecifications.Where(e => src.JobSpecificationsIds.Contains(e.Id)).ToList()
                        : new List<EmployeeJobSpecification>()))
            .ForMember(
                dest => dest.Groups,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.EmployeesGroups.Where(e => src.GroupsIds.Contains(e.Id)).ToList()
                        : new List<EmployeesGroup>()));
        CreateMap<EmployeeUpdateDTO,Employee>()
            .ForMember(
                dest => dest.JobSpecifications,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    src.JobSpecificationsIds != null && context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.EmployeeJobSpecifications.Where(e => src.JobSpecificationsIds.Contains(e.Id)).ToList()
                        : dest.JobSpecifications))
            .ForMember(
                dest => dest.Groups,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.EmployeesGroups.Where(e => src.GroupsIds.Contains(e.Id)).ToList()
                        : new List<EmployeesGroup>()))
            .IgnoreNullAndEmptyGuids();

        CreateMap<Customer, CustomerDTO>()
            .ForMember(dest => dest.Serial, opt => opt.MapFrom(src =>
                src.Serial.ToString().PadLeft(5, '0')))
            .ForMember(dest => dest.LastReservationDate, opt => opt.MapFrom(src =>
                src.Reservations.OrderByDescending(r => r.DateStart).FirstOrDefault().DateStart))
            .ForMember(dest => dest.CountInvoices, opt => opt.MapFrom(src =>
                src.Carts.Count(c => c.State == CartState.INVOICE||c.State==CartState.UNPAID)))
            .ForMember(dest => dest.AmountLeft, opt => opt.MapFrom(src =>
                src.Carts.Where(c => c.State != CartState.INVOICE)
                    .Sum(c => (c.PriceTotal ?? 0) - (c.PricePaid ?? 0))))
            .ForMember(dest => dest.AmountPaid, opt => opt.MapFrom(src =>
                src.Carts.Where(c => c.State == CartState.COMPLETED||c.State==CartState.COMPLETED_BY_PARTIAL_PAYMENTS).Sum(c => c.PriceTotal ?? 0) +
                src.Carts.Where(c => c.State == CartState.PROCESSING).Sum(c => (c.PriceTotal ?? 0) - (c.PricePaid ?? 0))
            ));
        CreateMap<Customer,CustomerDTOSimplified>();
        CreateMap<Customer, CustomerDTOFrappe>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(
                src => src.Name))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(
                src => src.Email))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(
                src => src.Phone));
        CreateMap<CustomerFormDTO,Customer>()
            .ForMember(
                dest => dest.Tags,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.CustomerTags.Where(e => src.TagsIds.Contains(e.Id)).ToList()
                        : new List<CustomerTag>()));
        CreateMap<CustomerUpdateDTO,Customer>()
            .ForMember(
                dest => dest.Tags,
                opt => opt.MapFrom((src, dest, destMember, context) =>
                    src.TagsIds != null && context.Items["DbContext"] is MasterDbContext dbContext
                        ? dbContext.CustomerTags.Where(e => src.TagsIds.Contains(e.Id)).ToList()
                        : dest.Tags)
            )
            .IgnoreNullAndEmptyGuids();
        
        CreateMap<SystemSettings,SystemSettingsDTO>();
        CreateMap<SystemSettingsUpdateDTO,SystemSettings>()
            .IgnoreNullAndEmptyGuids();
    }
}
