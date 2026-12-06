using IeradumuParvaldnieks.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Serviss ieradumu ieladei no API
builder.Services.AddScoped<IeradumuApiService>();

builder.Services.AddHttpClient("IeradumuApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7239/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Atver ieradumu sarakstu ka galveno lapu
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Ieradumi}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
