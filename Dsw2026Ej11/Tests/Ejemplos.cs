using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    public static void EjemploList()
    {
        CasoList casoList = new();

        Alumno alumno1 = new Alumno(1, "Juan", 8.5);
        Alumno alumno2 = new Alumno(2, "Ana", 9.0);
        Alumno alumno3 = new Alumno(3, "Carlos", 7.5);

        casoList.AddAlumno(alumno1);
        casoList.AddAlumno(alumno2);
        casoList.AddAlumno(alumno3);

        Console.WriteLine("Lista de alumnos:");
        foreach (Alumno alumno in casoList.GetAlumnos())
        {
            Console.WriteLine($"{alumno.Id} - {alumno.Nombre}");
        }

        Console.WriteLine();

        Alumno? alumnoEncontrado = casoList.FindAlumnoByName("Ana");

        if (alumnoEncontrado != null)
        {
            Console.WriteLine($"Alumno encontrado: {alumnoEncontrado.Id} - {alumnoEncontrado.Nombre}");
        }

        Alumno? alumnoNoEncontrado = casoList.FindAlumnoByName("Pedro");

        if (alumnoNoEncontrado == null)
        {
            Console.WriteLine("No existe");
        }

        casoList.RemoveAlumno(alumno2);

        Console.WriteLine();
        Console.WriteLine("Lista después de eliminar un alumno:");
        foreach (Alumno alumno in casoList.GetAlumnos())
        {
            Console.WriteLine($"{alumno.Id} - {alumno.Nombre}");
        }

        casoList.RemoveAlumnoID(0);

        Console.WriteLine();
        Console.WriteLine("Lista después de eliminar el primer elemento:");
        foreach (Alumno alumno in casoList.GetAlumnos())
        {
            Console.WriteLine($"{alumno.Id} - {alumno.Nombre}");
        }
    }

    public static void EjemploDictionary()
    {
        CasoDictionary casoDictionary = new ();

        Alumno alumno1 = new Alumno(10, "María", 8.5);
        Alumno alumno2 = new Alumno(20, "Lucas", 9.0);
        Alumno alumno3 = new Alumno(30, "Sofía", 7.5);

        casoDictionary.AddAlumno(alumno1);
        casoDictionary.AddAlumno(alumno2);
        casoDictionary.AddAlumno(alumno3);

        Console.WriteLine("Diccionario de alumnos:");
        foreach (var item in casoDictionary.GetAlumnos())
        {
            Console.WriteLine($"{item.Key} - {item.Value.Nombre}");
        }

        Console.WriteLine();

        Alumno? alumnoEncontrado = casoDictionary.findAlumnoById(20);

        if (alumnoEncontrado != null)
        {
            Console.WriteLine($"Alumno encontrado: {alumnoEncontrado.Id} - {alumnoEncontrado.Nombre}");
        }

        Alumno? alumnoNoEncontrado = casoDictionary.findAlumnoById(99);

        if (alumnoNoEncontrado == null)
        {
            Console.WriteLine("No existe");
        }

        casoDictionary.RemoveAlumnoById(20);

        Console.WriteLine();
        Console.WriteLine("Diccionario después de eliminar un alumno:");
        foreach (var item in casoDictionary.GetAlumnos())
        {
            Console.WriteLine($"{item.Key} - {item.Value.Nombre}");
        }
    }

    public static void EjemploLinq()
    {
        CasoLinq casoLinq = new CasoLinq();

        casoLinq.AddLibro(new Libro (10, "C# Básico", 12000m));
        casoLinq.AddLibro(new Libro (20, "LINQ Profesional", 18000m));
        casoLinq.AddLibro(new Libro (30, "Base de Datos", 15000m));
        casoLinq.AddLibro(new Libro (40, "Arquitectura de Software", 25000m));

        Libro? primero = casoLinq.GetPrimero();
        Console.WriteLine($"Primer libro: {primero?.Titulo}");

        Libro? ultimo = casoLinq.GetUltimo();
        Console.WriteLine($"Último libro: {ultimo?.Titulo}");

        Console.WriteLine($"Total de precios: {casoLinq.GetTotalPrecios():C}");
        Console.WriteLine($"Promedio de precios: {casoLinq.GetPromedioPrecios():C}");

        Console.WriteLine();
        Console.WriteLine("Libros con Id mayor a 15:");
        foreach (Libro libro in casoLinq.GetListById())
        {
            Console.WriteLine($"{libro.Id} - {libro.Titulo} - {libro.Precio:C}");
        }

        Console.WriteLine();
        Console.WriteLine("Lista de libros con título y precio:");
        foreach (string libro in casoLinq.GetLibros())
        {
            Console.WriteLine(libro);
        }

        Libro? mayorPrecio = casoLinq.GetMayorPrecio();
        Console.WriteLine();
        Console.WriteLine($"Libro con mayor precio: {mayorPrecio?.Titulo} - {mayorPrecio?.Precio:C}");

        Libro? menorPrecio = casoLinq.GetMenorPrecio();
        Console.WriteLine($"Libro con menor precio: {menorPrecio?.Titulo} - {menorPrecio?.Precio:C}");

        Console.WriteLine();
        Console.WriteLine("Libros con precio mayor al promedio:");
        foreach (Libro libro in casoLinq.GetMayorPromedio())
        {
            Console.WriteLine($"{libro.Titulo} - {libro.Precio:C}");
        }

        Console.WriteLine();
        Console.WriteLine("Libros ordenados por título descendente:");
        foreach (Libro libro in casoLinq.GetLibrosOrdenados())
        {
            Console.WriteLine($"{libro.Titulo} - {libro.Precio:C}");
        }
    }
}
}
