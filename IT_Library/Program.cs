var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ── Dependency Injection registrations ──────────────────────────────────────
//
// Transient  → new instance every time the service is injected
// Scoped     → new instance per HTTP request (shared within the same request)
// Singleton  → one instance for the lifetime of the application
//
builder.Services.AddTransient<IT_Library.Services.IBookService,        IT_Library.Services.BookService>();
builder.Services.AddSingleton<IT_Library.Services.IVisitCounterService, IT_Library.Services.VisitCounterService>();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
