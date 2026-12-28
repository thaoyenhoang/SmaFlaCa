using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using SmaFlaCa_BLL.Services;
using SmaFlaCa_DAL.Repositories;
using SmaFlaCa_Domain.Models;
using SmaFlaCa_IBLL.Interfaces;
using SmaFlaCa_IDAL.Interfaces;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
try
{
    var connectionString = builder.Configuration.GetConnectionString("FlashcardDB");

    builder.Services.AddScoped<IDeckRepository>(
    _ => new DeckRepository(connectionString));
    builder.Services.AddScoped<IDeckService, DeckService>();

    builder.Services.AddScoped<IFlashcardRepository>(
        _ => new FlashcardRepository(connectionString));
    builder.Services.AddScoped<IFlashcardService, FlashcardService>();

    builder.Services.AddScoped<IFeedbackRepository>(
      _ => new FeedbackRepository(connectionString));
    builder.Services.AddScoped<IFeedbackService, FeedbackService>();

    builder.Services.AddScoped<IUserAuthenticationRepository>(
        _ => new UserAuthenticationRepository(connectionString));
    builder.Services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();
    builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
    builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

    builder.Services.AddScoped<ICardReviewRepository>(
        _ => new CardReviewRepository(connectionString));
    builder.Services.AddScoped<ICardReviewService, CardReviewService>();

    builder.Services.AddScoped<ILibraryRepository>(
       _ => new LibraryRepository(connectionString));
    builder.Services.AddScoped<ILibraryService, LibraryService>();
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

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
app.UseAuthentication();


app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
