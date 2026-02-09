using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NetStarter.Application.Interfaces;
using NetStarter.Application.Services;

namespace NetStarter.Application.Registration;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ServiceRegistration).Assembly);
        services.AddValidatorsFromAssembly(typeof(ServiceRegistration).Assembly);
        services.AddScoped(typeof(ICrudService<,,,>), typeof(CrudService<,,,>));
        services.AddScoped<ISampleEntityService, SampleEntityService>();
        services.AddScoped<ILanguageService, LanguageService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<ISettingService, SettingService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IProductCategoryService, ProductCategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IGalleryService, GalleryService>();

        return services;
    }
}
