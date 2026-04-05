using System;
using System.Collections.Generic;

namespace RegistroPacientes
{
    class Persona
    {
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public int Edad { get; set; }

        public Persona(string nombre, string cedula, int edad)
        {
            Nombre = nombre;
            Cedula = cedula;
            Edad = edad;
        }

        public string ObtenerInfo()
        {
            return $"Nombre: {Nombre} | Cédula: {Cedula} | Edad: {Edad}";
        }
    }

    class Paciente : Persona
    {
        public string TipoSangre { get; set; }
        public string Telefono { get; set; }

        public Paciente(string nombre, string cedula, int edad, string tipoSangre, string telefono)
            : base(nombre, cedula, edad)
        {
            TipoSangre = tipoSangre;
            Telefono = telefono;
        }

        public string ObtenerInfoCompleta()
        {
            return $"{ObtenerInfo()} | Sangre: {TipoSangre} | Tel: {Telefono}";
        }
    }

    class Registro
    {
        private List<Paciente> pacientes = new List<Paciente>();

        public void Agregar(Paciente p)
        {
            pacientes.Add(p);
            Console.WriteLine($"✔ Paciente '{p.Nombre}' registrado.");
        }

        public void MostrarTodos()
        {
            if (pacientes.Count == 0)
            {
                Console.WriteLine("No hay pacientes registrados.");
                return;
            }

            Console.WriteLine("\n--- Lista de Pacientes ---");
            foreach (Paciente p in pacientes)
            {
                Console.WriteLine(p.ObtenerInfoCompleta());
            }
        }

        public Paciente Buscar(string cedula)
        {
            foreach (Paciente p in pacientes)
            {
                if (p.Cedula == cedula)
                    return p;
            }
            return null;
        }

        public void Eliminar(string cedula)
        {
            Paciente p = Buscar(cedula);
            if (p != null)
            {
                pacientes.Remove(p);
                Console.WriteLine($"✔ Paciente '{p.Nombre}' eliminado.");
            }
            else
            {
                Console.WriteLine("Paciente no encontrado.");
            }
        }
    }

    class Menu
    {
        private Registro registro = new Registro();

        public void Ejecutar()
        {
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n=== REGISTRO DE PACIENTES ===");
                Console.WriteLine("1. Agregar paciente");
                Console.WriteLine("2. Ver todos");
                Console.WriteLine("3. Buscar por cédula");
                Console.WriteLine("4. Eliminar paciente");
                Console.WriteLine("5. Salir");
                Console.Write("Opción: ");

                string opcion = Console.ReadLine();

                if (opcion == "1")
                {
                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Cédula: ");
                    string cedula = Console.ReadLine();

                    Console.Write("Edad: ");
                    int edad = int.Parse(Console.ReadLine());

                    Console.Write("Tipo de sangre: ");
                    string sangre = Console.ReadLine();

                    Console.Write("Teléfono: ");
                    string tel = Console.ReadLine();

                    Paciente p = new Paciente(nombre, cedula, edad, sangre, tel);
                    registro.Agregar(p);
                }
                else if (opcion == "2")
                {
                    registro.MostrarTodos();
                }
                else if (opcion == "3")
                {
                    Console.Write("Cédula a buscar: ");
                    string cedula = Console.ReadLine();

                    Paciente p = registro.Buscar(cedula);
                    if (p != null)
                        Console.WriteLine(p.ObtenerInfoCompleta());
                    else
                        Console.WriteLine("Paciente no encontrado.");
                }
                else if (opcion == "4")
                {
                    Console.Write("Cédula a eliminar: ");
                    string cedula = Console.ReadLine();
                    registro.Eliminar(cedula);
                }
                else if (opcion == "5")
                {
                    salir = true;
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                }
            }
        }
    }

    class Program
    {
        Menu menu = new Menu();

        Program()
        {
            menu.Ejecutar();
        }

        static void Main(string[] args)
        {
            new Program();
        }
    }
}