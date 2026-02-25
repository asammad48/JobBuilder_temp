using Microsoft.Extensions.DependencyInjection;

namespace JobBuilder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Ready for MediatR expansion; intentionally no database registrations here.
        return services;
    }
}
