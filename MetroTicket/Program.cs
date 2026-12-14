using System.Reflection;
using log4net;
using log4net.Config;
using MetroTicket.Data;
using MetroTicket.Middleware;
using MetroTicket.Repositories;
using MetroTicket.Services;

var builder = WebApplication.CreateBuilder(args);

GlobalContext.Properties["LogFilePath"] = Path.Combine(builder.Environment.ContentRootPath, "Logs", "metroticket.log");
var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly()!);
XmlConfigurator.Configure(logRepository, new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config")));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<IStationRepository, StationRepository>();
builder.Services.AddScoped<IStationService, StationService>();
builder.Services.AddScoped<IBookTicketRepository, BookTicketRepository>();
builder.Services.AddScoped<IBookTicketService, BookTicketService>();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
