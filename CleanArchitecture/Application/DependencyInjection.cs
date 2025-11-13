using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using MediatR;
using AutoMapper;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Đăng ký AutoMapper
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Đăng ký MediatR
            // Điều này sẽ quét assembly hiện tại (Application) để tìm các triển khai IRequest và IRequestHandler
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}
