using Dsw2026Ej11.Domain;
using System.Collections.Generic;
namespace Dsw2026Ej11.Collections;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    private readonly List<Alumno> alumnos = new();

    public void AddAlumno(Alumno alumno)
    {
        alumnos.Add(alumno);
    }

    public List<Alumno> GetAlumnos()
    {
        return alumnos;
    }

    public Alumno? FindAlumnoByName(string name)
    {
        return alumnos.Find(a => a.Nombre == name);
    }

    public void RemoveAlumno(Alumno alumno)
    {
        alumnos.Remove(alumno);
    }

    public void RemoveAlumnoID(int index)
    {
        if (index >= 0 && index < alumnos.Count)
        {
            alumnos.RemoveAt(index);
        }
    }
}
