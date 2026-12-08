using ProyectoProgramado2Grupo4.Class.Carrera;
using ProyectoProgramado2Grupo4.Class.CarreraCurso;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoProgramado2Grupo4.Services
{
    public class CarreraCursoServices
    {
        private List<CarreraCursoListCLS> lista;

        public CarreraCursoServices()
        {
            lista = new List<CarreraCursoListCLS>
            {
                new CarreraCursoListCLS { IdCarreraCurso = 1, IdCarrera = 1, IdCurso = 1, Cuatrimestre = 1, Estado = true },
                new CarreraCursoListCLS { IdCarreraCurso = 2, IdCarrera = 1, IdCurso = 2, Cuatrimestre = 2, Estado = true },
                new CarreraCursoListCLS { IdCarreraCurso = 3, IdCarrera = 2, IdCurso = 3, Cuatrimestre = 3, Estado = true }
            };
        }

        public async Task<List<CarreraCursoListCLS>> listaCarreraCurso()
        {
            return lista;
        }

        public Task Agregar(CarreraCursoListCLS carreraCurso)
        {
            carreraCurso.IdCarreraCurso = lista.Count + 1;
            lista.Add(carreraCurso);
            return Task.CompletedTask;
        }

        public Task Borrar(CarreraCursoListCLS carreraCurso)
        {

            //lista.Remove(producto);
            var carreraCursoActual = lista.FirstOrDefault(x => x.IdCarreraCurso == carreraCurso.IdCarreraCurso);
            if (carreraCursoActual != null)
            {
                carreraCursoActual.Estado = false;
            }
            return Task.CompletedTask;
        }

        public Task Editar(CarreraCursoListCLS carreraCurso)
        {
            var carreraCursoActual = lista.FirstOrDefault(x => x.IdCarreraCurso == carreraCurso.IdCarreraCurso);
            if (carreraCursoActual != null)
            {
                carreraCursoActual.IdCarrera = carreraCurso.IdCarrera;
                carreraCursoActual.IdCurso = carreraCurso.IdCurso;
                carreraCursoActual.Cuatrimestre = carreraCurso.Cuatrimestre;
                carreraCursoActual.Estado = carreraCurso.Estado;
            }
            return Task.CompletedTask;
        }
    }
}
