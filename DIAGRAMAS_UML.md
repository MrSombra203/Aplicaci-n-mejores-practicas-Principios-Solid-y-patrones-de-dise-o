# Diagramas UML - Patrones de Diseño Implementados

## 1. Diagrama de Clases General

```mermaid
classDiagram
    class IVehicle {
        <<interface>>
        +StartEngine()
        +StopEngine()
        +AddGas()
        +NeedsGas() bool
        +IsEngineOn() bool
    }
    
    class Vehicle {
        -bool _isEngineOn
        +Guid ID
        +int Tires
        +string Color
        +string Brand
        +string Model
        +int Year
        +double Gas
        +double FuelLimit
        +Dictionary AdditionalProperties
        +AddGas()
        +StartEngine()
        +StopEngine()
        +NeedsGas() bool
        +IsEngineOn() bool
    }
    
    class Car {
        +int Tires
    }
    
    class IVehiclePropertyStrategy {
        <<interface>>
        +ApplyDefaultProperties(Vehicle)
    }
    
    class DefaultVehiclePropertyStrategy {
        +ApplyDefaultProperties(Vehicle)
    }
    
    class ExtendedVehiclePropertyStrategy {
        -IVehiclePropertyStrategy _baseStrategy
        +ApplyDefaultProperties(Vehicle)
    }
    
    class IVehicleFactory {
        <<interface>>
        +Create() Vehicle
    }
    
    class Creator {
        <<abstract>>
        +Create() Vehicle*
    }
    
    class FordMustangCreator {
        -IVehiclePropertyStrategy _propertyStrategy
        +Create() Vehicle
    }
    
    class FordExplorerCreator {
        -IVehiclePropertyStrategy _propertyStrategy
        +Create() Vehicle
    }
    
    class FordEscapeCreator {
        -IVehiclePropertyStrategy _propertyStrategy
        +Create() Vehicle
    }
    
    class CarBuilder {
        -string Brand
        -string Model
        -string Color
        -int Year
        +SetBrand(string) CarBuilder
        +SetModel(string) CarBuilder
        +SetColor(string) CarBuilder
        +SetYear(int) CarBuilder
        +Build() Car
    }
    
    class IVehicleRepository {
        <<interface>>
        +GetVehicles() ICollection~Vehicle~
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
    }
    
    class MyVehiclesRepository {
        -VehicleCollection _memoryCollection
        +GetVehicles() ICollection~Vehicle~
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
    }
    
    class DBVehicleRepository {
        +GetVehicles() ICollection~Vehicle~
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
    }
    
    class VehicleFactoryResolver {
        -Dictionary _factories
        -IVehiclePropertyStrategy _propertyStrategy
        +GetFactory(string) IVehicleFactory
    }
    
    class HomeController {
        -ILogger _logger
        -IVehicleRepository _vehicleRepository
        -VehicleFactoryResolver _factoryResolver
        +Index() IActionResult
        +AddMustang() IActionResult
        +AddExplorer() IActionResult
        +AddEscape() IActionResult
        +StartEngine(string) IActionResult
        +StopEngine(string) IActionResult
        +AddGas(string) IActionResult
    }
    
    IVehicle <|.. Vehicle : implements
    Vehicle <|-- Car : extends
    IVehiclePropertyStrategy <|.. DefaultVehiclePropertyStrategy : implements
    IVehiclePropertyStrategy <|.. ExtendedVehiclePropertyStrategy : implements
    IVehicleFactory <|.. Creator : implements
    Creator <|-- FordMustangCreator : extends
    Creator <|-- FordExplorerCreator : extends
    Creator <|-- FordEscapeCreator : extends
    IVehicleRepository <|.. MyVehiclesRepository : implements
    IVehicleRepository <|.. DBVehicleRepository : implements
    HomeController --> IVehicleRepository : uses
    HomeController --> VehicleFactoryResolver : uses
    VehicleFactoryResolver --> IVehicleFactory : creates
    FordMustangCreator --> IVehiclePropertyStrategy : uses
    FordExplorerCreator --> IVehiclePropertyStrategy : uses
    FordEscapeCreator --> IVehiclePropertyStrategy : uses
    FordMustangCreator --> CarBuilder : uses
    FordExplorerCreator --> CarBuilder : uses
    FordEscapeCreator --> CarBuilder : uses
    CarBuilder --> Car : creates
```

## 2. Diagrama de Secuencia - Crear Vehículo

```mermaid
sequenceDiagram
    participant User
    participant HomeController
    participant FactoryResolver
    participant FordMustangCreator
    participant CarBuilder
    participant Vehicle
    participant PropertyStrategy
    participant Repository
    
    User->>HomeController: Click "Add Mustang"
    HomeController->>FactoryResolver: GetFactory("Mustang")
    FactoryResolver->>FordMustangCreator: new FordMustangCreator(strategy)
    FactoryResolver-->>HomeController: Return factory
    HomeController->>FordMustangCreator: Create()
    FordMustangCreator->>CarBuilder: new CarBuilder()
    FordMustangCreator->>CarBuilder: Build()
    CarBuilder->>Vehicle: new Car(Color, Brand, Model, Year)
    CarBuilder-->>FordMustangCreator: Return vehicle
    FordMustangCreator->>PropertyStrategy: ApplyDefaultProperties(vehicle)
    PropertyStrategy->>Vehicle: Set Year = DateTime.Now.Year
    PropertyStrategy->>Vehicle: Add 20 default properties
    PropertyStrategy-->>FordMustangCreator: Properties applied
    FordMustangCreator-->>HomeController: Return vehicle
    HomeController->>Repository: AddVehicle(vehicle)
    Repository->>Repository: Store in memory collection
    Repository-->>HomeController: Vehicle added
    HomeController-->>User: Redirect to Index
```

## 3. Diagrama de Componentes

```mermaid
graph TB
    subgraph "Presentation Layer"
        HC[HomeController]
        V[Views]
    end
    
    subgraph "Business Layer"
        FR[VehicleFactoryResolver]
        FM[FordMustangCreator]
        FE[FordExplorerCreator]
        FESC[FordEscapeCreator]
        CB[CarBuilder]
        PS[IVehiclePropertyStrategy]
        DPS[DefaultVehiclePropertyStrategy]
        EPS[ExtendedVehiclePropertyStrategy]
    end
    
    subgraph "Data Access Layer"
        IVR[IVehicleRepository]
        MVR[MyVehiclesRepository]
        DVR[DBVehicleRepository]
    end
    
    subgraph "Domain Layer"
        IV[IVehicle]
        VH[Vehicle]
        C[Car]
    end
    
    HC --> IVR
    HC --> FR
    V --> HC
    FR --> FM
    FR --> FE
    FR --> FESC
    FM --> CB
    FE --> CB
    FESC --> CB
    FM --> PS
    FE --> PS
    FESC --> PS
    PS --> DPS
    PS --> EPS
    CB --> C
    C --> VH
    VH --> IV
    IVR --> MVR
    IVR --> DVR
    MVR --> VH
    DVR --> VH
```

## 4. Diagrama de Actividad - Flujo de Agregar Vehículo

```mermaid
flowchart TD
    Start([Usuario hace clic en botón]) --> GetFactory[HomeController obtiene Factory del Resolver]
    GetFactory --> FactoryExists{Factory existe?}
    FactoryExists -->|No| Error[Redirigir con error]
    FactoryExists -->|Sí| CreateVehicle[Factory crea vehículo]
    CreateVehicle --> BuildCar[CarBuilder construye Car]
    BuildCar --> ApplyProperties[Aplicar Strategy de propiedades]
    ApplyProperties --> SetYear{Year == 0?}
    SetYear -->|Sí| SetCurrentYear[Establecer Year = DateTime.Now.Year]
    SetYear -->|No| AddProperties[Agregar 20 propiedades por defecto]
    SetCurrentYear --> AddProperties
    AddProperties --> AddToRepository[Repository.AddVehicle]
    AddToRepository --> StoreMemory[Almacenar en memoria]
    StoreMemory --> Redirect[Redirigir a Index]
    Error --> End([Fin])
    Redirect --> End
```

## 5. Diagrama de Estados - Vehículo

```mermaid
stateDiagram-v2
    [*] --> Created: new Vehicle()
    Created --> EngineOff: Initial state
    EngineOff --> EngineOn: StartEngine()\n(if Gas > 0)
    EngineOn --> EngineOff: StopEngine()
    EngineOff --> AddingGas: AddGas()
    AddingGas --> EngineOff: Gas added\n(if Gas <= FuelLimit)
    EngineOff --> Error: StartEngine()\n(if Gas == 0)
    EngineOn --> Error: StartEngine()\n(if already on)
    AddingGas --> Error: AddGas()\n(if Gas > FuelLimit)
    Error --> [*]: Exception thrown
```

## 6. Diagrama de Patrón Strategy Detallado

```mermaid
classDiagram
    class IVehiclePropertyStrategy {
        <<interface>>
        +ApplyDefaultProperties(Vehicle vehicle)
    }
    
    class DefaultVehiclePropertyStrategy {
        +ApplyDefaultProperties(Vehicle vehicle)
        -SetCurrentYear()
        -AddDefaultProperties()
    }
    
    class ExtendedVehiclePropertyStrategy {
        -IVehiclePropertyStrategy _baseStrategy
        +ApplyDefaultProperties(Vehicle vehicle)
        -AddExtendedProperties()
    }
    
    class Vehicle {
        +int Year
        +Dictionary AdditionalProperties
    }
    
    IVehiclePropertyStrategy <|.. DefaultVehiclePropertyStrategy
    IVehiclePropertyStrategy <|.. ExtendedVehiclePropertyStrategy
    DefaultVehiclePropertyStrategy <|-- ExtendedVehiclePropertyStrategy : wraps
    DefaultVehiclePropertyStrategy ..> Vehicle : applies properties
    ExtendedVehiclePropertyStrategy ..> Vehicle : applies properties
```

## 7. Diagrama de Patrón Factory Method Detallado

```mermaid
classDiagram
    class IVehicleFactory {
        <<interface>>
        +Create() Vehicle
    }
    
    class Creator {
        <<abstract>>
        +Create() Vehicle*
    }
    
    class FordMustangCreator {
        -IVehiclePropertyStrategy _propertyStrategy
        +Create() Vehicle
    }
    
    class FordExplorerCreator {
        -IVehiclePropertyStrategy _propertyStrategy
        +Create() Vehicle
    }
    
    class FordEscapeCreator {
        -IVehiclePropertyStrategy _propertyStrategy
        +Create() Vehicle
    }
    
    class VehicleFactoryResolver {
        -Dictionary~string, Func~IVehicleFactory~~ _factories
        +GetFactory(string model) IVehicleFactory
    }
    
    IVehicleFactory <|.. Creator
    Creator <|-- FordMustangCreator
    Creator <|-- FordExplorerCreator
    Creator <|-- FordEscapeCreator
    VehicleFactoryResolver --> IVehicleFactory : creates
```

## Notas sobre los Diagramas

1. **Diagrama de Clases General**: Muestra todas las clases y sus relaciones en el sistema
2. **Diagrama de Secuencia**: Ilustra el flujo de creación de un vehículo paso a paso
3. **Diagrama de Componentes**: Muestra la arquitectura en capas del sistema
4. **Diagrama de Actividad**: Describe el flujo de control para agregar un vehículo
5. **Diagrama de Estados**: Muestra los estados posibles de un vehículo
6. **Diagrama Strategy Detallado**: Enfocado en el patrón Strategy implementado
7. **Diagrama Factory Method Detallado**: Enfocado en el patrón Factory Method implementado

Estos diagramas ayudan a visualizar la arquitectura y los patrones implementados en la solución.

