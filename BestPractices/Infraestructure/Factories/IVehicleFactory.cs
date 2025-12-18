using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Interfaz para el Factory Method que permite crear vehículos.
    /// Esta interfaz permite usar inyección de dependencias y facilita las pruebas.
    /// </summary>
    public interface IVehicleFactory
    {
        /// <summary>
        /// Crea un vehículo según la implementación específica de la fábrica.
        /// </summary>
        /// <returns>Una instancia de Vehicle</returns>
        Vehicle Create();
    }
}

