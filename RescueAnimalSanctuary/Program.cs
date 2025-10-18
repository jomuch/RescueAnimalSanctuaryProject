using Microsoft.EntityFrameworkCore;
using RescueAnimalSanctuary.Data;
using RescueAnimalSanctuary.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SanctuaryDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IAnimalService, AnimalService>();
builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks().AddDbContextCheck<SanctuaryDbContext>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
app.UseExceptionHandler("/Home/Error");
app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Animals}/{action=Index}/{id?}");
app.MapHealthChecks("/healthz");
app.Run();
