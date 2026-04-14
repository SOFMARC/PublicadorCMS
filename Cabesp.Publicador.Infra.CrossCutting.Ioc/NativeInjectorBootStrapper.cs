
using Cabesp.Publicador.Application.Interfaces;
using Cabesp.Publicador.Application.Services;
using Cabesp.Publicador.Domain.Interfaces.Repository;
using Cabesp.Publicador.Infra.Data.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Cabesp.Publicador.Application.Validators;
using Cabesp.Publicador.Application.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using static System.Net.Mime.MediaTypeNames;

namespace Cabesp.Publicador.Infra.CrossCutting.Ioc
{
    public class NativeInjectorBootStrapper
    {
        public static void RegisterServices(IServiceCollection services)
        {
            // HTTP Context
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Application Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUsuarioService, UsuarioService>();

            // Repositories
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();

            // Validators
            services.AddScoped<IValidator<CreateUsuarioDto>, CreateUsuarioDtoValidator>();
            services.AddScoped<IValidator<UpdateUsuarioDto>, UpdateUsuarioDtoValidator>();
            services.AddScoped<IValidator<LoginDto>, LoginDtoValidator>();

            // AutoMapper
            services.AddAutoMapper(typeof(Application.Mappings.DomainToDtoMappingProfile));
        }
    }
}
