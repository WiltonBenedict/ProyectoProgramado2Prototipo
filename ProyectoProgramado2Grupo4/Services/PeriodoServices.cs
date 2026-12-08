using ProyectoProgramado2Grupo4.Class.Matricula;
using ProyectoProgramado2Grupo4.Class.PeriodoAcademico;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoProgramado2Grupo4.Services
{
    public class PeriodoServices
    {
        private List<PeriodoAcademicoListCLS> lista;

        public PeriodoServices()
        {
            lista = new List<PeriodoAcademicoListCLS>
            {
                new PeriodoAcademicoListCLS { IdPeriodo = 1,
                    Nombre = "Periodo 1",
                    FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow),
                    FechaFin = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(3)),
                    Estado = true
             },
                new PeriodoAcademicoListCLS { IdPeriodo = 2,
                    Nombre = "Periodo 2",
                    FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(4)),
                    FechaFin = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(7)),
                    Estado = true
             },
                new PeriodoAcademicoListCLS { IdPeriodo = 3,
                    Nombre = "Periodo 3",
                    FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(8)),
                    FechaFin = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(11)),
                    Estado = true
             }
            };
        }

        public async Task<List<PeriodoAcademicoListCLS>> listaPeriodos()
        {
            return lista;
        }

        public Task Agregar(PeriodoAcademicoListCLS periodo)
        {
            periodo.IdPeriodo = lista.Count + 1;
            lista.Add(periodo);
            return Task.CompletedTask;
        }

        public Task Borrar(PeriodoAcademicoListCLS periodo)
        {

            //lista.Remove(producto);
            var periodoActual = lista.FirstOrDefault(x => x.IdPeriodo == periodo.IdPeriodo);
            if (periodoActual != null)
            {
                periodoActual.Estado = false;
            }
            return Task.CompletedTask;
        }

        public Task Actualizar(PeriodoAcademicoListCLS periodo)
        {
            var periodoActual = lista.FirstOrDefault(x => x.IdPeriodo == periodo.IdPeriodo);
            if (periodoActual != null)
            {
                periodoActual.Nombre = periodo.Nombre;
                periodoActual.FechaInicio = periodo.FechaInicio;
                periodoActual.FechaFin = periodo.FechaFin;
                periodoActual.Estado = periodo.Estado;
            }
            return Task.CompletedTask;
        }
    }
}
