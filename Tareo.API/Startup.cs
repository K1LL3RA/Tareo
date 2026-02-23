using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business;
using Tareo.Business.Interfaces;
using Tareo.Business.Interfaces.Util;
using Tareo.Business.Util;
using Tareo.DataAccess;
using Tareo.DataAccess.Interfaces;
using Tareo.DataAccess.Interfaces.Reporte;
using Tareo.DataAccess.Reporte;
using Tareo.Infrastructure.Interfaces.Provider;
using Tareo.Infrastructure.Provider;

namespace Tareo.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<IUsuarioBusiness, UsuarioBusiness>();
            services.AddScoped<IUsuarioMenuBusiness, UsuarioMenuBusiness>();
            services.AddScoped<IClienteBusiness, ClienteBusiness>();
            services.AddScoped<IUnidadClienteBusiness, UnidadClienteBusiness>();
            services.AddScoped<IContratoClienteBusiness, ContratoClienteBusiness>();
            services.AddScoped<IItemBusiness, ItemBusiness>();
            services.AddScoped<IRecursoBusiness, RecursoBusiness>();
            services.AddScoped<ICargoRecursoBusiness, CargoRecursoBusiness>();
            services.AddScoped<IFrenteClienteBusiness, FrenteClienteBusiness>();
            services.AddScoped<ICotizacionClienteRecursoBusiness, CotizacionClienteRecursoBusiness>();
            services.AddScoped<ITipoTareoBusiness, TipoTareoBusiness>();
            services.AddScoped<ITareoBusiness, TareoBusiness>();
            services.AddScoped<IValorizacionBusiness, ValorizacionBusiness>();
            services.AddScoped<ICotizacionClienteBusiness, CotizacionClienteBusiness>();
            services.AddScoped<ICotizacionClienteConceptoBusiness, CotizacionClienteConceptoBusiness>();
            services.AddScoped<ITareoConceptoCotizacionBusiness, TareoConceptoCotizacionBusiness>();
            services.AddScoped<IValorizacionAdjuntoBusiness, ValorizacionAdjuntoBusiness>();
            services.AddScoped<IUtilExcelBusiness, UtilExcelBusiness>();
            services.AddScoped<IConceptoBusiness, ConceptoBusiness>();

            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IUsuarioMenuRepository, UsuarioMenuRepository>();
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IUnidadClienteRepository, UnidadClienteRepository>();
            services.AddScoped<IContratoClienteRepository, ContratoClienteRepository>();
            services.AddScoped<IItemRepository, ItemRepository>();
            services.AddScoped<IRecursoRepository, RecursoRepository>();
            services.AddScoped<ICargoRecursoRepository, CargoRecursoRepository>();
            services.AddScoped<IFrenteClienteRepository, FrenteClienteRepository>();
            services.AddScoped<ICotizacionClienteRecursoRepository, CotizacionClienteRecursoRepository>();
            services.AddScoped<ITipoTareoRepository, TipoTareoRepository>();
            services.AddScoped<ITareoRepository, TareoRepository>();
            services.AddScoped<IValorizacionRepository, ValorizacionRepository>();
            services.AddScoped<ITipoCambioRepository, TipoCambioRepository>();
            services.AddScoped<ICotizacionClienteRepository, CotizacionClienteRepository>();
            services.AddScoped<ICotizacionClienteConceptoRepository, CotizacionClienteConceptoRepository>();
            services.AddScoped<ITareoConceptoCotizacionRepository, TareoConceptoCotizacionRepository>();
            services.AddScoped<IValorizacionConceptoCotizacionRepository, ValorizacionConceptoCotizacionRepository>();
            services.AddScoped<IValorizacionAdjuntoRepository, ValorizacionAdjuntoRepository>();
            services.AddScoped<IReporteValorizacionRepository, ReporteValorizacionRepository>();
            services.AddScoped<IReporteTareoRepository, ReporteTareoRepository>();
            services.AddScoped<IConceptoRepository, ConceptoRepository>();

            services.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>();
            //services.AddCors();
            services.AddControllers();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "API del Sistema de Tareos", Version = "v1" });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //Para migracion a Azure ini
            var cultureInfo = (CultureInfo)CultureInfo.CurrentCulture.Clone();
            cultureInfo.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
            //cultureInfo.NumberFormat.NumberDecimalSeparator = ".";
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
            //Para migracion a Azure fin

            //app.UseCors(options => options.WithOrigins("http://localhost:3000").AllowAnyMethod());
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tareo.API v1"));
            }

            //app.UseHttpsRedirection(); // Disabled: running over HTTP in dev environment

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
