using System.Reflection;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Stage.Core.Data.Interceptors;
using Stage.Core.Models.DTOs.ChatBot;
using Stage.Core.Models.Entities;
using Stage.Core.Services;

namespace Stage.Core.Data;

public class MasterDbContext : DbContext
{
    public readonly IMapper _mapper;
    public MasterDbContext(DbContextOptions<MasterDbContext> options, IMapper mapper) : base(options)
    {
        _mapper = mapper;
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Notification> Notifications { get; set; }
    
    //{{INSERTION_POINT}}  
    public DbSet<CustomerWalletLog> CustomerWalletLogs { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Governorate> Governorates { get; set; }
    public DbSet<EmployeesGroup> EmployeesGroups { get; set; }
    public DbSet<CustomerWallet> CustomerWallets { get; set; }
    public DbSet<CartPaymentLog> CartPaymentLogs { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<EmployeeJobSpecification> EmployeeJobSpecifications { get; set; }
    public DbSet<EmployeeJobTitle> EmployeeJobTitles { get; set; }
    public DbSet<CustomerTag> CustomerTags { get; set; }
    public DbSet<Discount> Discounts { get; set; }
    public DbSet<ItemCategory> ItemCategories { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<ReservationLog> ReservationLogs { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<SystemSettings> SystemSettings { get; set; }
    public DbSet<ItemCategoryRelation> ItemCategoryRelations { get; set; }
    public DbSet<AllTransactionsLogs> AllTransactionsLogs { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationMessage> ConversationMessages { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasOne(e => e.Actor)
                .WithMany(e => e.NotificationsSent)
                .HasForeignKey(e => e.ActorId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ItemCategoryRelation>()
            .HasOne(e => e.Parent)
            .WithMany(e => e.Children)
            .HasForeignKey(e => e.ParentId);
        
        modelBuilder.Entity<ItemCategoryRelation>()
            .HasOne(e => e.Child)
            .WithMany(e => e.Parents)
            .HasForeignKey(e => e.ChildId);
        modelBuilder.Entity<Cart>()
            .HasOne(c => c.UserWhoSetInovoiced)
            .WithMany(u => u.CartsSetToInvoice)
            .HasForeignKey(c => c.UserWhoSetInovoicedId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Cart>()
            .HasMany(c => c.UsersWhoModifiedItems)
            .WithMany(u => u.CartsItemsModified)
            .UsingEntity(j => j.ToTable("UserModifiedCarts"));
        
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}

//Restrictions:
//  Username    => MaxLength(16)
//  Name    => MaxLength(128)

//  Email   => MaxLength(64)
//  Link    => MaxLength(256)
//  PhoneNumber    => MaxLength(16)

// Hex  =>  MaxLength(8)

//  Title    => MaxLength(128)
//  About    => MaxLength(128)
//  Content    => MaxLength(512) (Short content)
//  Content    => MaxLength(1024) (Long content)
//  Description    => MaxLength(1024)
//  Notes    => MaxLength(1024)
//  Array of notes  =>  MaxLength(32)

//  Attachment    => MaxLength(128)
//  Attachments    => MaxLength(32)