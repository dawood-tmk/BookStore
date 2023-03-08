


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

var app = builder.Build();


//app.MapGet("/", () => "Hello World!");
app.UseRouting();


app.UseEndpoints(endpoints =>
{
    endpoints.MapDefaultControllerRoute();
    

});

app.Run();

