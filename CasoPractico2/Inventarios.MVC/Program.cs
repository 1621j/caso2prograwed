var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient("InventariosApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiUrls:InventariosApi"]!);
});

builder.Services.AddHttpClient("OrdenesApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiUrls:OrdenesApi"]!);
});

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();