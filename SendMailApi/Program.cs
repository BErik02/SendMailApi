
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using Scalar.AspNetCore;

namespace SendMailApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("Mysql");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Database connection string 'ConnectionStrings:Mysql' is missing.");
            }

            var mysqlConnectionString = new MySqlConnectionStringBuilder(connectionString)
            {
                Database = "Sendmail"
            }.ConnectionString;

            builder.Services.AddDbContext<Models.SendmailContext>(options =>
                options.UseMySQL(mysqlConnectionString));
            builder.Services.AddScoped<Services.Interfaces.ISend, Services.Send>();
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
