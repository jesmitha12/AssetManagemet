
using AssetManagementMT6.Repositories;
using AssetManagementMT6.Services;
using AssetManagemetMT6.Models;
using AssetManagemetMT6.Repositories;
using AssetManagemetMT6.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AssetManagemetMT6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

             //1-connection string as middleware
            builder.Services.AddDbContext<AssetManagementContext>(o =>
                o.UseSqlServer(builder.Configuration.GetConnectionString("WebApiDBConnection")));

            //service and repo implementation
            builder.Services.AddScoped<IAssetRepository, AssetRepositoryImpl>();
            builder.Services.AddScoped<IAssetService, AssetServiceImpl>();
            builder.Services.AddScoped<ILoginRepository, LoginRepositoryImpl>();
            builder.Services.AddScoped<ILoginService,LoginService>();


            //configuring the json option to quick fix cycles ignore cycles better than json ingnore annotation
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = 
                        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.WriteIndented = true;
                });



            //SWAGGER

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            //jwt authentication
            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Issuer"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
                });
            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();


            
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
