# Documento Técnico: Aplicación de Principios SOLID y Patrones de Diseño

## 1. Identificación del Problema dentro de las Restricciones del Proyecto

### 1.1 Problemas Identificados

#### Problema 1: Violación del Principio de Inversión de Dependencias (DIP)
**Descripción**: El `HomeController` estaba creando directamente instancias de `FordMustangCreator` y `FordExplorerCreator`, lo que viola el principio de inversión de dependencias. Esto hace que el código sea difícil de probar y mantener.

**Limitaciones**:
- Acoplamiento fuerte entre el controlador y las clases concretas de factories
- Imposibilidad de realizar pruebas unitarias efectivas
- Dificultad para extender el sistema con nuevos modelos

#### Problema 2: Falta de Implementación del Repositorio de Base de Datos
**Descripción**: El `DBVehicleRepository` no está implementado (solo contiene `NotImplementedException`), pero el equipo necesita probar la funcionalidad sin acceso a la base de datos.

**Limitaciones**:
- No se puede probar la funcionalidad mientras la BD no esté lista
- No hay separación clara entre la lógica de negocio y el acceso a datos
- Violación del principio de responsabilidad única

#### Problema 3: Falta de Propiedad Year y Propiedades Extensibles
**Descripción**: El modelo `Vehicle` no tiene la propiedad `Year` solicitada por el equipo de negocio, y no existe un mecanismo para agregar las 20 propiedades adicionales que se solicitarán en el siguiente sprint.

**Limitaciones**:
- No se puede agregar el año actual automáticamente
- No hay forma extensible de agregar propiedades sin modificar la clase base
- Violación del principio abierto/cerrado (OCP)

#### Problema 4: Factory Method Incompleto
**Descripción**: Aunque existe un patrón Factory Method, falta la implementación para el nuevo modelo `Escape` (Color: Red, Marca: Ford, Modelo: Escape).

**Limitaciones**:
- No se puede crear el nuevo modelo solicitado
- El Factory Method no está completamente implementado según los requerimientos

#### Problema 5: Builder Pattern Incompleto
**Descripción**: El `CarBuilder` no tiene un método para establecer el año del vehículo.

**Limitaciones**:
- No se puede construir vehículos con año específico
- El Builder no está completo según los requerimientos

### 1.2 Restricciones del Proyecto

1. **Base de datos no disponible**: El esquema de BD no está listo, por lo que se necesita una solución temporal para pruebas
2. **Extensibilidad futura**: Se requiere un diseño que permita agregar propiedades sin modificar código existente
3. **Múltiples modelos**: Se prevé la introducción de más modelos en el futuro
4. **Compatibilidad**: La solución debe mantener compatibilidad con el código existente

## 2. Selección de Metodologías Integrales para Solucionar el Problema

### 2.1 Patrones de Diseño Seleccionados

#### 2.1.1 Patrón Strategy (Estrategia)
**Justificación Técnica**:
- **Problema resuelto**: Permite agregar propiedades por defecto de manera extensible sin modificar la clase `Vehicle`
- **Principio SOLID aplicado**: Principio Abierto/Cerrado (OCP) - Abierto para extensión, cerrado para modificación
- **Ventajas**:
  - Permite agregar nuevas estrategias sin modificar código existente
  - Facilita las pruebas unitarias mediante mock de estrategias
  - Separa la lógica de aplicación de propiedades de la clase Vehicle

**Diagrama UML - Patrón Strategy**:
```
┌─────────────────────────┐
│ IVehiclePropertyStrategy│
├─────────────────────────┤
│ +ApplyDefaultProperties()│
└───────────┬─────────────┘
            │
            │ implements
            │
    ┌───────┴────────┐
    │                │
┌───▼──────────┐  ┌──▼────────────────────┐
│DefaultVehicle│  │ExtendedVehicleProperty│
│PropertyStrategy│ │Strategy              │
├───────────────┤ ├──────────────────────┤
│+ApplyDefault  │ │+ApplyDefault         │
│ Properties()  │ │ Properties()         │
└───────────────┘ └──────────────────────┘
```

#### 2.1.2 Patrón Factory Method
**Justificación Técnica**:
- **Problema resuelto**: Permite crear diferentes modelos de vehículos de manera uniforme y extensible
- **Principio SOLID aplicado**: Principio de Responsabilidad Única (SRP) - Cada factory es responsable de crear un tipo específico
- **Ventajas**:
  - Facilita la adición de nuevos modelos sin modificar código existente
  - Encapsula la lógica de creación de objetos
  - Permite usar inyección de dependencias

**Diagrama UML - Patrón Factory Method**:
```
┌──────────────────┐
│ IVehicleFactory  │
├──────────────────┤
│ +Create():Vehicle│
└────────┬─────────┘
         │
         │ implements
         │
┌────────▼─────────┐
│    Creator       │
├──────────────────┤
│ +Create():Vehicle│
└────────┬─────────┘
         │
         │ extends
         │
    ┌────┴────┬──────────────┬──────────────┐
    │         │              │              │
┌───▼────┐ ┌──▼──────┐  ┌───▼──────┐  ┌───▼──────┐
│Ford    │ │Ford     │  │Ford      │  │...       │
│Mustang │ │Explorer │  │Escape    │  │          │
│Creator │ │Creator  │  │Creator   │  │          │
├────────┤ ├─────────┤  ├──────────┤  ├──────────┤
│+Create │ │+Create()│  │+Create() │  │+Create() │
│():Vehicle││:Vehicle│  │:Vehicle  │  │:Vehicle  │
└────────┘ └─────────┘  └──────────┘  └──────────┘
```

#### 2.1.3 Patrón Builder
**Justificación Técnica**:
- **Problema resuelto**: Permite construir objetos complejos paso a paso con diferentes configuraciones
- **Principio SOLID aplicado**: Principio de Responsabilidad Única (SRP) - Separación de construcción de representación
- **Ventajas**:
  - Permite construir objetos con diferentes configuraciones
  - Código más legible y mantenible
  - Facilita la construcción de objetos con muchos parámetros opcionales

**Diagrama UML - Patrón Builder**:
```
┌──────────────┐
│  CarBuilder  │
├──────────────┤
│ -Brand       │
│ -Model       │
│ -Color       │
│ -Year        │
├──────────────┤
│ +SetBrand()  │
│ +SetModel()  │
│ +SetColor()  │
│ +SetYear()   │
│ +Build():Car │
└──────────────┘
```

#### 2.1.4 Patrón Repository
**Justificación Técnica**:
- **Problema resuelto**: Abstrae el acceso a datos, permitiendo cambiar entre almacenamiento en memoria y base de datos sin modificar la lógica de negocio
- **Principio SOLID aplicado**: Principio de Inversión de Dependencias (DIP) - Depende de abstracciones, no de implementaciones concretas
- **Ventajas**:
  - Permite probar sin base de datos usando `MyVehiclesRepository`
  - Facilita el cambio a `DBVehicleRepository` cuando la BD esté lista
  - Separa la lógica de negocio del acceso a datos

**Diagrama UML - Patrón Repository**:
```
┌─────────────────────┐
│ IVehicleRepository  │
├─────────────────────┤
│ +GetVehicles()      │
│ +AddVehicle()       │
│ +Find()             │
└──────────┬──────────┘
           │
           │ implements
           │
    ┌──────┴──────┬──────────────────┐
    │             │                  │
┌───▼─────────┐ ┌─▼──────────────┐  │
│MyVehicles   │ │DBVehicle       │  │
│Repository   │ │Repository      │  │
├─────────────┤ ├────────────────┤  │
│+GetVehicles │ │+GetVehicles()  │  │
│+AddVehicle()│ │+AddVehicle()   │  │
│+Find()      │ │+Find()         │  │
└─────────────┘ └────────────────┘  │
```

### 2.2 Principios SOLID Aplicados

#### Single Responsibility Principle (SRP)
- Cada clase tiene una única responsabilidad:
  - `Vehicle`: Representa un vehículo
  - `CarBuilder`: Construye vehículos
  - `IVehiclePropertyStrategy`: Aplica propiedades por defecto
  - `IVehicleRepository`: Gestiona el acceso a datos

#### Open/Closed Principle (OCP)
- El sistema está abierto para extensión pero cerrado para modificación:
  - Nuevos modelos se agregan creando nuevas factories sin modificar código existente
  - Nuevas propiedades se agregan mediante nuevas estrategias sin modificar `Vehicle`

#### Liskov Substitution Principle (LSP)
- Las implementaciones concretas pueden sustituirse por sus interfaces:
  - Cualquier implementación de `IVehicleRepository` puede usarse sin afectar el código cliente
  - Cualquier implementación de `IVehiclePropertyStrategy` puede aplicarse a cualquier vehículo

#### Interface Segregation Principle (ISP)
- Las interfaces son específicas y cohesivas:
  - `IVehiclePropertyStrategy` tiene un único método bien definido
  - `IVehicleRepository` contiene solo métodos relacionados con el repositorio

#### Dependency Inversion Principle (DIP)
- Las clases de alto nivel no dependen de clases de bajo nivel:
  - `HomeController` depende de `IVehicleRepository` e interfaces, no de implementaciones concretas
  - Las factories dependen de `IVehiclePropertyStrategy`, no de implementaciones concretas

## 3. Diseño de la Propuesta Técnica

### 3.1 Arquitectura de la Solución

```
┌─────────────────────────────────────────────────────────────┐
│                      Presentation Layer                      │
│  ┌────────────────────────────────────────────────────────┐  │
│  │              HomeController                            │  │
│  │  - IVehicleRepository                                 │  │
│  │  - VehicleFactoryResolver                             │  │
│  └────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                      Business Layer                         │
│  ┌──────────────────┐  ┌──────────────────────────────┐  │
│  │ VehicleFactory   │  │ IVehiclePropertyStrategy      │  │
│  │ Resolver         │  │ - DefaultVehicleProperty      │  │
│  └──────────────────┘  │ - ExtendedVehicleProperty     │  │
│                        └──────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────┐  │
│  │              Factory Methods                         │  │
│  │  - FordMustangCreator                                │  │
│  │  - FordExplorerCreator                               │  │
│  │  - FordEscapeCreator                                 │  │
│  └──────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────┐  │
│  │              Builder Pattern                          │  │
│  │  - CarBuilder                                        │  │
│  └──────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                      Data Access Layer                      │
│  ┌──────────────────┐  ┌──────────────────────────────┐  │
│  │ IVehicleRepository│ │ MyVehiclesRepository        │  │
│  │                  │  │ (In-Memory)                 │  │
│  └──────────────────┘  └──────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────┐  │
│  │              DBVehicleRepository                     │  │
│  │              (Para implementar cuando BD esté lista)│  │
│  └──────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

### 3.2 Flujo de Creación de un Vehículo

```
1. Usuario hace clic en "Add Mustang"
   │
   ▼
2. HomeController.AddMustang()
   │
   ▼
3. VehicleFactoryResolver.GetFactory("Mustang")
   │
   ▼
4. FordMustangCreator.Create()
   │
   ▼
5. CarBuilder.Build()
   │
   ▼
6. new Car(...)
   │
   ▼
7. DefaultVehiclePropertyStrategy.ApplyDefaultProperties()
   │
   ▼
8. IVehicleRepository.AddVehicle()
   │
   ▼
9. MyVehiclesRepository.AddVehicle() (almacena en memoria)
```

### 3.3 Implementación de Propiedades por Defecto

La estrategia `DefaultVehiclePropertyStrategy` aplica:
- **Año actual**: Se establece automáticamente si no está definido
- **20 propiedades adicionales**: Se almacenan en `AdditionalProperties` como diccionario
- **Extensibilidad**: En el siguiente sprint, se puede crear `ExtendedVehiclePropertyStrategy` que envuelva la estrategia base y agregue más propiedades

### 3.4 Ventajas de la Solución

1. **Testabilidad**: Se puede probar sin base de datos usando `MyVehiclesRepository`
2. **Extensibilidad**: Fácil agregar nuevos modelos y propiedades sin modificar código existente
3. **Mantenibilidad**: Código organizado y separación clara de responsabilidades
4. **Flexibilidad**: Fácil cambiar entre almacenamiento en memoria y base de datos
5. **Cumplimiento SOLID**: Todos los principios SOLID están aplicados correctamente

## 4. Conclusiones

La solución implementada utiliza múltiples patrones de diseño trabajando en conjunto para resolver los problemas identificados:

- **Strategy Pattern**: Para propiedades extensibles
- **Factory Method**: Para creación de diferentes modelos
- **Builder Pattern**: Para construcción flexible de objetos
- **Repository Pattern**: Para abstracción del acceso a datos

Todos estos patrones están diseñados siguiendo los principios SOLID, lo que garantiza un código mantenible, extensible y testeable.

## 5. Referencias

- Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1994). *Design Patterns: Elements of Reusable Object-Oriented Software*
- Martin, R. C. (2000). *Design Principles and Design Patterns*
- Freeman, E., & Robson, E. (2004). *Head First Design Patterns*

