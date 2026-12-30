using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Kudurru.BLL.Interfaces;
using Kudurru.BLL.Services;
using Kudurru.BLL.Validators.Identity;

namespace Kudurru.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddAutoMapper(c => c.AddMaps(Assembly.GetExecutingAssembly()));

        services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();

        services.AddScoped<ISiteService, SiteService>();

        return services;
    }
}