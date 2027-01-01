using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RunUp.Areas.Identity;
using RunUp.Data;
using RunUp.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<PolishIdentityErrorDescriber>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews(options =>
{
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustBeANumberAccessor(field => $"Pole {field} musi być liczbą.");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"Wartość „{value}” jest niepoprawna dla pola {field}.");
    messages.SetValueMustNotBeNullAccessor(value => $"Pole nie może być puste.");
    messages.SetMissingBindRequiredValueAccessor(field => $"Brak wartości dla pola {field}.");
});

builder.Services.AddScoped<IRaceService, RaceService>();
builder.Services.AddScoped<IDistanceService, DistanceService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IResultsService, ResultsService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IStatsService, StatsService>();
builder.Services.AddScoped<IOrganizerService, OrganizerService>();

builder.Services.AddSingleton<IAgeCategoryService, AgeCategoryService>();
builder.Services.AddSingleton<IRegistrationStatusService, RegistrationStatusService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
