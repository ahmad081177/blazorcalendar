using Microsoft.Extensions.DependencyInjection;
using CalendarLib.Services;

namespace CalendarLib.Extensions
{
    /// <summary>
    /// Extension methods for registering CalendarLib services
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the Calendar Widget services. 
        /// Consumer must provide their implementation of ICalendarService
        /// </summary>
        /// <typeparam name="TCalendarService">The consumer's implementation of ICalendarService</typeparam>
        public static IServiceCollection AddCalendarWidget<TCalendarService>(this IServiceCollection services)
            where TCalendarService : class, ICalendarService
        {
            services.AddScoped<ICalendarService, TCalendarService>();
            return services;
        }
    }
}
