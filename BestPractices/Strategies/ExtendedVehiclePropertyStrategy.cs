using Best_Practices.Models;

namespace Best_Practices.Strategies
{
    /// <summary>
    /// Estrategia extendida que puede ser implementada en el siguiente sprint
    /// para agregar las 20 propiedades adicionales solicitadas por el equipo de negocio.
    /// Este patrón permite agregar nuevas funcionalidades sin modificar código existente,
    /// cumpliendo con el Principio Abierto/Cerrado (OCP).
    /// </summary>
    public class ExtendedVehiclePropertyStrategy : IVehiclePropertyStrategy
    {
        private readonly IVehiclePropertyStrategy _baseStrategy;

        public ExtendedVehiclePropertyStrategy(IVehiclePropertyStrategy baseStrategy)
        {
            _baseStrategy = baseStrategy;
        }

        public void ApplyDefaultProperties(Vehicle vehicle)
        {
            // Primero aplicar las propiedades base
            _baseStrategy.ApplyDefaultProperties(vehicle);

            // Luego agregar las propiedades extendidas del siguiente sprint
            // Estas propiedades pueden ser agregadas aquí sin afectar el código existente
            vehicle.AdditionalProperties["HasSunroof"] = false;
            vehicle.AdditionalProperties["HasLeatherSeats"] = false;
            vehicle.AdditionalProperties["HasHeatedSeats"] = false;
            vehicle.AdditionalProperties["HasCooledSeats"] = false;
            vehicle.AdditionalProperties["HasAdaptiveCruiseControl"] = false;
            vehicle.AdditionalProperties["HasLaneAssist"] = false;
            vehicle.AdditionalProperties["HasBlindSpotMonitoring"] = false;
            vehicle.AdditionalProperties["HasParkingAssist"] = false;
            vehicle.AdditionalProperties["Has360Camera"] = false;
            vehicle.AdditionalProperties["HasWirelessCharging"] = false;
            vehicle.AdditionalProperties["HasAppleCarPlay"] = false;
            vehicle.AdditionalProperties["HasAndroidAuto"] = false;
            vehicle.AdditionalProperties["HasPremiumSoundSystem"] = false;
            vehicle.AdditionalProperties["HasRemoteStart"] = false;
            vehicle.AdditionalProperties["HasKeylessEntry"] = false;
            vehicle.AdditionalProperties["HasPanoramicRoof"] = false;
            vehicle.AdditionalProperties["HasThirdRowSeating"] = false;
            vehicle.AdditionalProperties["HasAllWheelDrive"] = false;
            vehicle.AdditionalProperties["HasTurboEngine"] = false;
            vehicle.AdditionalProperties["HasHybridOption"] = false;
        }
    }
}

