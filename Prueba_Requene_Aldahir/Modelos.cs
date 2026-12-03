using SQLite;

namespace Prueba_Requene_Aldahir;

public class Autor
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    [Ignore]
    public int TotalLibros { get; set; }
}

public class Libro
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int AutorId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int Anio { get; set; }

    public string Genero { get; set; } = string.Empty;
}
