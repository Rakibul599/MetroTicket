using MetroTicket.Data;
using MetroTicket.Options;
using MetroTicket.Repositories;
using MetroTicket.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.Configure<FareSettings>(
    builder.Configuration.GetSection(FareSettings.SectionName));

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<IStationRepository, StationRepository>();
builder.Services.AddScoped<IStationService, StationService>();
builder.Services.AddScoped<IBookTicketRepository, BookTicketRepository>();
builder.Services.AddScoped<IBookTicketService, BookTicketService>();

var app = builder.Build();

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
app.MapGet("/", () => Results.Redirect("/Stations"));
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Stations}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapFallback(context =>
{
    if (HttpMethods.IsGet(context.Request.Method) &&
        !context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.Redirect("/Stations");
        return Task.CompletedTask;
    }

    context.Response.StatusCode = StatusCodes.Status404NotFound;
    return Task.CompletedTask;
});

app.Run();
