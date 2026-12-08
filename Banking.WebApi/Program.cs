
using Banking.Applications.Interfaces;
using Banking.Applications.Mapping;
using Banking.Applications.Services;
using Banking.Domain.Interfaces;
using Banking.Infrastructure.Data;
using Banking.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Banking.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<AppdbContext>(Options => Options.UseSqlServer(builder.Configuration.GetConnectionString("DC")));
            builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

            builder.Services.AddScoped<IBankingService, BankingService>();
            builder.Services.AddScoped<IBankingRepository, BankingRepository>();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
