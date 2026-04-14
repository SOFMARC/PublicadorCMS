using Cabesp.Publicador.Domain.Comum.Configuracoes;
using Cabesp.Publicador.Infra.CrossCutting.Ioc;
using Serilog;
using Serilog.Events;
using Cabesp.Publicador.Web.Extensions;
using Cabesp.Publicador.Domain.Interfaces.Services;
using Cabesp.Publicador.Web.Services;
using Cabesp.Publicador.Domain.Services;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Authentication.Cookies;
using Cabesp.Publicador.Infra.Data.Login;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Cabesp.Publicador.Infra.Data.Context;


var builder = WebApplication.CreateBuilder(args);

// Configuração inicial do Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Filter.ByExcluding(x => x.Exception?.Message?.Contains("An existing connection was forcibly closed by the remote host") ?? false)
    .WriteTo.Console()
    .WriteTo.File("logs/app_log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

Log.Information("*** Iniciando a aplicação. (Program.Main) ***");

var configuration = builder.Configuration;

// Configure Serilog
builder.Host.UseSerilog((context, config) =>
{
    config.ReadFrom.Configuration(context.Configuration)
          .Enrich.FromLogContext();
});

//Serviços
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUserManager, UserManager>();
builder.Services.AddScoped<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddScoped<IServicoDeLogin, ServicoDeLogin>();
builder.Services.AddAntiforgery();
builder.Services.Configure<GzipCompressionProviderOptions>(options => options.Level = System.IO.Compression.CompressionLevel.Optimal);
builder.Services.AddResponseCompression();

// Registra dependências
NativeInjectorBootStrapper.RegisterServices(builder.Services);

// Configuração de Localization
builder.Services.ConfigureLocalization();

builder.Services.AddOptions();

builder.Services.AddDbContext<ReembolsoContext>(options => options.UseSqlServer(configuration.GetConnectionString("ReembolsoConnection")));
builder.Services.AddDbContext<Storage>(options => options.UseSqlServer(configuration.GetConnectionString("ReembolsoConnection")));

builder.Services.Configure<AplicacaoOptions>(builder.Configuration.GetSection("Aplicacao"));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.ExpireTimeSpan = TimeSpan.FromHours(9);
                    options.LoginPath = new PathString("/Login/Index");
                    options.LogoutPath = new PathString("/Login/Index");
                    options.AccessDeniedPath = "/Error/401";
                });

var app = builder.Build();

// Configuração do pipeline de middlewares
app.UseExceptionHandler("/Error/ExceptionHandler");
app.UseStatusCodePagesWithReExecute("/Error/{0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Logs de eventos da aplicação
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStarted.Register(() => Log.Information("*** Aplicação iniciada. (ApplicationStarted) ***"));
lifetime.ApplicationStopping.Register(() => Log.Warning("*** Parando a aplicação. (ApplicationStopping) ***"));
lifetime.ApplicationStopped.Register(() => Log.Warning("*** Aplicação parada. (ApplicationStopped) ***"));

app.Run();
