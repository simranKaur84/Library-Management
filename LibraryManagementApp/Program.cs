using LibraryManagementApp.Services.Author;
using LibraryManagementApp.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Logging.AddConsole();

// register the services
builder.Services.AddScoped<IAuthorService, AuthorService>();

builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection("Api"));

builder.Services.AddHttpClient<IApiHelper, ApiHelper>((sp, http) =>
{
    var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApiOptions>>().Value;
    http.BaseAddress = new Uri(opts.BaseUrl);
});

builder.Services.AddHttpClient<IApiHelper, ApiHelper>(http =>
{
    http.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]!);
});

builder.Services.AddScoped<IAuthorService, AuthorService>();


var app = builder.Build();
var logger = app.Logger;

// var logger  = app.Services.GetRequiredService<ILogger<Program>>();
// logger.LogInformation("Application Started");
// app.MapGet("/",()=> "Hello World !!");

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
