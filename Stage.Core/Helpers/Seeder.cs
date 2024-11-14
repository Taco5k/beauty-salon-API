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

    public async Task SeedCashier(string email)
    {
        if (!await _masterDbContext.Users.AnyAsync(e => e.Email == email))
        {
            var user = new User
            {
                Role = StaticRole.CASHIER,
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
}