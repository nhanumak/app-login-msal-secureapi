using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration);

builder.Services.AddAuthorization();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular",
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});


var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("Angular");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.Identity.Web;

//var builder = WebApplication.CreateBuilder(args);


//builder.Services.AddAuthentication(
//    JwtBearerDefaults.AuthenticationScheme)
//    .AddMicrosoftIdentityWebApi(
//        builder.Configuration.GetSection("AzureAd"));


//builder.Services.AddAuthorization();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("Angular",
//        policy =>
//        {
//            policy.WithOrigins(
//                "http://localhost:4200")
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//        });
//});

//builder.Services.AddControllers();
//// Add services to the container.
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
////builder.Services.AddOpenApi();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
////if (app.Environment.IsDevelopment())
////{
////    app.MapOpenApi();
////}

//app.UseHttpsRedirection();

//app.UseCors("Angular");

//app.UseAuthentication();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();
