using Best_Practices.Models;

namespace Best_Practices.Strategies
{
    /// <summary>
    /// Interfaz que define la estrategia para agregar propiedades por defecto a un vehículo.
    /// Permite extender las propiedades sin modificar la clase Vehicle (Principio Abierto/Cerrado).
    /// </summary>
    public interface IVehiclePropertyStrategy
    {
        /// <summary>
        /// Aplica las propiedades por defecto al vehículo.
        /// </summary>
        /// <param name="vehicle">El vehículo al que se le aplicarán las propiedades</param>
        void ApplyDefaultProperties(Vehicle vehicle);
    }
}

