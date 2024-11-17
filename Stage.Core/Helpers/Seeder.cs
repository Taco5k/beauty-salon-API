using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Extensions;
using Stage.Core.Data;
using Stage.Core.Models.Entities;

namespace Stage.Core.Helpers;

public class Seeder
{
    private MasterDbContext _masterDbContext;
    private Random random = new Random();

    #region Useful data for seeding

    private List<string> names = new List<string>()
    {
        "حسين",
        "محمد",
        "خالد",
        "سيف",
        "عبدالله",
        "مروان",
        "زيد",
        "حسن",
        "كامل",
        "عمر",
        "سامي",
        "عادل",
        "مجتبى",
        "مهيمن",
        "مؤمل",
    };

    private List<string> itemsNames = new List<string>()
    {
        "تقشير اضافر",
        "ليزر",
        "طلاء اضافر",
        "صبغ شعر",
    };

    #endregion

    public Seeder(MasterDbContext masterDbContext)
    {
        _masterDbContext = masterDbContext;
    }

    #region Users

    public async Task SeedSuperAdmin(string email)
    {
        if (!await _masterDbContext.Users.AnyAsync(e => e.Email == email))
        {
            var user = new User
            {
                Role = StaticRole.SUPER_ADMIN,
                CreationType = UserCreationType.SEEDED,
                Email = email,
                Phone = "+96477882233",
                Name = "Mohammed Thaier",
            };

            using var hmac = new HMACSHA512();
            user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("string"));
            user.PasswordSalt = hmac.Key;

            await _masterDbContext.Users.AddAsync(user);
            await _masterDbContext.SaveChangesAsync();
        }
    }

    public async Task SeedAdmin(string email)
    {
        if (!await _masterDbContext.Users.AnyAsync(e => e.Email == email))
        {
            var user = new User
            {
                Role = StaticRole.ADMIN,
                CreationType = UserCreationType.SEEDED,
                Email = email,
                Phone = "+96461021",
                Name = "Khalid Waleed",
            };

            using var hmac = new HMACSHA512();
            user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("string"));
            user.PasswordSalt = hmac.Key;

            await _masterDbContext.Users.AddAsync(user);
            await _masterDbContext.SaveChangesAsync();
        }
    }

    public async Task SeedRec(string email)
    {
        if (!await _masterDbContext.Users.AnyAsync(e => e.Email == email))
        {
            var user = new User
            {
                Role = StaticRole.REC,
                CreationType = UserCreationType.SEEDED,
                Email = email,
                Phone = "+96461021",
                Name = "Khalid Waleed",
            };

            using var hmac = new HMACSHA512();
            user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("string"));
            user.PasswordSalt = hmac.Key;

            await _masterDbContext.Users.AddAsync(user);
            await _masterDbContext.SaveChangesAsync();
        }
    }
    
    public async Task SeedDep(string email)
    {
        if (!await _masterDbContext.Users.AnyAsync(e => e.Email == email))
        {
            var user = new User
            {
                Role = StaticRole.DEP,
                CreationType = UserCreationType.SEEDED,
                Email = email,
                Phone = "+96461021",
                Name = "Khalid Waleed",
            };

            using var hmac = new HMACSHA512();
            user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes("string"));
            user.PasswordSalt = hmac.Key;

            await _masterDbContext.Users.AddAsync(user);
            await _masterDbContext.SaveChangesAsync();
        }
    }

    #endregion

    #region Customers
    public async Task SeedDummyCustomers()
    {
        if (!await _masterDbContext.Customers.AnyAsync())
        {
            var newCustomers = names.Select(e => new Customer()
            {
                CreationType = CreationType.SEEDED,
                Name = $"{names[random.Next(names.Count)]} {names[random.Next(names.Count)]}"
            });
            foreach (var customer in newCustomers)
            {
                customer.Serial = await _masterDbContext.GetNextCustomerSerial();
                await _masterDbContext.Customers.AddAsync(customer);
                await _masterDbContext.SaveChangesAsync();
            }
        }
    }
    #endregion

    #region Employees
    public async Task SeedDummyEmployees()
    {
        if (!await _masterDbContext.Employees.AnyAsync())
        {
            var newEmployees = names.Select(e => new Employee()
            {
                CreationType = CreationType.SEEDED,
                Name = $"{names[random.Next(names.Count)]} {names[random.Next(names.Count)]}"
            });
            foreach (var employee in newEmployees)
            {
                employee.Serial = await _masterDbContext.GetNextEmployeeSerial();
                await _masterDbContext.Employees.AddAsync(employee);
                await _masterDbContext.SaveChangesAsync();
            }
        }
    }
    #endregion

    #region Items
    private async Task SeedDummyItemsCategories()
    {
        // Categories list with names suited for a salon and clinic
        List<string> categoriesNames = new List<string> 
        {
            "منتجات العناية بالشعر",
            "أدوات التجميل",
            "منتجات العناية بالبشرة",
            "مستحضرات التجميل",
            "أدوات مهنية",
            "منتجات العناية بالأظافر",
            "معدات طبية",
            "أجهزة العلاج الطبيعي",
            "مستحضرات طبية"
        };

        foreach (var categoryName in categoriesNames)
        {
            // Check if category already exists to prevent duplicates
            if (!await _masterDbContext.ItemCategories.AnyAsync(c => c.Name == categoryName))
            {
                var category = new ItemCategory
                {
                    Name = categoryName,
                    ColorHex = "#CCCCCC"
                };

                await _masterDbContext.ItemCategories.AddAsync(category);
            }
        }

        await _masterDbContext.SaveChangesAsync();
    }

    public async Task SeedDummyItems()
    {
        await SeedDummyItemsCategories();

        if (!await _masterDbContext.Items.AnyAsync())
        {
            var categories = await _masterDbContext.ItemCategories.ToListAsync();

            if (!categories.Any())
                throw new InvalidOperationException("No categories available for seeding items.");

            var newItems = itemsNames.Select(e => new Item
            {
                CreationType = CreationType.SEEDED,
                Img = "string.jpg",
                Name = e,
                Price = random.Next(250, 250_000),
                CategoryId = categories[random.Next(categories.Count)].Id
            }).ToList();

            foreach (var item in newItems)
            {
                item.Serial = await _masterDbContext.GetNextItemSerial();
                await _masterDbContext.Items.AddAsync(item);
                await _masterDbContext.SaveChangesAsync();
            }
        }
    }
    #endregion

    #region Governorates and Cities

    public async Task SeedGovernoratesAndCities()
    {
        if (!await _masterDbContext.Governorates.AnyAsync())
        {
            var governoratesWithCities = new List<(string Governorate, List<string> Cities)>
            {
                ("بغداد",
                    new List<string>
                    {
                        "الرصافة", "الكرخ", "مدينة الصدر", "الشعلة", "المنصور", "زيونة", "الغزالية", "الشعب",
                        "العامرية", "الكاظمية", "أبو غريب", "التاجي"
                    }),
                ("البصرة",
                    new List<string>
                    {
                        "المعقل", "الزبير", "القرنة", "الفاو", "أبو الخصيب", "شط العرب", "الهارثة", "السبيليات",
                        "المدينة"
                    }),
                ("نينوى",
                    new List<string>
                    {
                        "الموصل", "بعشيقة", "تلعفر", "ربيعة", "الحضر", "زمار", "الكوير", "سنجار", "الشورة", "القيارة"
                    }),
                ("الأنبار",
                    new List<string>
                    {
                        "الرمادي", "الفلوجة", "القائم", "حديثة", "الرطبة", "هيت", "عانة", "راوة", "كبيسة", "الكرمة"
                    }),
                ("كربلاء", new List<string> { "كربلاء", "الهندية", "عين التمر", "الحر", "الجدول الغربي" }),
                ("النجف", new List<string> { "النجف", "الكوفة", "العباسية", "المشخاب", "الحيدرية", "المناذرة" }),
                ("بابل", new List<string> { "الحلة", "المسيب", "المحاويل", "الطليعة", "الإسكندرية", "جبلة" }),
                ("ذي قار",
                    new List<string> { "الناصرية", "الشطرة", "الرفاعي", "سوق الشيوخ", "الإصلاح", "الجبايش", "الغراف" }),
                ("ميسان",
                    new List<string>
                        { "العمارة", "الكحلاء", "الميمونة", "علي الغربي", "المجر الكبير", "السلام", "قلعة صالح" }),
                ("واسط",
                    new List<string>
                        { "الكوت", "الصويرة", "العزيزية", "الزبيدية", "بدرة", "الحي", "النعمانية", "الشحيمية" }),
                ("ديالى",
                    new List<string>
                        { "بعقوبة", "خانقين", "المقدادية", "بلدروز", "المنصورية", "جلولاء", "السعدية", "القرى" }),
                ("صلاح الدين",
                    new List<string>
                        { "تكريت", "سامراء", "بيجي", "الشرقاط", "الضلوعية", "العلم", "طوزخورماتو", "الدجيل", "بلد" }),
                ("كركوك", new List<string> { "كركوك", "داقوق", "الحويجة", "التون كوبري", "ليلان", "الرشاد", "الزاب" }),
                ("دهوك", new List<string> { "دهوك", "زاخو", "سيميل", "عقرة", "فايدة", "العمادية", "شيخان" }),
                ("أربيل", new List<string> { "أربيل", "شقلاوة", "كويسنجق", "سوران", "الكوير", "ميركة سور", "حرير" }),
                ("السليمانية",
                    new List<string> { "السليمانية", "رانية", "جمجمال", "كلار", "طاسلوجة", "دربنديخان", "شهرزور" }),
                ("المثنى", new List<string> { "السماوة", "الرميثة", "الخضر", "الوركاء" }),
                ("القادسية", new List<string> { "الديوانية", "عفك", "الشامية", "البدير", "السنية", "الغماس" })
            };

            foreach (var (governorateName, cities) in governoratesWithCities)
            {
                var governorate = new Governorate { Name = governorateName };

                await _masterDbContext.Governorates.AddAsync(governorate);
                await _masterDbContext.SaveChangesAsync();

                foreach (var cityName in cities)
                {
                    var city = new City
                    {
                        Name = cityName,
                        GovernorateId = governorate.Id
                    };

                    await _masterDbContext.Cities.AddAsync(city);
                }

                await _masterDbContext.SaveChangesAsync();
            }
        }
    }

    #endregion
}