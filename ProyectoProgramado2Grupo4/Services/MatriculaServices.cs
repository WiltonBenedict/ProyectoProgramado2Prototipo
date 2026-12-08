using ProyectoProgramado2Grupo4.Class.Grupo;
using ProyectoProgramado2Grupo4.Class.Matricula;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoProgramado2Grupo4.Services
{
    public class MatriculaServices
    {
        private List<MatriculaListCLS> lista;

        public MatriculaServices()
        {
            lista = new List<MatriculaListCLS>
            {
                new MatriculaListCLS { IdMatricula = 1,
                    IdGrupo = 1,
                    IdEstudiante = 1,
                    FechaMatricula = DateTime.UtcNow,
                    Estado = 1,
                    Nota = null
             },
                new MatriculaListCLS { IdMatricula = 2,
                    IdGrupo = 2,
                    IdEstudiante = 2,
                    FechaMatricula = DateTime.UtcNow,
                    Estado = 1,
                    Nota = null
             },
                new MatriculaListCLS { IdMatricula = 3,
                    IdGrupo = 3,
                    IdEstudiante = 3,
                    FechaMatricula = DateTime.UtcNow,
                    Estado = 1,
                    Nota = null
             }
            };
        }

        public async Task<List<MatriculaListCLS>> listaMatriculas()
        {
            return lista;
        }

        public Task Agregar(MatriculaListCLS matricula)
        {
            matricula.IdMatricula = lista.Count + 1;
            lista.Add(matricula);
            return Task.CompletedTask;
        }

        public Task Borrar(MatriculaListCLS matricula)
        {

            //lista.Remove(producto);
            var matriculaActual = lista.FirstOrDefault(x => x.IdMatricula == matricula.IdMatricula);
            if (matriculaActual != null)
            {
                matriculaActual.Estado = 3;
            }
            return Task.CompletedTask;
        }

        public Task Editar(MatriculaListCLS matricula)
        {
            var matriculaActual = lista.FirstOrDefault(x => x.IdMatricula == matricula.IdMatricula);
            if (matriculaActual != null)
            {
                matriculaActual.IdGrupo = matricula.IdGrupo;
                matriculaActual.IdEstudiante = matricula.IdEstudiante;
                matriculaActual.FechaMatricula = matricula.FechaMatricula;
                matriculaActual.Estado = matricula.Estado;
                matriculaActual.Nota = matricula.Nota;
            }
            return Task.CompletedTask;
        }


    }
}
