using System;
using MapaDeClasesComunidad.Clases;

class Program
{
    static void Main()
    {
        Maestro maestro = new Maestro();
        maestro.Nombre = "Carlos";
        maestro.MostrarRol();
        maestro.Trabajar();
        maestro.Enseñar();
        maestro.DarClase();

        Console.WriteLine();

        Administrador administrador = new Administrador();
        administrador.Nombre = "Laura";
        administrador.MostrarRol();
        administrador.Trabajar();
        administrador.Enseñar();
        administrador.Administrar();

        Console.WriteLine();

        Estudiante estudiante = new Estudiante();
        estudiante.Nombre = "Ana";
        estudiante.MostrarRol();
        estudiante.Estudiar();
    }
}
