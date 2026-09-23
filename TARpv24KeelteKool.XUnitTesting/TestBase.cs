using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TARpv24KeelteKool.XUnitTesting.Macros;
using TARpv24KeelteKool.XUnitTesting.Mock;
namespace TARpv24KeelteKool.XUnitTesting
{
    internal abstract class TestBase
    {
        protected IServiceProvider serviceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetServices(services);
            serviceProvider = services.BuildServiceProvider();
        }

        /// <summary>
        /// Seame üles testide läbiviimiseks vajalikud kontrollerid muljalt projektist
        /// See meetod annab ka mälusoleva andmebaasi, mida testideks kasutada
        /// VIPER-tüüpi projektis toimub kui program.cs analoog, ent lühidal kujul
        /// </summary>
        /// <param name="services"></param>kollektor kuhu kontrolleri

        public virtual void SetServices(ServiceCollection services)
        {
            // services.AddScoped<ISpaceshipServices, SpaceshipServices>();
            services.AddScoped<SpaceshipController>();
            services.AddScoped<IHostEnvironment, MockIHostEnvironment>();

            services.AddDbContext<TARpv24KeelteKoolContext>(x =>
            {
                x.UseInMemoryDatabase("TEST");
                x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });

            RegisterMacros(services);
        }
        public void Despose()
        {

        }
        /// <summary>
        /// Leia üles kindel teenus, teenusepakkujalt
        /// serviceProvider omab kontrollirite instantse, ning GetService hangib selle
        /// X tüüpi kontrolleri
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>

        protected T Svc<T>()
        {
            return serviceProvider.GetService<T>();
        }
        /// <summary>
        /// Registreerib macrodes teenusied kui nad ei ole liidesed ja ei ole abstraktsed
        /// On vaja test setupide seadistuseks
        /// Makro --> Teenus
        /// </summary>
        /// <param name="services">Teenused, siia lisatakse macro</param>


        private void RegisterMacros (ServiceCollection services)
        {
            var macroBaseType = typeof(IMacros);

            var macros = macroBaseType.Assembly.GetTypes().Where(t => macroBaseType.IsAssignableFrom(t)
            && !t.IsInterface && !t.IsAbstract);

            foreach (var macro in macros)
            {
                services.AddSingleton(macro);
            }
        }
    }
}