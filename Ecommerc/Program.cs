var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();


app.Use(async (context, next) =>
{
    Console.WriteLine("Helllo 01");
    await next( context);
    Console.WriteLine("Bye 01");
});
app.Use(async (context, next) =>
{
    Console.WriteLine("Helllo 02");
    await next(context);
    Console.WriteLine("Bye 02");
});
app.Run();


app.UseMiddleware<Ecommerc.CustomMiddleWare.RequestTimingMiddleWare>();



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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
