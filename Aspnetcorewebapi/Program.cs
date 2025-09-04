using Aspnetcorewebapi.Models;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using static Aspnetcorewebapi.Controllers.ReportData;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DealerDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));
var MyAllowSpecificOrigins = "_myspecificorigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:7054")
                          .AllowAnyHeader()
                          .AllowAnyOrigin()
                          .AllowAnyMethod();

                      });
});
// Add services to the container.
builder.Services.AddControllers();
//builder.Services.AddSingleton<ActiveDirectoryService>(new ActiveDirectoryService("192.168.2.12:389", "https://devscheme.merinoindia.com/"));
//builder.Services.AddSingleton<ActiveDirectoryService>(new ActiveDirectoryService("ldap://192.168.2.12:389", "devscheme.merinoindia.com"));



builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "Cookies";
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})


.AddCookie("Cookies")
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
   options.Authority = "https://merinoindia.onelogin.com/oidc/2"; 
    // OIDC issuer URL
    //Production
    options.ClientId = "7a1bfa40-49d8-013e-5329-11f5869469ae246025";
    options.ClientSecret = "7ef22812d106c7144ea9625ea30a1e5c029f66f75f7a147f115fa83e6d81f3d5";
    
    //Development
    //options.ClientId = "20e77e10-2268-013e-8203-11282da033fe246025";
    //options.ClientSecret = "8b915f967d1155195cf6d68b83e0cc0cbaec1ce17600f5bf1bd13c367db61527";
    
    options.ResponseType = "code";
    //options.ClientSecretPost = true;
   options.SkipUnrecognizedRequests = true;
   options.SaveTokens = true;
   options.GetClaimsFromUserInfoEndpoint = true;

   options.Scope.Clear();
   options.Scope.Add("openid");
   options.Scope.Add("profile");
   options.Scope.Add("email");

   options.CallbackPath = "/auth/callback"; // Your redirect URI
   options.TokenValidationParameters = new TokenValidationParameters
   {
       NameClaimType = "name",
       RoleClaimType = "role"
   };

   options.Events = new OpenIdConnectEvents
   {

       OnAuthorizationCodeReceived = async context =>
       {
           // Modify token request to send client credentials in the POST body
           context.TokenEndpointRequest.ClientId = context.Options.ClientId;
           context.TokenEndpointRequest.ClientSecret = context.Options.ClientSecret;
           await Task.CompletedTask;
       },

       //OnTokenValidated = context =>
       //{
       //    // You can log token or claims here
       //    return Task.CompletedTask;
       //},

       OnAuthenticationFailed = context =>
       {
           context.HandleResponse();
           context.Response.Redirect("/auth/error?message=" + context.Exception.Message);
           return Task.CompletedTask;
       }
   };
});



builder.Services.AddDistributedMemoryCache(); // Required for session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<FormOptions>(x =>
{
    x.BufferBody = false;
    x.KeyLengthLimit = 2048; // 2 KiB
    x.ValueLengthLimit = 4194304; // 32 MiB
    x.ValueCountLimit = 2048;// 1024
    x.MultipartHeadersCountLimit = 32; // 16
    x.MultipartHeadersLengthLimit = 32768; // 16384
    x.MultipartBoundaryLengthLimit = 256; // 128
    x.MultipartBodyLengthLimit = 134217728; // 128 MiB
});

//Add the mvc frameworkb fty
builder.Services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 209715;
});

// Add the DbContext with the connection string from the configuration
builder.Services.AddDbContext<Ado_dbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs"))
);
//public void ConfigureServices(IServiceCollection services)
//{
//    services.AddControllers();
//    // Register the ActiveDirectoryService
//    services.AddSingleton<ActiveDirectoryService>(new ActiveDirectoryService("YourLdapServer", "YourDomain"));
//}
var app = builder.Build();



            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);



app.UseRouting();
app.UseCookiePolicy();
app.UseSession();
app.UseAuthentication();
  app.UseAuthorization();

app.MapControllers();

app.Run();
           
        
