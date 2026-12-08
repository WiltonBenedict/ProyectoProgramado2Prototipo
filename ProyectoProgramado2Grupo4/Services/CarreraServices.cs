using System;
using System.Collections.Generic;
using System.Text;
using ProyectoProgramado2Grupo4.Class;
using ProyectoProgramado2Grupo4.Class.Carrera;

namespace ProyectoProgramado2Grupo4.Services
{
    public class CarreraServices
    {
        private List<CarreraListCLS> lista;

        public CarreraServices()
        {
            lista = new List<CarreraListCLS>
            {
                new CarreraListCLS { IdCarrera = 1, Codigo = "INFO", Nombre = "Ingenieria de Sistemas", DuracionSemestres = 8, Estado = true },
                new CarreraListCLS { IdCarrera = 2, Codigo = "IND", Nombre = "Ingenieria Industrial", DuracionSemestres = 10, Estado = true },
                new CarreraListCLS { IdCarrera = 3, Codigo = "CIV", Nombre = "Ingenieria Civil", DuracionSemestres = 10, Estado = false }
            };
        }  

        public async Task<List<CarreraListCLS>> listaCarreras()
        {
            return lista;
        }

        public Task Agregar(CarreraListCLS carrera)
        {
            carrera.IdCarrera = lista.Count + 1;
            lista.Add(carrera);
            return Task.CompletedTask;
        }

        public Task Borrar(CarreraListCLS carrera)
        {

            //lista.Remove(producto);
            var carreraActual = lista.FirstOrDefault(x => x.IdCarrera == carrera.IdCarrera);
            if (carreraActual != null)
            {
                carreraActual.Estado = false;
            }
            return Task.CompletedTask;
        }

        public Task Editar(CarreraListCLS carrera)
        {
            var carreraActual = lista.FirstOrDefault(x => x.IdCarrera == carrera.IdCarrera);
            if (carreraActual != null)
            {
                carreraActual.Codigo = carrera.Codigo;
                carreraActual.Nombre = carrera.Nombre;
                carreraActual.DuracionSemestres = carrera.DuracionSemestres;
                carreraActual.Estado = carrera.Estado;
            }
            return Task.CompletedTask;
        }
    }
}
