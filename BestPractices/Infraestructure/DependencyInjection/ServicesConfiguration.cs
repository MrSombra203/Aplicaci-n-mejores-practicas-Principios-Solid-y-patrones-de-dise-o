using Best_Practices.Controllers;
using Best_Practices.Factories;
using Best_Practices.Repositories;
using Best_Practices.Strategies;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Infraestructure.DependencyInjection
{
    /// <summary>
    /// Configuración de servicios e inyección de dependencias.
    /// Aquí se registran todas las dependencias necesarias para el funcionamiento de la aplicación.
    /// </summary>
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // Registrar el repositorio: MyVehiclesRepository para pruebas en memoria
            // Cuando la BD esté lista, cambiar a DBVehicleRepository
            services.AddTransient<IVehicleRepository, MyVehiclesRepository>();
            
            // Registrar la estrategia de propiedades por defecto
            services.AddTransient<IVehiclePropertyStrategy, DefaultVehiclePropertyStrategy>();
            
            // Registrar el resolver de factories
            services.AddTransient<VehicleFactoryResolver>();
        }
    }
}
