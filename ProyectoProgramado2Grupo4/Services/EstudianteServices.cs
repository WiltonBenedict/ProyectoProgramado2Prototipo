using ProyectoProgramado2Grupo4.Class.CarreraCurso;
using ProyectoProgramado2Grupo4.Class.Estudiante;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoProgramado2Grupo4.Services
{
    public class EstudianteServices
    {
        private List<EstudianteListCLS> lista;

        public EstudianteServices()
        {
            lista = new List<EstudianteListCLS>
            {
                new EstudianteListCLS { IdEstudiante = 1,
                    IdCarrera = 1,
                    Nombre = "Walton",
                    Apellido1 = "Gonzales",
                    Apellido2 = "Herrera",
                    Correo = "walton.gonzales@example.com",
                    FechaNacimiento = new DateOnly(1995, 5, 15),
                    FechaIngreso = new DateOnly(2020, 8, 1),
                    Estado = 1
             },
                new EstudianteListCLS { IdEstudiante = 2,
                    IdCarrera = 2,
                    Nombre = "Maria",
                    Apellido1 = "Lopez",
                    Apellido2 = "Gomez",
                    Correo = "maria.lopez@example.com",
                    FechaNacimiento = new DateOnly(1998, 12, 10),
                    FechaIngreso = new DateOnly(2021, 8, 1),
                    Estado = 3
             },
                new EstudianteListCLS { IdEstudiante = 3,
                    IdCarrera = 1,
                    Nombre = "Juan",
                    Apellido1 = "Perez",
                    Apellido2 = "Ramirez",
                    Correo = "juan.perez@example.com",
                    FechaNacimiento = new DateOnly(1997, 3, 20),
                    FechaIngreso = new DateOnly(2020, 8, 1),
                    Estado = 2
             }
            };
        }

        public async Task<List<EstudianteListCLS>> listaEstudiantes()
        {
            return lista;
        }

        public Task Agregar(EstudianteListCLS estudiante)
        {
            estudiante.IdEstudiante = lista.Count + 1;
            lista.Add(estudiante);
            return Task.CompletedTask;
        }

        public Task Borrar(EstudianteListCLS estudiante)
        {

            //lista.Remove(producto);
            var estudianteActual = lista.FirstOrDefault(x => x.IdEstudiante == estudiante.IdEstudiante);
            if (estudianteActual != null)
            {
                estudianteActual.Estado = 2;
            }
            return Task.CompletedTask;
        }

        public Task Editar(EstudianteListCLS estudiante)
        {
            var estudianteActual = lista.FirstOrDefault(x => x.IdEstudiante == estudiante.IdEstudiante);
            if (estudianteActual != null)
            {
                estudianteActual.IdCarrera = estudiante.IdCarrera;
                estudianteActual.Nombre = estudiante.Nombre;
                estudianteActual.Apellido1 = estudiante.Apellido1;
                estudianteActual.Apellido2 = estudiante.Apellido2;
                estudianteActual.Correo = estudiante.Correo;
                estudianteActual.FechaNacimiento = estudiante.FechaNacimiento;
                estudianteActual.FechaIngreso = estudiante.FechaIngreso;
                estudianteActual.Estado = estudiante.Estado;
            }
            return Task.CompletedTask;
        }
    }
}
