using Best_Practices.Infraestructure.Factories;
using Best_Practices.Strategies;
using System;
using System.Collections.Generic;

namespace Best_Practices.Factories
{
    /// <summary>
    /// Resolver de factories que permite obtener la factory correcta según el modelo solicitado.
    /// Este patrón facilita la extensión para nuevos modelos sin modificar el código existente.
    /// </summary>
    public class VehicleFactoryResolver
    {
        private readonly Dictionary<string, Func<IVehicleFactory>> _factories;
        private readonly IVehiclePropertyStrategy _propertyStrategy;

        public VehicleFactoryResolver(IVehiclePropertyStrategy propertyStrategy = null)
        {
            _propertyStrategy = propertyStrategy ?? new DefaultVehiclePropertyStrategy();
            
            // Registrar todas las factories disponibles
            _factories = new Dictionary<string, Func<IVehicleFactory>>
            {
                { "Mustang", () => new FordMustangCreator(_propertyStrategy) },
                { "Explorer", () => new FordExplorerCreator(_propertyStrategy) },
                { "Escape", () => new FordEscapeCreator(_propertyStrategy) }
            };
        }

        /// <summary>
        /// Obtiene la factory correspondiente al modelo especificado.
        /// </summary>
        /// <param name="model">El modelo del vehículo (Mustang, Explorer, Escape)</param>
        /// <returns>La factory correspondiente o null si no existe</returns>
        public IVehicleFactory GetFactory(string model)
        {
            if (_factories.ContainsKey(model))
            {
                return _factories[model]();
            }
            return null;
        }
    }
}

