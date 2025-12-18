using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Infraestructure.Factories
{
    /// <summary>
    /// Clase abstracta base para el patrón Factory Method.
    /// Define el método abstracto Create() que debe ser implementado por las clases concretas.
    /// </summary>
    public abstract class Creator : IVehicleFactory
    {
       public abstract Vehicle Create();
    }
}
