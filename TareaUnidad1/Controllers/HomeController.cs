using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaUnidad1.Models.Entities;
using TareaUnidad1.Models.ViewModels;

namespace TareaUnidad1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            MitologiaMexicanaContext context = new();
            IndexViewModel index = new();
            var datos = context.Civilizaciones.Select(x=> new CivilizacionModel { Nombre=x.Nombre,Descripcion=x.Descripcion}).OrderBy(x =>EF.Functions.Random() ).Take(3);
            index.ListaCivilizaciones.AddRange(datos);

            return View(index);


           
        }

        public IActionResult Civilizaciones()
        {
            MitologiaMexicanaContext context = new();
            CivilizacionesViewModel vm = new();

            var datos = context.Civilizaciones.Select(x => new CivilizacionesModel
            {
                Nombre=x.Nombre,
                Descripcion=x.Descripcion,
                Lengua=x.Lengua,
                Capital=x.Capital,
                Region=x.Region,
                Periodo=$"{Math.Abs((double)x.PeriodoInicio)} {(x.PeriodoInicio<0 ? "a.C" : "d.C")} - {Math.Abs((double)x.PeriodoFin)} {(x.PeriodoFin<0 ? "a.C" : "d.C")}  "
            }

            );

            vm.ListaCompletaCivilizaciones.AddRange(datos);
            return View(vm);
        }

        public IActionResult Dioses(string? id)
        {
            MitologiaMexicanaContext context = new();
            DiosesViewModel vm = new();

            var nombreCivilizaciones = context.Civilizaciones.Select(x=> x.Nombre);

            
            vm.NombreCivilizaciones.AddRange(nombreCivilizaciones);

            if (id==null) 

            {
                vm.CivilizacionSeleccionada=nombreCivilizaciones.First();
                var dioses = context.CivilizacionDios.Include(x => x.IdCivilizacionNavigation).Include(s => s.IdDiosNavigation).Where(d => d.IdCivilizacionNavigation.Nombre==nombreCivilizaciones.First()).Select(c =>
                   new DiosesModel
                   {
                       Id=c.Id,
                       Civilizacion=c.IdCivilizacionNavigation.Nombre,
                       NombreGeneral=c.IdDiosNavigation.NombreGeneral,
                       NombreLocal=c.NombreLocal,
                       Descripcion=c.IdDiosNavigation.Descripcion,
                       Dominio=c.IdDiosNavigation.Dominio,
                       Genero=c.IdDiosNavigation.Genero

                   }
                   ).ToList();
                vm.ListaDioses.AddRange(dioses);
            }
            else
            {
                vm.CivilizacionSeleccionada=id;
                 var dioses = context.CivilizacionDios.Include(x => x.IdCivilizacionNavigation).Include(s => s.IdDiosNavigation).Where(d => d.IdCivilizacionNavigation.Nombre==id).Select(c =>
                    new DiosesModel
                    {
                        Id=c.Id,
                        Civilizacion=c.IdCivilizacionNavigation.Nombre,
                        NombreGeneral=c.IdDiosNavigation.NombreGeneral,
                        NombreLocal=c.NombreLocal,
                        Descripcion=c.IdDiosNavigation.Descripcion,
                        Dominio=c.IdDiosNavigation.Dominio,
                        Genero=c.IdDiosNavigation.Genero

                    }
                    ).ToList();
                vm.ListaDioses.AddRange(dioses);
            }

               

            
            return View(vm);
        }
    }
}
