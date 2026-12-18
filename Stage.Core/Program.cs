#define USE_FIREBASE_OFF
#define SET_LEGACY_TIMESTAMP
#define RUN_PLAYGROUND_APP_OFF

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
// FrappeClient.Init(
//     builder.Configuration.GetSection("Frappe:BaseUrl").Get<string>(),
//     builder.Configuration.GetSection("Frappe:Key").Get<string>(),
//     builder.Configuration.GetSection("Frappe:Secret").Get<string>()
//     );
TexaClient.Init(
    builder.Configuration.GetSection("Texa:Url").Get<string>(),
    builder.Configuration.GetSection("Texa:Code").Get<string>()
    );

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrEmpty(connectionString))
{
    // Ensure the application cannot start if the critical connection string is missing
    throw new InvalidOperationException("Connection string 'Default' not found or empty in configuration.");
}
builder.Services.AddDbContext<MasterDbContext>(opt =>
{
    opt.AddInterceptors(new DateSetterInterceptor());
    opt.UseNpgsql(connectionString);
});

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowAllOrigins",
        policy => policy
            .WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithExposedHeaders("status", "Content-Disposition")
    );
});
builder.Services.AddSingleton<ISchemaExtractor>(
    _ => new PostgresSchemaExtractor(connectionString)); 
builder.Services.AddScoped<IDbExecutor>(
    _ => new PostgresDbExecutor(connectionString));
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
app.UseMiddleware<BasicAuthMiddleware>(builder.Configuration);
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
    //await seeder.SeedSuperAdmin("sa@example.com");
    //await seeder.SeedAdmin("a@example.com");
    //await seeder.SeedRec("rec@example.com");
    //await seeder.SeedDep("dep@example.com");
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