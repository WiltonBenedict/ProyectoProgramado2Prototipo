using ProyectoProgramado2Grupo4.Class.Carrera;
using ProyectoProgramado2Grupo4.Class.Curso;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoProgramado2Grupo4.Services
{
    public class CursoServices
    {
        private List<CursoListCLS> lista;

        public CursoServices()
        {
            lista = new List<CursoListCLS>
            {
                new CursoListCLS { IdCurso = 1, Codigo = "INFO101", Nombre = "Programacion I", Creditos = 3, Estado = true },
                new CursoListCLS { IdCurso = 2, Codigo = "INFO102", Nombre = "Programacion II", Creditos = 3, Estado = true },
                new CursoListCLS { IdCurso = 3, Codigo = "INFO103", Nombre = "Estructuras de Datos", Creditos = 4, Estado = false }
            };
        }

        public async Task<List<CursoListCLS>> listaCursos()
        {
            return lista;
        }

        public Task Agregar(CursoListCLS curso)
        {
            curso.IdCurso = lista.Count + 1;
            lista.Add(curso);
            return Task.CompletedTask;
        }

        public Task Borrar(CursoListCLS curso)
        {
            var cursoActual = lista.FirstOrDefault(x => x.IdCurso == curso.IdCurso);
            if (cursoActual != null)
            {
                cursoActual.Estado = false;
            }
            return Task.CompletedTask;
        }

        public Task Editar(CursoListCLS curso)
        {
            var cursoActual = lista.FirstOrDefault(x => x.IdCurso == curso.IdCurso);
            if (cursoActual != null)
            {
                cursoActual.Codigo = curso.Codigo;
                cursoActual.Nombre = curso.Nombre;
                cursoActual.Creditos = curso.Creditos;
                cursoActual.Estado = curso.Estado;
            }
            return Task.CompletedTask;
        }
    }
}
