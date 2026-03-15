using CarApp.API.Middleware;
using CarApp.Application.Interfaces.Repositories;
using CarApp.Application.Interfaces.Services;
using CarApp.Application.Mappings;
using CarApp.Application.Services;
using CarApp.Infrastructure.Data;
using CarApp.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace CarApp.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // - Controllers ----------

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "CarApp API",
                    Version = "v1"
                });

                options.AddSecurityDefinition("Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Enter: Bearer {your token}"
                    });

                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id   = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                    });
            });

            // - AutoMapper ----------
            builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

            // - Database ----------
            // SQLite connection string available to whole app
            var connStr = builder.Configuration.GetConnectionString("DefaultConnection")!;
            builder.Services.AddSingleton(connStr);

            // - Repositories ----------
            builder.Services.AddScoped<ICarModelRepository, CarModelRepository>();
            builder.Services.AddScoped<IAuthRepository, AuthRepository>();
            builder.Services.AddScoped<ICommissionRepository, CommissionRepository>();
            builder.Services.AddScoped<ILookupRepository, LookupRepository>();

            // - Services ----------
            builder.Services.AddScoped<ICarModelService, CarModelService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ICommissionService, CommissionService>();
            builder.Services.AddScoped<ILookupService, LookupService>();

            // - JWT Authentication ----------
            var jwtKey = builder.Configuration["Jwt:Key"]!;
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });

            // - CORS ----------
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                 policy.WithOrigins("http://localhost:4200")
                       .AllowAnyHeader()
                       .AllowAnyMethod());
            });


            // - build ----------
            var app = builder.Build();

            // Initialize SQLite database
            new DatabaseInitializer(connStr).Initialize();

            // - Middleware ----------

            // Global exception handling middleware
            app.UseMiddleware<ExceptionMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Enable CORS 
            app.UseCors("AllowAngular");
            // Authentication middleware
            app.UseAuthentication();
            // Authorization middleware 
            app.UseAuthorization();
            // Serve static files (for images)
            app.UseStaticFiles();
            // Route to controllers
            app.MapControllers();

            app.Run();
        }
    }
}
