using Hangfire;
using LOS.CustomMiddleware;
using LOS.Data;
using LOS.Interface;
using LOS.Interfaces;
using LOS.Models;
using LOS.Service;
using LOS.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Hangfire;
using Hangfire.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSession();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<ILoanDealService, LoanDealService>();
builder.Services.AddScoped<ISanctionLetterService, SanctionLetterService>();
builder.Services.AddScoped<IDisbursementService, DisbursementService>();
builder.Services.AddScoped<IKycService, KycService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IEligibilityService, EligibilityService>();
builder.Services.AddScoped<ICibilService, CibilService>();
builder.Services.AddScoped<IScoreCardService, ScoreCardService>();
builder.Services.AddScoped<ITrackStatusService, TrackStatusService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IEMISchedule, EMIScheduleService>();


//HangFire
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(
        builder.Configuration.GetConnectionString("dbcon")));

builder.Services.AddHangfireServer();

///

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.Cookie.Name = "LOS.Auth";
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["jwtToken"]; //Do not read token from Authorization header.Read token from jwtToken cookie.
            return Task.CompletedTask;
        }
    };

    options.TokenValidationParameters = new TokenValidationParameters  //These are rules for validating token.
    {
        ValidateIssuer = true, //Check token issuer.
        ValidateAudience = true,  //Check token audience.
        ValidateLifetime = true, //Check token expiry.
        ValidateIssuerSigningKey = true, //Check token signature.

        ValidIssuer = builder.Configuration["Jwt:Issuer"], //Expected issuer value.
        ValidAudience = builder.Configuration["Jwt:Audience"],  //Expected audience value.

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]) //This is the key used to validate token signature. It must be the same key used while generating token.
        )
    };
});

builder.Services.AddAuthorization(); //This enables authorization.

builder.Services.AddDbContext<ApplicationDbContext>(option => option.UseSqlServer
(builder.Configuration.GetConnectionString("dbcon")));

var app = builder.Build();

app.UseHangfireDashboard();
//HangFire
RecurringJob.AddOrUpdate<IEMISchedule>(
    "emi-generator",
    x => x.GeneratePendingEMIs(),
    Cron.Monthly);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<ExceptionMiddleware>();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=EMISchedule}/{action=PendingPayment}/{id?}");

app.Run();
