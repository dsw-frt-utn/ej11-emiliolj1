using Dsw2026Ej11.Domain;
using System.Collections.Generic;
namespace Dsw2026Ej11.Collections;

//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    public readonly Dictionary<int, Alumno> alumnos = new();

    public void AddAlumno(Alumno alumno)
    {
        alumnos.Add(alumno.Id, alumno);
    }

    public Alumno? findAlumnoById(int id)
    {
        alumnos.TryGetValue(id, out var alumno);
        return alumno;
    }

    public Dictionary<int, Alumno> GetAlumnos()
    {
        return alumnos;
    }

    public void RemoveAlumnoById(int id)
    {
        alumnos.Remove(id);
    }
}