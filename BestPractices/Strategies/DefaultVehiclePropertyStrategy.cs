using Best_Practices.Models;
using System;

namespace Best_Practices.Strategies
{
    /// <summary>
    /// Estrategia que aplica propiedades por defecto a los vehículos.
    /// Incluye el año actual y permite agregar hasta 20 propiedades adicionales.
    /// Este patrón Strategy permite agregar nuevas propiedades sin modificar la clase Vehicle,
    /// cumpliendo con el Principio Abierto/Cerrado (OCP) de SOLID.
    /// </summary>
    public class DefaultVehiclePropertyStrategy : IVehiclePropertyStrategy
    {
        public void ApplyDefaultProperties(Vehicle vehicle)
        {
            // Agregar el año actual si no está establecido
            if (vehicle.Year == 0)
            {
                vehicle.Year = DateTime.Now.Year;
            }


            // Agregar propiedades por defecto adicionales
            // Estas propiedades pueden ser extendidas en el siguiente sprint sin modificar esta clase
            vehicle.AdditionalProperties["ManufacturingDate"] = DateTime.Now;
            vehicle.AdditionalProperties["IsNew"] = true;
            vehicle.AdditionalProperties["WarrantyYears"] = 3;
            vehicle.AdditionalProperties["MaintenanceInterval"] = 5000; // millas
            vehicle.AdditionalProperties["MaxSpeed"] = 120; // mph
            vehicle.AdditionalProperties["SeatingCapacity"] = 5;
            vehicle.AdditionalProperties["FuelType"] = "Gasoline";
            vehicle.AdditionalProperties["TransmissionType"] = "Automatic";
            vehicle.AdditionalProperties["DriveType"] = "FWD";
            vehicle.AdditionalProperties["EngineSize"] = 2.0; // litros
            vehicle.AdditionalProperties["Horsepower"] = 200;
            vehicle.AdditionalProperties["Torque"] = 250; // lb-ft
            vehicle.AdditionalProperties["CargoCapacity"] = 20; // pies cúbicos
            vehicle.AdditionalProperties["TowingCapacity"] = 2000; // libras
            vehicle.AdditionalProperties["GroundClearance"] = 6.5; // pulgadas
            vehicle.AdditionalProperties["FuelEconomyCity"] = 25; // mpg
            vehicle.AdditionalProperties["FuelEconomyHighway"] = 30; // mpg
            vehicle.AdditionalProperties["SafetyRating"] = 5;
            vehicle.AdditionalProperties["HasNavigation"] = true;
            vehicle.AdditionalProperties["HasBluetooth"] = true;
            vehicle.AdditionalProperties["HasBackupCamera"] = true;
        }
    }
}

