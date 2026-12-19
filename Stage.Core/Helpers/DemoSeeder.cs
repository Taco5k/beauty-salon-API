using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Models.DTOs.ChatBot;
using Stage.Core.Models.Entities;

namespace Stage.Core.Helpers;

/// <summary>
/// Fills an empty database with a believable salon + clinic: staff, services, customers
/// and about eight months of reservations, invoices, payments and wallet deposits.
/// Runs only when there are no customers yet, and uses a fixed random seed so every
/// run produces the same shape of data (dates move with "today").
/// </summary>
public class DemoSeeder
{
    public const string DemoPassword = "Demo@1234";

    private readonly MasterDbContext _db;
    private readonly Random _rnd = new(2024);
    private readonly DateTime _now;

    // Baghdad is UTC+3. The salon works 10:00 - 21:00 local time.
    private const int BaghdadOffsetHours = 3;

    public DemoSeeder(MasterDbContext db)
    {
        _db = db;
        // The demo is reset at night, but visitors come during the day and most pages
        // open on "today". So the data is generated as if today's work day is already
        // over (21:30 Baghdad): today has finished bookings, invoices and payments.
        var endOfToday = LocalToUtc(DateTime.UtcNow.AddHours(BaghdadOffsetHours).Date, 21, 30);
        _now = endOfToday > DateTime.UtcNow ? endOfToday : DateTime.UtcNow;
    }

    #region Data

    private static readonly string[] WomenNames =
    {
        "زينب", "فاطمة", "مريم", "نور", "سارة", "رقية", "هدى", "آية", "دعاء", "رسل", "شهد", "ضحى", "تبارك",
        "زهراء", "بنين", "حوراء", "ملاك", "ريام", "أسماء", "إيناس", "هبة", "رغد", "سجى", "مينا", "لينا", "يقين",
        "غدير", "أطياف", "دانية", "رانيا", "ياسمين", "نبأ", "طيبة", "أمل", "سرى", "حنين", "ميس", "روان"
    };

    private static readonly string[] MenNames =
    {
        "حسين", "علي", "محمد", "أحمد", "حيدر", "عباس", "كرار", "مصطفى", "مرتضى", "سجاد", "جعفر", "كاظم",
        "صادق", "عمار", "ياسر", "خالد", "عمر", "سلام", "رعد", "فلاح", "قاسم", "جاسم", "نبيل", "ليث", "أنمار"
    };

    private static readonly string[] FamilyNames =
    {
        "الجبوري", "العبيدي", "الساعدي", "الموسوي", "الحسيني", "التميمي", "الخفاجي", "الزبيدي", "الدليمي",
        "الشمري", "الكعبي", "العامري", "الربيعي", "البياتي", "الجنابي", "اللامي", "المالكي", "السوداني",
        "الطائي", "العزاوي", "الكرخي", "النعيمي"
    };

    private static readonly string[] BaghdadAreas =
        { "المنصور", "الكرادة", "زيونة", "الجادرية", "اليرموك", "الأعظمية", "الكاظمية", "الدورة", "حي الجامعة" };

    private record ServiceSeed(string Name, decimal Price, int Minutes, ItemType Type = ItemType.SERVICE);

    private record CategorySeed(string Name, string Color, ItemCategoryBelongsTo BelongsTo,
        (string Name, ServiceSeed[] Items)[] Children);

    private static readonly CategorySeed[] Catalog =
    {
        new("الشعر", "#B5838D", ItemCategoryBelongsTo.SALON, new[]
        {
            ("قص وتصفيف", new ServiceSeed[]
            {
                new("قص شعر", 15_000, 30), new("سشوار", 10_000, 30), new("تسريحة مناسبات", 50_000, 60),
                new("تسريحة عروس", 150_000, 120)
            }),
            ("صبغ وعلاج", new ServiceSeed[]
            {
                new("صبغ شعر كامل", 60_000, 90), new("هايلايت", 85_000, 120), new("بروتين", 120_000, 150),
                new("كيراتين", 100_000, 120), new("حمام زيت", 25_000, 45)
            })
        }),
        new("الأظافر", "#E5989B", ItemCategoryBelongsTo.SALON, new[]
        {
            ("مانيكير وباديكير", new ServiceSeed[]
            {
                new("مانيكير", 15_000, 30), new("باديكير", 20_000, 45), new("جل أظافر", 25_000, 45),
                new("تركيب أظافر", 35_000, 60)
            })
        }),
        new("المكياج", "#FFB4A2", ItemCategoryBelongsTo.SALON, new[]
        {
            ("مكياج", new ServiceSeed[]
            {
                new("مكياج سهرة", 40_000, 60), new("مكياج عروس", 200_000, 150), new("رموش", 15_000, 20),
                new("تشقير حواجب", 10_000, 20)
            })
        }),
        new("العناية بالبشرة", "#6D6875", ItemCategoryBelongsTo.CLINIC, new[]
        {
            ("تنظيف وعلاجات", new ServiceSeed[]
            {
                new("تنظيف بشرة عميق", 45_000, 60), new("هيدرافيشل", 75_000, 60), new("بيلنك كيميائي", 90_000, 45),
                new("ديرمابن", 110_000, 60)
            }),
            ("حقن", new ServiceSeed[]
            {
                new("بوتوكس", 250_000, 30), new("فيلر شفايف", 300_000, 30), new("ميزوثيرابي", 120_000, 40)
            })
        }),
        new("الليزر", "#355070", ItemCategoryBelongsTo.CLINIC, new[]
        {
            ("إزالة الشعر بالليزر", new ServiceSeed[]
            {
                new("ليزر وجه", 35_000, 20), new("ليزر إبط", 25_000, 15), new("ليزر ساقين", 90_000, 45),
                new("ليزر جسم كامل", 200_000, 90)
            })
        }),
        new("منتجات", "#8D99AE", ItemCategoryBelongsTo.SALON, new[]
        {
            ("منتجات العناية", new ServiceSeed[]
            {
                new("شامبو خالي من السلفات", 22_000, 0, ItemType.PRODUCT),
                new("سيروم فيتامين سي", 35_000, 0, ItemType.PRODUCT),
                new("واقي شمس SPF50", 28_000, 0, ItemType.PRODUCT),
                new("ماسك شعر بالكيراتين", 30_000, 0, ItemType.PRODUCT)
            })
        })
    };

    // (job title, category the employee works in, how many)
    private static readonly (string Title, string Category, int Count, string[] Colors)[] Staff =
    {
        ("مصففة شعر", "الشعر", 4, new[] { "#B5838D", "#C9ADA7", "#9A8C98", "#A26769" }),
        ("أخصائية أظافر", "الأظافر", 2, new[] { "#E5989B", "#F4ACB7" }),
        ("خبيرة مكياج", "المكياج", 2, new[] { "#FFB4A2", "#F6BD60" }),
        ("طبيبة جلدية", "العناية بالبشرة", 2, new[] { "#6D6875", "#4A4E69" }),
        ("أخصائية ليزر", "الليزر", 2, new[] { "#355070", "#457B9D" }),
    };

    #endregion

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await _db.Customers.AnyAsync(ct))
            return;

        var users = await SeedUsers(ct);
        await new Seeder(_db).SeedGovernoratesAndCities();
        var (categories, items) = await SeedCatalog(users.Owner, ct);
        var employees = await SeedEmployees(categories, ct);
        await SeedEmployeeGroups(employees, items, ct);
        var customers = await SeedCustomers(users.Reception, ct);
        await SeedReservationsAndInvoices(users, customers, employees, items, ct);
        await SeedAssistantConversations(users.Owner, ct);
        await UpdateSerials(ct);
    }

    #region Users

    private record DemoUsers(User Owner, User Admin, User Reception, User Department, User Doctor);

    private async Task<DemoUsers> SeedUsers(CancellationToken ct)
    {
        User Make(StaticRole role, string email, string name, string phone) =>
            new()
            {
                Role = role,
                Email = email,
                Name = name,
                Phone = phone,
                CreationType = UserCreationType.SEEDED,
                Lang = Lang.AR,
                CreatedAt = _now.AddMonths(-9)
            };

        var demo = new DemoUsers(
            Make(StaticRole.SUPER_ADMIN, "owner@demo.com", "رنا الموسوي", "07701112233"),
            Make(StaticRole.ADMIN, "admin@demo.com", "علي الساعدي", "07802223344"),
            Make(StaticRole.REC, "reception@demo.com", "نور الحسيني", "07503334455"),
            Make(StaticRole.DEP, "department@demo.com", "هبة التميمي", "07714445566"),
            Make(StaticRole.DOC, "doctor@demo.com", "د. سارة الجبوري", "07815556677"));

        foreach (var user in new[] { demo.Owner, demo.Admin, demo.Reception, demo.Department, demo.Doctor })
        {
            if (await _db.Users.AnyAsync(e => e.Email == user.Email, ct))
                continue;
            using var hmac = new HMACSHA512();
            user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(DemoPassword));
            user.PasswordSalt = hmac.Key;
            _db.Users.Add(user);
        }

        await _db.SaveChangesAsync(ct);
        return demo;
    }

    #endregion

    #region Catalog

    private async Task<(Dictionary<string, ItemCategory> Parents, List<Item> Items)> SeedCatalog(User owner,
        CancellationToken ct)
    {
        var parents = new Dictionary<string, ItemCategory>();
        var items = new List<Item>();
        var created = _now.AddMonths(-9);
        long serial = 0;

        foreach (var parentSeed in Catalog)
        {
            var parent = new ItemCategory
            {
                Name = parentSeed.Name, ColorHex = parentSeed.Color, BelongsTo = parentSeed.BelongsTo,
                Depth = 0, CreatorId = owner.Id, CreatedAt = created, ShowInReservationsCountStats = true
            };
            _db.ItemCategories.Add(parent);
            parents[parent.Name] = parent;

            foreach (var (childName, services) in parentSeed.Children)
            {
                var child = new ItemCategory
                {
                    Name = childName, ColorHex = parentSeed.Color, BelongsTo = parentSeed.BelongsTo,
                    Depth = 1, CreatorId = owner.Id, CreatedAt = created
                };
                _db.ItemCategories.Add(child);
                _db.ItemCategoryRelations.Add(new ItemCategoryRelation
                    { Parent = parent, Child = child, CreatedAt = created });

                foreach (var s in services)
                {
                    var item = new Item
                    {
                        Name = s.Name,
                        Price = s.Price,
                        Duration = s.Minutes == 0 ? null : s.Minutes,
                        Type = s.Type,
                        State = ItemState.ACTIVE,
                        Category = child,
                        ColorHex = parentSeed.Color,
                        CreationType = CreationType.SEEDED,
                        CreatorId = owner.Id,
                        Serial = ++serial,
                        Discount = new Discount { CreatedAt = created },
                        CreatedAt = created
                    };
                    _db.Items.Add(item);
                    items.Add(item);
                }
            }
        }

        // A couple of running offers
        items.First(e => e.Name == "تنظيف بشرة عميق").Discount.Percentage = 0.15m;
        items.First(e => e.Name == "ليزر جسم كامل").Discount.Percentage = 0.10m;

        await _db.SaveChangesAsync(ct);
        return (parents, items);
    }

    #endregion

    #region Employees

    private async Task<List<Employee>> SeedEmployees(Dictionary<string, ItemCategory> categories,
        CancellationToken ct)
    {
        var employees = new List<Employee>();
        long serial = 0;
        foreach (var (title, categoryName, count, colors) in Staff)
        {
            var jobTitle = new EmployeeJobTitle
                { Name = title, CreationType = CreationType.SEEDED, CreatedAt = _now.AddMonths(-9) };
            _db.EmployeeJobTitles.Add(jobTitle);

            for (var i = 0; i < count; i++)
            {
                var name = $"{Pick(WomenNames)} {Pick(FamilyNames)}";
                if (title == "طبيبة جلدية") name = "د. " + name;
                var joined = _now.AddDays(-_rnd.Next(200, 900)).Date;
                var employee = new Employee
                {
                    Name = name,
                    Gender = Gender.FEMALE,
                    Phone = Phone(),
                    JobTitle = jobTitle,
                    ItemCategory = categories[categoryName],
                    ColorHex = colors[i],
                    Salary = title.Contains("طبيبة") ? 2_500_000 : _rnd.Next(7, 13) * 100_000,
                    DateOfJoining = joined,
                    DateOfBirth = _now.AddYears(-_rnd.Next(22, 41)).AddDays(-_rnd.Next(0, 365)).Date,
                    ShowInReservationsCountStats = true,
                    CreationType = CreationType.SEEDED,
                    Serial = ++serial,
                    CreatedAt = _now.AddMonths(-9)
                };
                _db.Employees.Add(employee);
                employees.Add(employee);
            }
        }

        _db.EmployeeJobTitles.Add(new EmployeeJobTitle
            { Name = "موظفة استقبال", CreationType = CreationType.SEEDED, CreatedAt = _now.AddMonths(-9) });

        await _db.SaveChangesAsync(ct);
        return employees;
    }

    // One team per job title: the staff with that title and the services of their department
    private async Task SeedEmployeeGroups(List<Employee> employees, List<Item> items, CancellationToken ct)
    {
        var teams = new[]
        {
            ("فريق الشعر", "مصففة شعر"), ("فريق الأظافر", "أخصائية أظافر"), ("فريق المكياج", "خبيرة مكياج"),
            ("فريق الجلدية", "طبيبة جلدية"), ("فريق الليزر", "أخصائية ليزر")
        };
        foreach (var (name, title) in teams)
        {
            var members = employees.Where(e => e.JobTitle.Name == title).ToList();
            var color = members[0].ItemCategory.ColorHex;
            _db.EmployeesGroups.Add(new EmployeesGroup
            {
                Name = name,
                Employees = members,
                Items = items.Where(e => e.ColorHex == color && e.Type != ItemType.PRODUCT).ToList(),
                CreatedAt = _now.AddMonths(-9)
            });
        }

        await _db.SaveChangesAsync(ct);
    }

    #endregion

    #region Customers

    private async Task<List<Customer>> SeedCustomers(User reception, CancellationToken ct)
    {
        var baghdad = await _db.Governorates.FirstOrDefaultAsync(e => e.Name == "بغداد", ct);
        var baghdadCities = baghdad == null
            ? new List<City>()
            : await _db.Cities.Where(e => e.GovernorateId == baghdad.Id).ToListAsync(ct);

        var tags = new[] { "زبونة دائمة", "عروس", "حساسية بشرة", "تفضل المواعيد المسائية" }
            .Select(e => new CustomerTag { Name = e, CreatedAt = _now.AddMonths(-9) })
            .ToList();
        _db.CustomerTags.AddRange(tags);

        var customers = new List<Customer>();
        var usedPhones = new HashSet<string>();
        for (var i = 0; i < 160; i++)
        {
            // New customers keep coming in, a few more every month
            var created = RandomTimeOnDay(_now.AddDays(-Math.Pow(_rnd.NextDouble(), 0.8) * 240));
            var isMan = _rnd.NextDouble() < 0.12;
            var name = $"{Pick(isMan ? MenNames : WomenNames)} {Pick(MenNames)} {Pick(FamilyNames)}";
            string phone;
            do phone = Phone(); while (!usedPhones.Add(phone));

            var customer = new Customer
            {
                Name = name,
                Gender = isMan ? Gender.MALE : Gender.FEMALE,
                PhoneCountryCode = "+964",
                Phone = phone,
                Birthdate = _now.AddYears(-_rnd.Next(18, 55)).AddDays(-_rnd.Next(0, 365)).Date,
                Type = _rnd.NextDouble() < 0.08 ? CustomerType.VIP : CustomerType.REGULAR,
                GovernorateId = baghdad?.Id,
                CityId = baghdadCities.Count == 0 ? null : baghdadCities[_rnd.Next(baghdadCities.Count)].Id,
                Notes = _rnd.NextDouble() < 0.15 ? $"تسكن في {Pick(BaghdadAreas)}" : null,
                CreationType = CreationType.NORMAL_CRUD,
                CreatorId = reception.Id,
                Serial = i + 1,
                CreatedAt = created,
                Wallet = new CustomerWallet { Balance = 0, CreatedAt = created },
                Tags = _rnd.NextDouble() < 0.25 ? new List<CustomerTag> { Pick(tags) } : new List<CustomerTag>()
            };
            _db.Customers.Add(customer);
            customers.Add(customer);
        }

        await _db.SaveChangesAsync(ct);
        return customers;
    }

    #endregion

    #region Reservations, invoices and payments

    private async Task SeedReservationsAndInvoices(DemoUsers users, List<Customer> customers,
        List<Employee> employees, List<Item> items, CancellationToken ct)
    {
        var services = items.Where(e => e.Type == ItemType.SERVICE).ToList();
        var products = items.Where(e => e.Type == ItemType.PRODUCT).ToList();
        var staffByCategory = employees.GroupBy(e => e.ItemCategoryId).ToDictionary(g => g.Key, g => g.ToList());
        var parentOf = await _db.ItemCategoryRelations
            .ToDictionaryAsync(e => e.ChildId!.Value, e => e.ParentId!.Value, ct);

        // Popular services are booked far more often than wedding packages or injections
        var weights = services.Select(e => e.Price switch
        {
            <= 25_000 => 10,
            <= 60_000 => 7,
            <= 120_000 => 4,
            _ => 1
        }).ToArray();

        // Regulars: about a third of customers come back again and again
        var regulars = customers.Where((_, i) => i % 3 == 0).ToList();

        long reservationSerial = 0, cartSerial = 0;
        var firstDay = _now.Date.AddDays(-235);
        var lastDay = _now.Date.AddDays(14);

        for (var day = firstDay; day <= lastDay; day = day.AddDays(1))
        {
            var dayLocal = day; // date part only
            var isFriday = dayLocal.DayOfWeek == DayOfWeek.Friday;
            var monthsAgo = (_now.Date - dayLocal).TotalDays / 30.0;
            // The business grows: busier now than eight months ago, busier on Thursdays
            var perDay = (int)Math.Round((isFriday ? 4 : 9) + (8 - Math.Max(monthsAgo, 0)) * 1.1
                                          + (dayLocal.DayOfWeek == DayOfWeek.Thursday ? 4 : 0)
                                          + _rnd.Next(-2, 3));
            if (dayLocal > _now.Date) perDay = Math.Max(2, perDay / (int)Math.Ceiling((dayLocal - _now.Date).TotalDays / 3.0 + 1));

            for (var n = 0; n < perDay; n++)
            {
                var pool = _rnd.NextDouble() < 0.6 ? regulars : customers;
                var customer = pool[_rnd.Next(pool.Count)];
                var service = services[WeightedIndex(weights)];
                var parentId = parentOf[service.CategoryId];
                var employee = staffByCategory.TryGetValue(parentId, out var staff)
                    ? staff[_rnd.Next(staff.Count)]
                    : employees[_rnd.Next(employees.Count)];

                var start = LocalToUtc(dayLocal, 10 + _rnd.Next(0, 10), _rnd.Next(0, 4) * 15);
                if (start < customer.CreatedAt) customer.CreatedAt = start.AddDays(-_rnd.Next(1, 20));

                var state = PickState(start);
                var reservation = new Reservation
                {
                    Serial = ++reservationSerial,
                    Customer = customer,
                    Item = service,
                    Employee = employee,
                    CreatorId = users.Reception.Id,
                    DateStart = start,
                    Duration = (long)(service.Duration ?? 30),
                    DateEnd = start.AddMinutes(service.Duration ?? 30),
                    State = state,
                    IsWedding = service.Name.Contains("عروس"),
                    Referral = PickReferral(),
                    CreatedAt = start.AddDays(-_rnd.Next(0, 10)).AddHours(-_rnd.Next(1, 8)),
                    Notes = _rnd.NextDouble() < 0.1 ? new List<string> { "تأكيد قبل يوم" } : new List<string>()
                };
                if (reservation.CreatedAt > _now) reservation.CreatedAt = _now.AddHours(-_rnd.Next(1, 48));
                SetStateDates(reservation);
                _db.Reservations.Add(reservation);
                _db.ReservationLogs.Add(new ReservationLog
                {
                    Reservation = reservation, ActorId = users.Reception.Id, EmployeeId = employee.Id,
                    State = ReservationState.PENDING, DateStart = start, DateEnd = reservation.DateEnd,
                    Notes = reservation.Notes, Referral = reservation.Referral, CreatedAt = reservation.CreatedAt
                });
                if (state != ReservationState.PENDING)
                    _db.ReservationLogs.Add(new ReservationLog
                    {
                        Reservation = reservation, ActorId = users.Reception.Id, EmployeeId = employee.Id,
                        State = state, DateStart = start, DateEnd = reservation.DateEnd, Notes = reservation.Notes,
                        Referral = reservation.Referral,
                        CreatedAt = reservation.DateDone ?? reservation.DateCanceled ?? reservation.DateNotReached ??
                                    reservation.DateConfirmed ?? start
                    });

                if (state == ReservationState.DONE)
                {
                    var extra = _rnd.NextDouble() < 0.15 ? products[_rnd.Next(products.Count)] : null;
                    AddInvoice(customer, users, ++cartSerial, start.AddMinutes(service.Duration ?? 30),
                        (service, employee), extra);
                }
            }

            // Wallet deposits: some customers top up their balance or pay for a package in advance
            var deposits = dayLocal == _now.Date ? 3 : _rnd.NextDouble() < 0.45 ? _rnd.Next(1, 3) : 0;
            for (var k = 0; k < deposits && dayLocal <= _now.Date; k++)
            {
                var customer = regulars[_rnd.Next(regulars.Count)];
                var at = LocalToUtc(dayLocal, 11 + _rnd.Next(0, 8), _rnd.Next(0, 60));
                if (at < _now) AddDeposit(customer, users.Reception, at);
            }

            // Save in daily chunks to keep the change tracker small
            await _db.SaveChangesAsync(ct);
        }

        // Today's queue: open carts at the reception desk; the clinic ones were opened by the doctor
        var clinicStaff = employees.Where(e => e.ItemCategory.BelongsTo == ItemCategoryBelongsTo.CLINIC).ToList();
        var clinicServices = services.Where(e => clinicStaff.Any(s => s.ItemCategory.ColorHex == e.ColorHex)).ToList();
        foreach (var (customer, i) in regulars.Take(5).Select((c, i) => (c, i)))
        {
            var clinic = i >= 3;
            var item = clinic ? clinicServices[_rnd.Next(clinicServices.Count)] : services[WeightedIndex(weights)];
            var staff = clinic ? clinicStaff.First(e => e.ItemCategory.ColorHex == item.ColorHex)
                : employees[_rnd.Next(employees.Count)];
            _db.Carts.Add(new Cart
            {
                Customer = customer, Serial = ++cartSerial, State = CartState.PROCESSING,
                Discount = new Discount { CreatedAt = _now },
                CreatedAt = DateTime.UtcNow.AddMinutes(-_rnd.Next(20, 180)),
                UsersWhoModifiedItems = new List<User> { clinic ? users.Doctor : users.Reception },
                Items = new List<CartItem>
                {
                    new()
                    {
                        Item = item, Employee = staff,
                        Quantity = 1, Discount = new Discount { CreatedAt = _now }, CreatedAt = _now
                    }
                }
            });
        }

        await _db.SaveChangesAsync(ct);
    }

    private void AddDeposit(Customer customer, User actor, DateTime at)
    {
        var amount = _rnd.Next(2, 21) * 25_000m;
        var advanced = _rnd.NextDouble() < 0.3;
        customer.Wallet!.Balance += amount;
        _db.CustomerWalletLogs.Add(new CustomerWalletLog
        {
            Wallet = customer.Wallet, ActorId = actor.Id, Amount = amount, Action = CustomerWalletLogAction.ADD,
            CreatedAt = at
        });
        _db.AllTransactionsLogs.Add(new AllTransactionsLogs
        {
            Customer = customer, Amount = amount, CreatedAt = at,
            Type = advanced ? AllTransactionsLogType.AdvancedPayment : AllTransactionsLogType.Deposit,
            BelongsTo = advanced ? null : (_rnd.NextDouble() < 0.6 ? ItemCategoryBelongsTo.SALON : ItemCategoryBelongsTo.CLINIC)
        });
    }

    private void AddInvoice(Customer customer, DemoUsers users, long serial, DateTime invoicedAt,
        (Item Item, Employee Employee) main, Item? product)
    {
        var cartDiscount = new Discount { CreatedAt = invoicedAt };
        if (customer.Type == CustomerType.VIP) cartDiscount.Percentage = 0.10m;

        var cart = new Cart
        {
            Customer = customer,
            Serial = serial,
            Discount = cartDiscount,
            CreatedAt = invoicedAt.AddMinutes(-(main.Item.Duration ?? 30) - 5),
            DateOfInvoice = invoicedAt,
            UserWhoSetInovoicedId = users.Reception.Id,
            UsersWhoModifiedItems = main.Employee.ItemCategory.BelongsTo == ItemCategoryBelongsTo.CLINIC
                ? new List<User> { users.Doctor, users.Reception }
                : new List<User> { users.Reception },
            PaymentLogs = new List<CartPaymentLog>()
        };
        cart.Items.Add(new CartItem
        {
            Item = main.Item, Employee = main.Employee, Quantity = 1,
            Discount = new Discount { CreatedAt = invoicedAt }, CreatedAt = cart.CreatedAt
        });
        if (product != null)
            cart.Items.Add(new CartItem
            {
                Item = product, Quantity = 1, Discount = new Discount { CreatedAt = invoicedAt },
                CreatedAt = cart.CreatedAt
            });

        var total = Math.Round(cart.GetFinalPrice());
        cart.PriceTotal = total;

        // How was it paid? Mostly cash on the spot; some from the wallet; some later.
        var roll = _rnd.NextDouble();
        var fromWallet = 0m;
        if (customer.Wallet!.Balance >= total && roll < 0.35)
            fromWallet = total;
        var paidNow = fromWallet > 0 ? 0 : total;

        var unpaid = invoicedAt > _now.AddDays(-30) && _rnd.NextDouble() < 0.08;
        var partial = !unpaid && fromWallet == 0 && _rnd.NextDouble() < 0.07;
        if (unpaid) paidNow = 0;
        if (partial) paidNow = Math.Round(total / 2 / 250) * 250;

        cart.PricePaid = paidNow + fromWallet;
        cart.State = cart.PricePaid == 0 ? CartState.UNPAID
            : cart.PricePaid >= total ? CartState.COMPLETED
            : CartState.INVOICE;
        if (cart.State == CartState.COMPLETED) cart.DateOfCompleted = invoicedAt;

        _db.Carts.Add(cart);
        cart.PaymentLogs.Add(new CartPaymentLog
            { PricePaid = cart.PricePaid, CartState = cart.State, CreatedAt = invoicedAt });

        if (fromWallet > 0)
        {
            customer.Wallet.Balance -= fromWallet;
            _db.CustomerWalletLogs.Add(new CustomerWalletLog
            {
                Wallet = customer.Wallet, ActorId = users.Reception.Id, Cart = cart, Amount = fromWallet,
                Action = CustomerWalletLogAction.PAY, CreatedAt = invoicedAt
            });
            _db.AllTransactionsLogs.Add(new AllTransactionsLogs
            {
                Customer = customer, Cart = cart, Amount = fromWallet, CreatedAt = invoicedAt,
                Type = AllTransactionsLogType.PayWithWallet
            });
        }

        if (paidNow > 0)
            _db.AllTransactionsLogs.Add(new AllTransactionsLogs
            {
                Customer = customer, Cart = cart, Amount = paidNow, CreatedAt = invoicedAt,
                Type = AllTransactionsLogType.PayWithCash
            });

        // Partial invoices older than a week were settled later (a delayed payment)
        if (partial && invoicedAt < _now.AddDays(-7))
        {
            var rest = total - cart.PricePaid.Value;
            var paidAt = invoicedAt.AddDays(_rnd.Next(2, 7));
            cart.PricePaid = total;
            cart.State = CartState.COMPLETED_BY_PARTIAL_PAYMENTS;
            cart.DateOfCompleted = paidAt;
            cart.PaymentLogs.Add(new CartPaymentLog { PricePaid = total, CartState = cart.State, CreatedAt = paidAt });
            _db.AllTransactionsLogs.Add(new AllTransactionsLogs
            {
                Customer = customer, Cart = cart, Amount = rest, CreatedAt = paidAt,
                Type = AllTransactionsLogType.PayWithCash, IsDelayedPayment = true
            });
        }
    }

    private ReservationState PickState(DateTime startUtc)
    {
        var r = _rnd.NextDouble();
        if (startUtc > _now.AddHours(1))
            return r < 0.55 ? ReservationState.CONFIRMED : r < 0.95 ? ReservationState.PENDING : ReservationState.CANCELED;
        if (startUtc > _now.AddHours(-2))
            return r < 0.4 ? ReservationState.REACHED : r < 0.7 ? ReservationState.PROCESSING : ReservationState.WAITING;
        return r < 0.84 ? ReservationState.DONE
            : r < 0.93 ? ReservationState.CANCELED
            : ReservationState.NOT_REACHED;
    }

    private void SetStateDates(Reservation r)
    {
        var start = r.DateStart;
        switch (r.State)
        {
            case ReservationState.CONFIRMED:
                r.DateConfirmed = r.CreatedAt!.Value.AddHours(2);
                break;
            case ReservationState.REACHED:
            case ReservationState.WAITING:
                r.DateConfirmed = start.AddDays(-1);
                r.DateReached = start.AddMinutes(-_rnd.Next(0, 15));
                r.DateWaiting = r.DateReached;
                break;
            case ReservationState.PROCESSING:
                r.DateConfirmed = start.AddDays(-1);
                r.DateReached = start.AddMinutes(-10);
                r.DateProcessing = start;
                break;
            case ReservationState.DONE:
                r.DateConfirmed = start.AddDays(-1);
                r.DateReached = start.AddMinutes(-_rnd.Next(0, 15));
                r.DateProcessing = start;
                r.DateDone = r.DateEnd;
                r.DateOfExit = r.DateEnd;
                break;
            case ReservationState.CANCELED:
                r.DateCanceled = start.AddHours(-_rnd.Next(2, 30));
                if (r.DateCanceled < r.CreatedAt) r.DateCanceled = r.CreatedAt;
                break;
            case ReservationState.NOT_REACHED:
                r.DateConfirmed = start.AddDays(-1);
                r.DateNotReached = start.AddHours(1);
                break;
        }
    }

    private ReservationReferral PickReferral()
    {
        var r = _rnd.NextDouble();
        return r < 0.45 ? ReservationReferral.INSTAGRAM
            : r < 0.65 ? ReservationReferral.FACEBOOK
            : r < 0.85 ? ReservationReferral.PHONE_A
            : ReservationReferral.REC_A;
    }

    #endregion

    // A few saved AI assistant chats, with answers computed from the seeded data
    private async Task SeedAssistantConversations(User owner, CancellationToken ct)
    {
        var monthStart = new DateTime(_now.Year, _now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var unpaid = await _db.Carts.CountAsync(e => e.State == CartState.UNPAID || e.State == CartState.INVOICE, ct);
        var unpaidAmount = await _db.Carts.Where(e => e.State == CartState.UNPAID || e.State == CartState.INVOICE)
            .SumAsync(e => (double?)(e.PriceTotal - e.PricePaid), ct) ?? 0;
        var monthIncome = await _db.AllTransactionsLogs
            .Where(e => e.CreatedAt >= monthStart && e.Type != AllTransactionsLogType.PayWithWallet)
            .SumAsync(e => (double?)e.Amount, ct) ?? 0;
        var top = await _db.Reservations
            .Where(e => e.DateStart >= monthStart && e.State == ReservationState.DONE && e.Employee != null)
            .GroupBy(e => e.Employee!.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(e => e.Count)
            .FirstOrDefaultAsync(ct);

        var chats = new[]
        {
            ("الفواتير غير المدفوعة",
                "كم فاتورة غير مدفوعة بالكامل عندنا؟",
                "SELECT COUNT(*) AS \"Count\", SUM(\"PriceTotal\" - \"PricePaid\") AS \"Remaining\" FROM \"Carts\" WHERE \"State\" IN (3, 4)",
                $"عندك {unpaid} فاتورة غير مدفوعة بالكامل، والمبلغ المتبقي عليها {unpaidAmount:N0} د.ع."),
            ("دخل هذا الشهر",
                "شكد الدخل من بداية الشهر؟",
                "SELECT SUM(\"Amount\") AS \"Income\" FROM \"AllTransactionsLogs\" WHERE \"CreatedAt\" >= date_trunc('month', now()) AND \"Type\" <> 1",
                $"الدخل من بداية الشهر لحد اليوم {monthIncome:N0} د.ع (نقدي وشحن محفظة ودفع مسبق)."),
            ("أكثر موظفة حجوزات",
                "منو أكثر موظفة خلصت حجوزات هذا الشهر؟",
                "SELECT e.\"Name\", COUNT(*) AS \"Done\" FROM \"Reservations\" r JOIN \"Employees\" e ON r.\"EmployeeId\" = e.\"Id\" WHERE r.\"State\" = 100 AND r.\"DateStart\" >= date_trunc('month', now()) GROUP BY e.\"Name\" ORDER BY 2 DESC LIMIT 1",
                top == null ? "ما في حجوزات منتهية هذا الشهر بعد." : $"{top.Name} هي الأكثر، خلصت {top.Count} حجز هذا الشهر.")
        };

        var at = _now.AddDays(-3);
        foreach (var (title, question, sql, answer) in chats)
        {
            at = at.AddHours(7);
            var conversation = new Conversation
            {
                Title = title, UserId = owner.Id, MessageCount = 2, CreatedAt = at, LastMessageAt = at.AddSeconds(6)
            };
            conversation.Messages.Add(new ConversationMessage
                { Role = "user", Content = question, Timestamp = at, CreatedAt = at });
            conversation.Messages.Add(new ConversationMessage
            {
                Role = "assistant", Content = answer, ExecutedQuery = sql, Timestamp = at.AddSeconds(6),
                CreatedAt = at.AddSeconds(6)
            });
            _db.Conversations.Add(conversation);
        }

        await _db.SaveChangesAsync(ct);
    }

    private async Task UpdateSerials(CancellationToken ct)
    {
        var settings = await SystemSettings.Get(_db);
        settings.SerialLastCustomer = await _db.Customers.MaxAsync(e => (long?)e.Serial, ct) ?? 0;
        settings.SerialLastEmployee = await _db.Employees.MaxAsync(e => (long?)e.Serial, ct) ?? 0;
        settings.SerialLastItem = await _db.Items.MaxAsync(e => (long?)e.Serial, ct) ?? 0;
        settings.SerialLastReservation = await _db.Reservations.MaxAsync(e => (long?)e.Serial, ct) ?? 0;
        settings.SerialLastCart = await _db.Carts.MaxAsync(e => (long?)e.Serial, ct) ?? 0;
        settings.PhoneWhatsapp = "07701112233";
        settings.UrlInstagram = "https://instagram.com/";
        await _db.SaveChangesAsync(ct);
    }

    #region Helpers

    private T Pick<T>(IReadOnlyList<T> list) => list[_rnd.Next(list.Count)];

    private int WeightedIndex(int[] weights)
    {
        var roll = _rnd.Next(weights.Sum());
        for (var i = 0; i < weights.Length; i++)
        {
            roll -= weights[i];
            if (roll < 0) return i;
        }

        return weights.Length - 1;
    }

    private string Phone()
    {
        var prefix = new[] { "0770", "0771", "0772", "0780", "0781", "0750", "0751", "0790" }[_rnd.Next(8)];
        return prefix + _rnd.Next(1_000_000, 9_999_999);
    }

    private static DateTime LocalToUtc(DateTime day, int hour, int minute) =>
        DateTime.SpecifyKind(day.Date.AddHours(hour - BaghdadOffsetHours).AddMinutes(minute), DateTimeKind.Utc);

    private DateTime RandomTimeOnDay(DateTime day) =>
        LocalToUtc(day, 10 + _rnd.Next(0, 10), _rnd.Next(0, 60));

    #endregion
}
