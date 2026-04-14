using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace Cabesp.Publicador.Web.Extensions
{
    public static class LocalizationServiceExtensions
    {
        public static IServiceCollection ConfigureLocalization(this IServiceCollection services)
        {
            var supportedCultures = new[] { new CultureInfo("pt-BR"), new CultureInfo("en-US") };

            services.Configure<RequestLocalizationOptions>(options =>
            {
                options.DefaultRequestCulture = new RequestCulture("pt-BR");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });

            return services;
        }

        public static void UseLocalizationConfiguration(this IApplicationBuilder app)
        {
            var localizationOptions = app.ApplicationServices.GetService<RequestLocalizationOptions>();
            if (localizationOptions != null)
            {
                app.UseRequestLocalization(localizationOptions);
            }
        }
    }
}
