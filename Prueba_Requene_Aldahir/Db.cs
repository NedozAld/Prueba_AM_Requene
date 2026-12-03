using SQLite;

namespace Prueba_Requene_Aldahir;

public static class Db
{
    public static readonly SQLiteConnection Conexion;

    static Db()
    {
        SQLitePCL.Batteries_V2.Init();
        var ruta = Path.Combine(FileSystem.AppDataDirectory, "libreria.db3");
        Conexion = new SQLiteConnection(ruta);
        Conexion.CreateTable<Autor>();
        Conexion.CreateTable<Libro>();

        var columnasLibro = Conexion.GetTableInfo("Libro");
        if (!columnasLibro.Any(columna => columna.Name == nameof(Libro.Anio)))
            Conexion.Execute("ALTER TABLE Libro ADD COLUMN Anio INTEGER NOT NULL DEFAULT 0");
        if (!columnasLibro.Any(columna => columna.Name == nameof(Libro.Genero)))
            Conexion.Execute("ALTER TABLE Libro ADD COLUMN Genero TEXT NOT NULL DEFAULT ''");
    }
}
