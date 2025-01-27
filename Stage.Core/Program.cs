#define USE_DB_PROD
#define USE_FIREBASE_OFF
#define SET_LEGACY_TIMESTAMP
#define RUN_PLAYGROUND_APP_OFF
#define ALLOW_ALL_ORIGINS_OFF

using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Data.Interceptors;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Hubs;

#region Dummy playground web app
#if RUN_PLAYGROUND_APP

SynTest.AcceptOnlyDate("Hey");

return; 
#endif
#endregion

#region Setup
#if SET_LEGACY_TIMESTAMP
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
#endif
#if USE_FIREBASE
FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configs/Firebase/ServiceAccount.json"))
});
#endif
#endregion

#region App Builder
var builder = WebApplication.CreateBuilder(args);
ConfigProvider.config = builder.Configuration;
FrappeClient.Init(
#if USE_DB_DEV
    builder.Configuration.GetSection("Frappe:Dev:BaseUrl").Get<string>(),
    builder.Configuration.GetSection("Frappe:Dev:Key").Get<string>(),
    builder.Configuration.GetSection("Frappe:Dev:Secret").Get<string>()
#endif
#if USE_DB_PROD    
    builder.Configuration.GetSection("Frappe:Prod:BaseUrl").Get<string>(),
    builder.Configuration.GetSection("Frappe:Prod:Key").Get<string>(),
    builder.Configuration.GetSection("Frappe:Prod:Secret").Get<string>()
#endif
    );

builder.Services.AddDbContext<MasterDbContext>(opt =>
{
    opt.AddInterceptors(new DateSetterInterceptor());
#if USE_DB_LOCAL
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Local"));
#endif
#if USE_DB_DEV    
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Dev"));
#endif
#if USE_DB_PROD
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Prod"));
#endif
});

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowAllOrigins",
        builder => builder
#if ALLOW_ALL_ORIGINS
            .AllowAnyOrigin()
#else            
            .WithOrigins(
                #region Http
                "http://dev-api-stage.example.com",
                "http://dev-stage.example.com",
                "http://api-stage.example.com",
                "http://stage.example.com",
                
                "http://localhost:6969", "http://127.0.0.1:6969", "http://203.0.113.10:6969",
                
                "http://localhost:3000", "http://127.0.0.1:3000", "http://203.0.113.10:3000",
                "http://localhost:3001", "http://127.0.0.1:3001", "http://203.0.113.10:3001",
                "http://localhost:3002", "http://127.0.0.1:3002", "http://203.0.113.10:3002",
                "http://localhost:3003", "http://127.0.0.1:3003", "http://203.0.113.10:3003",
                
                "http://localhost:8000", "http://127.0.0.1:8000", "http://203.0.113.10:8000",
                "http://localhost:8001", "http://127.0.0.1:8001", "http://203.0.113.10:8001",
                "http://localhost:8002", "http://127.0.0.1:8002", "http://203.0.113.10:8002",
                "http://localhost:8003", "http://127.0.0.1:8003", "http://203.0.113.10:8003",
                #endregion

                #region Https
                "https://dev-api-stage.example.com",
                "https://dev-stage.example.com",
                "https://api-stage.example.com",
                "https://stage.example.com",
                
                "https://localhost:6969", "https://127.0.0.1:6969", "https://203.0.113.10:6969",
                
                "https://localhost:3000", "https://127.0.0.1:3000", "https://203.0.113.10:3000",
                "https://localhost:3001", "https://127.0.0.1:3001", "https://203.0.113.10:3001",
                "https://localhost:3002", "https://127.0.0.1:3002", "https://203.0.113.10:3002",
                "https://localhost:3003", "https://127.0.0.1:3003", "https://203.0.113.10:3003",
                
                "https://localhost:8000", "https://127.0.0.1:8000", "https://203.0.113.10:8000",
                "https://localhost:8001", "https://127.0.0.1:8001", "https://203.0.113.10:8001",
                "https://localhost:8002", "https://127.0.0.1:8002", "https://203.0.113.10:8002",
                "https://localhost:8003", "https://127.0.0.1:8003", "https://203.0.113.10:8003"
                #endregion
                )
#endif
            .AllowAnyHeader()
            .AllowAnyMethod()
#if ALLOW_ALL_ORIGINS_OFF
            .AllowCredentials()
#endif
            .WithExposedHeaders("status", "Content-Disposition", "Access-Control-Allow-Origin")
    );
});

builder.Services.AddAuthConfig();
builder.Services.AddAutoMapperConfig();
builder.Services.AddSignalRConfig();
builder.Services.AddSwaggerConfig();
builder.Services.AddHttpContextAccessor();

builder.Services.AddServices();

builder.Services.AddCustomControllers();
builder.Services.AddCustomRouting();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddTmpStuff();
#endregion

#region App
var app = builder.Build();

app.UseCustomSwagger();
app.UseHttpsRedirection();
app.UseHsts();
app.UseCors("AllowAllOrigins");
app.UseRouting();
app.UseErrResponseExceptionHandler();
app.UseAuth();
app.UseStaticFiles();

app.UseEndpoints(endpoints =>
{
    endpoints.MapHub<MasterHub>("/hubs/master");
    endpoints.MapControllers();
});

// Seeder
using (var scope = app.Services.CreateScope())
{
    var dataContext = scope.ServiceProvider.GetRequiredService<MasterDbContext>();
    var seeder = new Seeder(dataContext);

    #region Users
    await seeder.SeedSuperAdmin("sa@example.com");
    await seeder.SeedAdmin("a@example.com");
    await seeder.SeedRec("rec@example.com");
    await seeder.SeedDep("dep@example.com");
    #endregion

    //await seeder.SeedDummyCustomers();
    //await seeder.SeedDummyEmployees();
    //await seeder.SeedDummyItems();
    //await seeder.SeedGovernoratesAndCities();
    if (app.Environment.IsDevelopment())
    {
        bool ignoreExistingRecords = false;
    }
}

// Run
app.Run();
#endregion