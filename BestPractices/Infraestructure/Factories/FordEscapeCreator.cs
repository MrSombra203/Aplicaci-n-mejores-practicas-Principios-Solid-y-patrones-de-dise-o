using Best_Practices.ModelBuilders;
using Best_Practices.Models;
using Best_Practices.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Factory Method concreto para crear vehículos Ford Escape.
    /// Implementa el nuevo modelo solicitado por el equipo de negocio:
    /// - Color: Red
    /// - Marca: Ford
    /// - Modelo: Escape
    /// Utiliza el patrón Builder para construir el vehículo y el patrón Strategy
    /// para aplicar propiedades por defecto.
    /// </summary>
    public class FordEscapeCreator : Creator
    {
        private readonly IVehiclePropertyStrategy _propertyStrategy;

        public FordEscapeCreator(IVehiclePropertyStrategy propertyStrategy = null)
        {
            _propertyStrategy = propertyStrategy ?? new DefaultVehiclePropertyStrategy();
        }

        public override Vehicle Create()
        {
            var builder = new CarBuilder();
            var vehicle = builder
                .SetModel("Escape")
                .SetColor("Red")
                .SetBrand("Ford")
                .Build();
            
            // Aplicar propiedades por defecto usando Strategy Pattern
            _propertyStrategy.ApplyDefaultProperties(vehicle);
            
            return vehicle;
        }
    }
}

