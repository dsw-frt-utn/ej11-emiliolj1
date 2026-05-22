namespace Dsw2026Ej11.Domain;

public class Alumno
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public double Promedio { get; set; }

    public Alumno(int id, string nombre, double promedio)
    {
        Id = id;
        Nombre = nombre;
        Promedio = promedio;
    }

    public override string ToString()
    {
        return $"{Id} - {Nombre} - Promedio: {Promedio}";
    }
}
