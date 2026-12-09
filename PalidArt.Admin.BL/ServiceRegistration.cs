using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using PalidArt.Admin.Application.Services;
using PalidArt.Admin.BL.Services.Abstracts.External;
using PalidArt.Admin.BL.Services.Abstracts.Internal;
using PalidArt.Admin.BL.Services.Implements.External;
using PalidArt.Admin.BL.Services.Implements.Internal;

namespace PalidArt.Admin.BL;

public static class ServiceRegistration
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
       

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, JWTService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISliderService, SliderService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<ITeamMemberService, TeamMemberService>();
        services.AddScoped<IBlogService, BlogService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ITranslationService, TranslationService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IContactInfoService, ContactInfoService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IHasher, Hasher>();
        return services;
    }

    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssembly(typeof(ServiceRegistration).Assembly);
        return services;
    }
}
