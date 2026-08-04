using Microsoft.EntityFrameworkCore;
using PaymentSystem.Application.Queues;
using PaymentSystem.Application.Workers;
using PaymentSystem.Data;
using PaymentSystem.Domain.Factories;
using PaymentSystem.Domain.Repositories;
using PaymentSystem.Semantic;

namespace PaymentSystem.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPaymentSystemServices(this IServiceCollection services)
        {
            #region Application Services
            services.AddScoped<PaymentProcessorService>();
            services.AddScoped<PaymentRequestService>();
            services.AddScoped<PaymentValidateService>();
            #endregion

            #region Repositories
            services.AddScoped<PaymentProcessRepository>();
            services.AddScoped<PaymentRequestRepository>();
            services.AddScoped<PaymentRepository>();
            services.AddScoped<PaymentValidatorRepository>();
            #endregion

            #region Factories
            services.AddScoped<PayeeFactory>();
            services.AddScoped<PayingAgentFactory>();
            services.AddScoped<PaymentFactory>();
            services.AddScoped<PaymentRequestFactory>();
            services.AddScoped<PaymentProcessFactory>();
            services.AddScoped<PaymentValidationFactory>();
            #endregion

            #region Semantic
            services.AddScoped<PaymentProcessor>();
            #endregion

            #region Queues
            services.AddScoped<PaymentProcessQueue>();
            services.AddScoped<PaymentRequestQueue>();
            services.AddScoped<PaymentValidateQueue>();
            #endregion

            #region Syntatic
            services.AddScoped<PaymentProcessor>();
            #endregion


            return services;
        }

        public static IServiceCollection AddPaymentSystemInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<PaymentSystemDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
    }
}
