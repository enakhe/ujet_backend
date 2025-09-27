using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Ujet.Application.Common.Behaviours;
using Ujet.Application.Common.Interfaces.Administrator;
using Ujet.Application.Common.Interfaces.Auth;
using Ujet.Application.Common.Mappings;
using Ujet.Application.Common.Services.Administrator;
using Ujet.Application.Common.Services.Auth;

namespace Ujet.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(typeof(AdministratorMappingProfile).Assembly);
        services.AddAutoMapper(typeof(AuthMappingProfile).Assembly);

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddHttpContextAccessor();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
        });

        return services;
    }
}
