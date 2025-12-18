# Guía de Implementación - Mejores Prácticas SOLID y Patrones de Diseño

## Resumen de Implementación

Este proyecto implementa una solución completa aplicando principios SOLID y múltiples patrones de diseño para resolver los problemas identificados en el código original.

## Cambios Implementados

### 1. Propiedad Year y Propiedades Extensibles

**Archivos modificados:**
- `BestPractices/Models/Vehicle.cs`: Agregada propiedad `Year` y `AdditionalProperties` (Dictionary)
- `BestPractices/Models/Car.cs`: Actualizado constructor para aceptar `year`
- `BestPractices/ModelBuilders/CarBuilder.cs`: Agregado método `SetYear()` y propiedad `Year`

**Resultado:**
- Los vehículos ahora tienen la propiedad `Year` que se establece automáticamente al año actual
- Se agregó un diccionario `AdditionalProperties` para almacenar propiedades adicionales de manera extensible

### 2. Patrón Strategy para Propiedades por Defecto

**Archivos creados:**
- `BestPractices/Strategies/IVehiclePropertyStrategy.cs`: Interfaz del patrón Strategy
- `BestPractices/Strategies/DefaultVehiclePropertyStrategy.cs`: Implementación base con año actual y 20 propiedades por defecto
- `BestPractices/Strategies/ExtendedVehiclePropertyStrategy.cs`: Implementación extendida para el siguiente sprint

**Propiedades por defecto agregadas:**
1. ManufacturingDate (fecha de manufactura)
2. IsNew (es nuevo)
3. WarrantyYears (años de garantía)
4. MaintenanceInterval (intervalo de mantenimiento)
5. MaxSpeed (velocidad máxima)
6. SeatingCapacity (capacidad de asientos)
7. FuelType (tipo de combustible)
8. TransmissionType (tipo de transmisión)
9. DriveType (tipo de tracción)
10. EngineSize (tamaño del motor)
11. Horsepower (caballos de fuerza)
12. Torque (torque)
13. CargoCapacity (capacidad de carga)
14. TowingCapacity (capacidad de remolque)
15. GroundClearance (altura libre del suelo)
16. FuelEconomyCity (economía de combustible ciudad)
17. FuelEconomyHighway (economía de combustible carretera)
18. SafetyRating (calificación de seguridad)
19. HasNavigation (tiene navegación)
20. HasBluetooth (tiene Bluetooth)
21. HasBackupCamera (tiene cámara de respaldo)

**Ventajas:**
- Fácil agregar nuevas propiedades sin modificar la clase `Vehicle`
- Permite diferentes estrategias para diferentes tipos de vehículos
- Preparado para el siguiente sprint con `ExtendedVehiclePropertyStrategy`

### 3. Factory Method para Modelo Escape

**Archivos creados/modificados:**
- `BestPractices/Infraestructure/Factories/IVehicleFactory.cs`: Interfaz para el Factory Method
- `BestPractices/Infraestructure/Factories/FordEscapeCreator.cs`: Nueva factory para el modelo Escape
- `BestPractices/Infraestructure/Factories/FordMustangCreator.cs`: Actualizado para usar Strategy
- `BestPractices/Infraestructure/Factories/FordExplorerCreator.cs`: Actualizado para usar Strategy
- `BestPractices/Infraestructure/Factories/Creator.cs`: Actualizado para implementar `IVehicleFactory`
- `BestPractices/Factories/VehicleFactoryResolver.cs`: Resolver para obtener la factory correcta

**Especificaciones del modelo Escape:**
- Color: Red
- Marca: Ford
- Modelo: Escape
- Año: Actual (aplicado automáticamente por Strategy)

**Ventajas:**
- Fácil agregar nuevos modelos creando nuevas factories
- Cada factory encapsula la lógica de creación específica
- Usa inyección de dependencias para Strategy

### 4. Refactorización del HomeController

**Archivos modificados:**
- `BestPractices/Controllers/HomeController.cs`: Refactorizado para usar inyección de dependencias

**Cambios:**
- Eliminada la creación directa de factories (`new FordMustangCreator()`)
- Agregado `VehicleFactoryResolver` mediante inyección de dependencias
- Agregado método `AddEscape()` para el nuevo modelo
- Mejorado el manejo de errores con try-catch y logging

**Ventajas:**
- Cumple con el principio de inversión de dependencias (DIP)
- Más fácil de probar mediante mock de dependencias
- Código más limpio y mantenible

### 5. Configuración de Servicios

**Archivos modificados:**
- `BestPractices/Infraestructure/DependencyInjection/ServicesConfiguration.cs`: Actualizado para registrar nuevas dependencias

**Servicios registrados:**
- `IVehicleRepository` → `MyVehiclesRepository` (para pruebas sin BD)
- `IVehiclePropertyStrategy` → `DefaultVehiclePropertyStrategy`
- `VehicleFactoryResolver` como servicio transitorio

**Nota:** Cuando la base de datos esté lista, cambiar `MyVehiclesRepository` por `DBVehicleRepository` en la configuración.

### 6. Actualización de la Vista

**Archivos modificados:**
- `BestPractices/Views/Home/Index.cshtml`: Agregada columna "Año" y botón para agregar Escape

**Cambios:**
- Nueva columna "Año" en la tabla de vehículos
- Nuevo botón "Add Escape" junto a los otros modelos
- Mejoras en el estilo de los botones

## Estructura de Archivos

```
BestPractices/
├── Controllers/
│   └── HomeController.cs (refactorizado)
├── Factories/
│   └── VehicleFactoryResolver.cs (nuevo)
├── Infraestructure/
│   ├── DependencyInjection/
│   │   └── ServicesConfiguration.cs (actualizado)
│   ├── Factories/
│   │   ├── IVehicleFactory.cs (nuevo)
│   │   ├── Creator.cs (actualizado)
│   │   ├── FordMustangCreator.cs (actualizado)
│   │   ├── FordExplorerCreator.cs (actualizado)
│   │   └── FordEscapeCreator.cs (nuevo)
│   └── Singletons/
│       └── VehicleCollection.cs
├── ModelBuilders/
│   └── CarBuilder.cs (actualizado)
├── Models/
│   ├── Vehicle.cs (actualizado)
│   ├── Car.cs (actualizado)
│   └── ...
├── Repositories/
│   ├── IVehicleRepository.cs
│   ├── MyVehiclesRepository.cs (para pruebas)
│   └── DBVehicleRepository.cs (para cuando BD esté lista)
├── Strategies/
│   ├── IVehiclePropertyStrategy.cs (nuevo)
│   ├── DefaultVehiclePropertyStrategy.cs (nuevo)
│   └── ExtendedVehiclePropertyStrategy.cs (nuevo)
└── Views/
    └── Home/
        └── Index.cshtml (actualizado)
```

## Cómo Usar la Solución

### Agregar un Nuevo Modelo

1. Crear una nueva clase que extienda `Creator`:
```csharp
public class FordF150Creator : Creator
{
    private readonly IVehiclePropertyStrategy _propertyStrategy;

    public FordF150Creator(IVehiclePropertyStrategy propertyStrategy = null)
    {
        _propertyStrategy = propertyStrategy ?? new DefaultVehiclePropertyStrategy();
    }

    public override Vehicle Create()
    {
        var builder = new CarBuilder();
        var vehicle = builder
            .SetModel("F150")
            .SetColor("Blue")
            .SetBrand("Ford")
            .Build();
        
        _propertyStrategy.ApplyDefaultProperties(vehicle);
        return vehicle;
    }
}
```

2. Registrar la factory en `VehicleFactoryResolver`:
```csharp
_factories.Add("F150", () => new FordF150Creator(_propertyStrategy));
```

3. Agregar método en `HomeController`:
```csharp
[HttpGet]
public IActionResult AddF150()
{
    var factory = _factoryResolver.GetFactory("F150");
    var vehicle = factory.Create();
    _vehicleRepository.AddVehicle(vehicle);
    return Redirect("/");
}
```

### Agregar Nuevas Propiedades en el Siguiente Sprint

1. Crear una nueva estrategia que extienda la base:
```csharp
public class Sprint2PropertyStrategy : IVehiclePropertyStrategy
{
    private readonly IVehiclePropertyStrategy _baseStrategy;

    public Sprint2PropertyStrategy(IVehiclePropertyStrategy baseStrategy)
    {
        _baseStrategy = baseStrategy;
    }

    public void ApplyDefaultProperties(Vehicle vehicle)
    {
        _baseStrategy.ApplyDefaultProperties(vehicle);
        
        // Agregar nuevas propiedades del sprint 2
        vehicle.AdditionalProperties["NewProperty1"] = value1;
        vehicle.AdditionalProperties["NewProperty2"] = value2;
        // ... más propiedades
    }
}
```

2. Actualizar la configuración de servicios para usar la nueva estrategia:
```csharp
services.AddTransient<IVehiclePropertyStrategy, Sprint2PropertyStrategy>();
```

### Cambiar a Base de Datos cuando esté Lista

1. Implementar `DBVehicleRepository`:
```csharp
public class DBVehicleRepository : IVehicleRepository
{
    private readonly DbContext _context;

    public DBVehicleRepository(DbContext context)
    {
        _context = context;
    }

    public void AddVehicle(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        _context.SaveChanges();
    }

    // ... implementar otros métodos
}
```

2. Cambiar la configuración en `ServicesConfiguration.cs`:
```csharp
services.AddTransient<IVehicleRepository, DBVehicleRepository>();
```

## Principios SOLID Aplicados

1. **Single Responsibility Principle (SRP)**: Cada clase tiene una única responsabilidad
2. **Open/Closed Principle (OCP)**: Abierto para extensión, cerrado para modificación
3. **Liskov Substitution Principle (LSP)**: Las implementaciones pueden sustituirse por sus interfaces
4. **Interface Segregation Principle (ISP)**: Interfaces específicas y cohesivas
5. **Dependency Inversion Principle (DIP)**: Dependencias de abstracciones, no de implementaciones concretas

## Patrones de Diseño Implementados

1. **Strategy Pattern**: Para propiedades extensibles
2. **Factory Method Pattern**: Para creación de diferentes modelos
3. **Builder Pattern**: Para construcción flexible de objetos
4. **Repository Pattern**: Para abstracción del acceso a datos

## Pruebas

La solución permite probar sin base de datos usando `MyVehiclesRepository`, que almacena los vehículos en memoria mediante el patrón Singleton `VehicleCollection`.

## Documentación Adicional

- `DOCUMENTO_TECNICO.md`: Análisis detallado de problemas y soluciones
- `DIAGRAMAS_UML.md`: Diagramas UML de los patrones implementados

