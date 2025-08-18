using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;

using Demo.Application.Interfaces;
using Demo.Infrastructure.DBContext;
using Demo.Infrastructure.Repositories;
using Demo.Application.Services;


namespace Demo.Adapters.WebApi
{
    public class Startup
    {
            public IConfiguration Configuration { get; }

            public Startup(IConfiguration configuration)
            {
                Configuration = configuration;
            }

            public void ConfigureServices(IServiceCollection services)
            {
               // Configure SQLite connection
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(Configuration.GetConnectionString("DefaultConnection")));

            // Configure logging
            services.AddLogging(configure =>
            {
                configure.AddConsole(); // Use the Console logger
                configure.AddConfiguration(Configuration.GetSection("Logging"));
            });

            services.AddScoped<IAccountsRepository, AccountsRepository>();
services.AddScoped<IAccountsService, AccountsService>();
services.AddScoped<ITransactionsRepository, TransactionsRepository>();
services.AddScoped<ITransactionsService, TransactionsService>();
      
            services.AddControllers();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("1.0.0", new OpenApiInfo { Title = "Banking API", Version = "1.0.0" });
            });
        }

        public void Configure(IApplicationBuilder app)
        {
            app.UseRouting();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/1.0.0/swagger.json", "Banking API 1.0.0"));

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            // Example usage of logger
            logger.LogInformation("Application started.");
        }
    }
}
