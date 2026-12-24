using LoanApplicationMVC.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Register Typed HttpClient for LoanApplicationApi
builder.Services.AddHttpClient<ILoanApiClient, LoanApiClient>(client =>
{
    var baseUrl = builder.Configuration["ApiSettings:BaseUrl"]!;
    client.BaseAddress = new Uri(baseUrl);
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
    pattern: "{controller=Loans}/{action=Index}/{id?}");

app.Run();
