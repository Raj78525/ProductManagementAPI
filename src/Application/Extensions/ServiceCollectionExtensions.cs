using Application.Interfaces;
using Application.Mapping;
using Application.Services;
using Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ProductMappingProfile));
        services.AddValidatorsFromAssemblyContaining<ProductRequestDtoValidator>();
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
