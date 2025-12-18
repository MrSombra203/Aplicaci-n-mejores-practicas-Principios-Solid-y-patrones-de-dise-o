using Best_Practices.Factories;
using Best_Practices.Infraestructure.Factories;
using Best_Practices.Infraestructure.Singletons;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Best_Practices.Strategies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly VehicleFactoryResolver _factoryResolver;

        public HomeController(
            IVehicleRepository vehicleRepository, 
            ILogger<HomeController> logger,
            VehicleFactoryResolver factoryResolver)
        {
            _vehicleRepository = vehicleRepository;
            _logger = logger;
            _factoryResolver = factoryResolver;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel();
            model.Vehicles = VehicleCollection.Instance.Vehicles;
            string error = Request.Query.ContainsKey("error") ? Request.Query["error"].ToString() : null;
            ViewBag.ErrorMessage = error;

            return View(model);
        }

        [HttpGet]
        public IActionResult AddMustang()
        {
            try
            {
                var factory = _factoryResolver.GetFactory("Mustang");
                if (factory == null)
                {
                    return Redirect($"/?error=Factory not found for Mustang");
                }
                var vehicle = factory.Create();
                _vehicleRepository.AddVehicle(vehicle);
                return Redirect("/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding Mustang");
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddExplorer()
        {
            try
            {
                var factory = _factoryResolver.GetFactory("Explorer");
                if (factory == null)
                {
                    return Redirect($"/?error=Factory not found for Explorer");
                }
                var vehicle = factory.Create();
                _vehicleRepository.AddVehicle(vehicle);
                return Redirect("/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding Explorer");
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult AddEscape()
        {
            try
            {
                var factory = _factoryResolver.GetFactory("Escape");
                if (factory == null)
                {
                    return Redirect($"/?error=Factory not found for Escape");
                }
                var vehicle = factory.Create();
                _vehicleRepository.AddVehicle(vehicle);
                return Redirect("/");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding Escape");
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StartEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StartEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
          
        }

        [HttpGet]
        public IActionResult AddGas(string id)
        {

            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.AddGas();
                return Redirect("/");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult StopEngine(string id)
        {
            try
            {
                var vehicle = _vehicleRepository.Find(id);
                vehicle.StopEngine();
                return Redirect("/");
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return Redirect($"/?error={ex.Message}");
            }
           
           
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
