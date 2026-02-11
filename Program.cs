using System;
using System.Collections.Generic;

namespace SistemaAsistencia
{
  
    public class Persona
    {
        private string nombre;
        private string apellido;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }

        public Persona(string nombre, string apellido)
        {
            this.nombre = nombre;
            this.apellido = apellido;
        }

        public virtual string MostrarInformacion()
        {
            return "Nombre: " + nombre + " " + apellido;
        }
    }

   
    public class Estudiante : Persona
    {
        private string carnet;
        private string carrera;

        public string Carnet
        {
            get { return carnet; }
            set { carnet = value; }
        }

        public string Carrera
        {
            get { return carrera; }
            set { carrera = value; }
        }

        public Estudiante(string nombre, string apellido, string carnet, string carrera)
            : base(nombre, apellido)
        {
            this.carnet = carnet;
            this.carrera = carrera;
        }

        public override string MostrarInformacion()
        {
            return base.MostrarInformacion() +
                   " | Carnet: " + carnet +
                   " | Carrera: " + carrera;
        }
    }

 
    public class Asistencia
    {
        private Estudiante estudiante;
        private DateTime fecha;
        private bool presente;

        public Asistencia(Estudiante estudiante, DateTime fecha, bool presente)
        {
            this.estudiante = estudiante;
            this.fecha = fecha;
            this.presente = presente;
        }

        public string MostrarAsistencia()
        {
            string estado = presente ? "Presente" : "Ausente";
            return estudiante.Nombre + " " + estudiante.Apellido +
                   " - " + fecha.ToShortDateString() +
                   " - " + estado;
        }
    }

    class Program
    {
        static List<Estudiante> listaEstudiantes = new List<Estudiante>();
        static List<Asistencia> listaAsistencias = new List<Asistencia>();

        static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine(" SISTEMA DE ASISTENCIA");
                Console.WriteLine("1. Agregar Estudiante");
                Console.WriteLine("2. Listar Estudiantes");
                Console.WriteLine("3. Registrar Asistencia");
                Console.WriteLine("4. Listar Asistencias");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                int.TryParse(Console.ReadLine(), out opcion);

                switch (opcion)
                {
                    case 1:
                        AgregarEstudiante();
                        break;
                    case 2:
                        ListarEstudiantes();
                        break;
                    case 3:
                        RegistrarAsistencia();
                        break;
                    case 4:
                        ListarAsistencias();
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 5);
        }

        static void AgregarEstudiante()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Carnet: ");
            string carnet = Console.ReadLine();

            Console.Write("Carrera: ");
            string carrera = Console.ReadLine();

            listaEstudiantes.Add(new Estudiante(nombre, apellido, carnet, carrera));
            Console.WriteLine("Estudiante agregado correctamente.");
        }

        static void ListarEstudiantes()
        {
            if (listaEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            foreach (Estudiante est in listaEstudiantes)
            {
                Console.WriteLine(est.MostrarInformacion());
            }
        }

        static void RegistrarAsistencia()
        {
            Console.Write("Ingrese carnet del estudiante: ");
            string carnet = Console.ReadLine();

            Estudiante estudiante = listaEstudiantes.Find(e => e.Carnet == carnet);

            if (estudiante == null)
            {
                Console.WriteLine("Estudiante no encontrado.");
                return;
            }

            Console.Write("¿Está presente? (s/n): ");
            string respuesta = Console.ReadLine();
            bool presente = respuesta.ToLower() == "s";

            listaAsistencias.Add(new Asistencia(estudiante, DateTime.Now, presente));
            Console.WriteLine("Asistencia registrada correctamente.");
        }

        static void ListarAsistencias()
        {
            if (listaAsistencias.Count == 0)
            {
                Console.WriteLine("No hay asistencias registradas.");
                return;
            }

            foreach (Asistencia a in listaAsistencias)
            {
                Console.WriteLine(a.MostrarAsistencia());
            }
        }
    }
}
