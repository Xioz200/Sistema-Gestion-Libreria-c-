
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Sistema_Gestion_Libreria.Data;

public class LibroRepository : ILibroRepository

{

    // ACTUALIZAR LIBRO
    public bool Actualizar(Libro libro)
    {
        if (libro == null)
            throw new ArgumentNullException(nameof(libro));

        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE libros
            SET titulo = @titulo,
                autor = @autor,
                categoria = @categoria,
                anio = @anio
            WHERE isbn = @isbn COLLATE NOCASE;
            """;

        command.Parameters.AddWithValue("@titulo", libro.Titulo);
        command.Parameters.AddWithValue("@autor", libro.Autor);
        command.Parameters.AddWithValue("@categoria", libro.Categoria);
        command.Parameters.AddWithValue("@anio", libro.Anio);
        command.Parameters.AddWithValue("@isbn", libro.Isbn);

        return command.ExecuteNonQuery() > 0;
    }

    private readonly Database _database;

    public LibroRepository(Database database)
    {
        _database = database;
    }

    // AGREGAR LIBRO
    public void Agregar(Libro libro)
    {
        if (libro == null)
            throw new ArgumentNullException(nameof(libro));

        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO libros
            (isbn, titulo, autor, categoria, anio, disponible)
            VALUES
            (@isbn, @titulo, @autor, @categoria, @anio, @disponible);
            """;

        command.Parameters.AddWithValue("@isbn", libro.Isbn);
        command.Parameters.AddWithValue("@titulo", libro.Titulo);
        command.Parameters.AddWithValue("@autor", libro.Autor);
        command.Parameters.AddWithValue("@categoria", libro.Categoria);
        command.Parameters.AddWithValue("@anio", libro.Anio);
        command.Parameters.AddWithValue("@disponible", libro.Disponible ? 1 : 0);

        command.ExecuteNonQuery();
    }

    // ELIMINAR LIBRO
    public bool Eliminar(string isbn)
    {
        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM libros
            WHERE isbn = @isbn COLLATE NOCASE;
            """;

        command.Parameters.AddWithValue("@isbn", isbn);

        return command.ExecuteNonQuery() > 0;
    }

    // OBTENER TODOS LOS LIBROS
    public List<Libro> ObtenerTodos()
    {
        var libros = new List<Libro>();

        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT isbn, titulo, autor, categoria, anio, disponible
            FROM libros;
            """;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    // BUSCAR POR ISBN
    public Libro? BuscarPorIsbn(string isbn)
    {
        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT isbn, titulo, autor, categoria, anio, disponible
            FROM libros
            WHERE isbn = @isbn COLLATE NOCASE;
            """;

        command.Parameters.AddWithValue("@isbn", isbn);

        using var reader = command.ExecuteReader();

        if (reader.Read())
            return MapearLibro(reader);

        return null;
    }

    // BUSCAR POR TITULO
    public List<Libro> BuscarPorTitulo(string titulo)
    {
        var libros = new List<Libro>();

        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT isbn, titulo, autor, categoria, anio, disponible
            FROM libros
            WHERE titulo LIKE @titulo COLLATE NOCASE;
            """;

        command.Parameters.AddWithValue("@titulo", $"%{titulo}%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    // BUSCAR POR AUTOR
    public List<Libro> BuscarPorAutor(string autor)
    {
        var libros = new List<Libro>();

        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT isbn, titulo, autor, categoria, anio, disponible
            FROM libros
            WHERE autor LIKE @autor COLLATE NOCASE;
            """;

        command.Parameters.AddWithValue("@autor", $"%{autor}%");

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    // ORDENAR POR TITULO
    public List<Libro> OrdenarPorTitulo()
    {
        var libros = new List<Libro>();

        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT isbn, titulo, autor, categoria, anio, disponible
            FROM libros
            ORDER BY titulo COLLATE NOCASE;
            """;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    // ORDENAR POR AÑO
    public List<Libro> OrdenarPorAnio()
    {
        var libros = new List<Libro>();

        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT isbn, titulo, autor, categoria, anio, disponible
            FROM libros
            ORDER BY anio;
            """;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    // CONTAR TODOS LOS LIBROS
    public int ObtenerTotal()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM libros;"
        );
    }

    // CONTAR LIBROS DISPONIBLES
    public int ContarDisponibles()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM libros WHERE disponible = 1;"
        );
    }

    // CONTAR LIBROS PRESTADOS
    public int ContarPrestados()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM libros WHERE disponible = 0;"
        );
    }

    // EJECUTAR CONSULTAS DE CONTEO
    private int EjecutarConteo(string sql)
    {
        using var connection = _database.GetConnection();

        using var command = connection.CreateCommand();

        command.CommandText = sql;

        return Convert.ToInt32(command.ExecuteScalar());
    }

    // CONVERTIR REGISTRO SQLITE A OBJETO LIBRO
    private static Libro MapearLibro(SqliteDataReader reader)
    {
        return new Libro
        {
            Isbn = reader.GetString(0),
            Titulo = reader.GetString(1),
            Autor = reader.GetString(2),
            Categoria = reader.GetString(3),
            Anio = reader.GetInt32(4),
            Disponible = reader.GetInt32(5) == 1
        };
    }
}
