using MVC01.Middleware;
using MVC01.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ProductStore>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// logs how long every request takes
app.UseMiddleware<RequestTimeMiddleware>();

// inline middleware: runs before and after the next one
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Session"] = "MVC-01";
    await next();
});

// /ping gets its own branch, Run ends it
app.Map("/ping", branch =>
{
    branch.Run(async context =>
    {
        await context.Response.WriteAsync("pong");
    });
});

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

// specific route first, general route last
app.MapControllerRoute(
    name: "shop",
    pattern: "shop/{id:int}",
    defaults: new { controller = "Products", action = "Details" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
