using ProyectoProgramado2Grupo4.Class.Estudiante;
using ProyectoProgramado2Grupo4.Class.Grupo;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoProgramado2Grupo4.Services
{
    public class GrupoServices
    {
        private List<GrupoListCLS> lista;

        public GrupoServices()
        {
            lista = new List<GrupoListCLS>
            {
                new GrupoListCLS { IdGrupo = 1,
                    IdCurso = 1,
                    IdPeriodo = 1,
                    Dia = 1,
                    HoraInicio = new TimeOnly(8, 0),
                    HoraFin = new TimeOnly(10, 0),
                    Capacidad = 30,
                    Estado = true
             },
                new GrupoListCLS { IdGrupo = 2,
                    IdCurso = 2,
                    IdPeriodo = 1,
                    Dia = 3,
                    HoraInicio = new TimeOnly(14, 0),
                    HoraFin = new TimeOnly(16, 0),
                    Capacidad = 25,
                    Estado = true
             },
                new GrupoListCLS { IdGrupo = 3,
                    IdCurso = 3,
                    IdPeriodo = 2,
                    Dia = 5,
                    HoraInicio = new TimeOnly(10, 0),
                    HoraFin = new TimeOnly(12, 0),
                    Capacidad = 20,
                    Estado = false
             }
            };
        }

        public async Task<List<GrupoListCLS>> listaGrupos()
        {
            return lista;
        }

        public Task Agregar(GrupoListCLS grupo)
        {
            grupo.IdGrupo = lista.Count + 1;
            lista.Add(grupo);
            return Task.CompletedTask;
        }

        public Task Borrar(GrupoListCLS grupo)
        {

            //lista.Remove(producto);
            var grupoActual = lista.FirstOrDefault(x => x.IdGrupo == grupo.IdGrupo);
            if (grupoActual != null)
            {
                grupoActual.Estado = false;
            }
            return Task.CompletedTask;
        }

        public Task Editar(GrupoListCLS grupo)
        {
            var grupoActual = lista.FirstOrDefault(x => x.IdGrupo == grupo.IdGrupo);
            if (grupoActual != null)
            {
                grupoActual.IdCurso = grupo.IdCurso;
                grupoActual.IdPeriodo = grupo.IdPeriodo;
                grupoActual.Dia = grupo.Dia;
                grupoActual.HoraInicio = grupo.HoraInicio;
                grupoActual.HoraFin = grupo.HoraFin;
                grupoActual.Capacidad = grupo.Capacidad;
                grupoActual.Estado = grupo.Estado;
            }
            return Task.CompletedTask;
        }
    }
}
