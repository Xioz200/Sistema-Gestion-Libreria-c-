
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Sistema_Gestion_Libreria.Data;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly Database _database;

    public PrestamoRepository(Database database)
    {
        _database = database;
    }

    public int AgregarPrestamo(Prestamo prestamo)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO prestamos
                    (libro_id, usuario_id, fecha_prestamo,
                     fecha_limite, fecha_devolucion, estado)
                SELECT l.id, u.id, @fechaPrestamo,
                       @fechaLimite, NULL, 'Activo'
                FROM libros l
                CROSS JOIN usuarios u
                WHERE l.isbn = @isbn
                  AND l.disponible = 1
                  AND u.documento = @documento
                  AND u.activo = 1
                RETURNING id;";

            command.Parameters.AddWithValue("@fechaPrestamo",
                prestamo.FechaPrestamo.ToString("O"));
            command.Parameters.AddWithValue("@fechaLimite",
                prestamo.FechaLimite.ToString("O"));
            command.Parameters.AddWithValue("@isbn", prestamo.IdLibro);
            command.Parameters.AddWithValue("@documento", prestamo.IdUsuario);

            object? resultado = command.ExecuteScalar();

            if (resultado == null)
                throw new InvalidOperationException(
                    "No se pudo crear el préstamo. Verifica que el libro exista y esté disponible, y que el usuario esté activo.");

            int idPrestamo = Convert.ToInt32(resultado);

            using var actualizarLibro = connection.CreateCommand();
            actualizarLibro.Transaction = transaction;
            actualizarLibro.CommandText = @"
                UPDATE libros
                SET disponible = 0
                WHERE isbn = @isbn;";
            actualizarLibro.Parameters.AddWithValue("@isbn", prestamo.IdLibro);

            if (actualizarLibro.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("No se pudo actualizar la disponibilidad del libro.");

            transaction.Commit();
            return idPrestamo;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool RegistrarDevolucion(int idPrestamo, DateTime fechaDevolucion)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                UPDATE prestamos
                SET fecha_devolucion = @fecha,
                    estado = 'Devuelto'
                WHERE id = @id
                  AND estado IN ('Activo', 'Vencido')
                RETURNING libro_id;";

            command.Parameters.AddWithValue("@fecha", fechaDevolucion.ToString("O"));
            command.Parameters.AddWithValue("@id", idPrestamo);

            object? resultado = command.ExecuteScalar();

            if (resultado == null)
            {
                transaction.Rollback();
                return false;
            }

            int idLibro = Convert.ToInt32(resultado);

            using var actualizarLibro = connection.CreateCommand();
            actualizarLibro.Transaction = transaction;
            actualizarLibro.CommandText = @"
                UPDATE libros
                SET disponible = 1
                WHERE id = @idLibro;";
            actualizarLibro.Parameters.AddWithValue("@idLibro", idLibro);
            actualizarLibro.ExecuteNonQuery();

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool EliminarPrestamo(int idPrestamo)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            using var consultar = connection.CreateCommand();
            consultar.Transaction = transaction;
            consultar.CommandText = @"
                SELECT libro_id, estado
                FROM prestamos
                WHERE id = @id;";
            consultar.Parameters.AddWithValue("@id", idPrestamo);

            int? idLibro = null;
            string? estado = null;

            using (var reader = consultar.ExecuteReader())
            {
                if (reader.Read())
                {
                    idLibro = reader.GetInt32(0);
                    estado = reader.GetString(1);
                }
            }

            if (idLibro == null)
            {
                transaction.Rollback();
                return false;
            }

            if (estado == "Activo" || estado == "Vencido")
            {
                using var actualizarLibro = connection.CreateCommand();
                actualizarLibro.Transaction = transaction;
                actualizarLibro.CommandText = @"
                    UPDATE libros
                    SET disponible = 1
                    WHERE id = @idLibro;";
                actualizarLibro.Parameters.AddWithValue("@idLibro", idLibro.Value);
                actualizarLibro.ExecuteNonQuery();
            }

            using var eliminar = connection.CreateCommand();
            eliminar.Transaction = transaction;
            eliminar.CommandText = "DELETE FROM prestamos WHERE id = @id;";
            eliminar.Parameters.AddWithValue("@id", idPrestamo);

            bool eliminado = eliminar.ExecuteNonQuery() == 1;

            transaction.Commit();
            return eliminado;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public List<Prestamo> ObtenerTodos()
    {
        return Consultar(@"
            SELECT p.id, u.documento, l.isbn,
                   p.fecha_prestamo, p.fecha_limite,
                   p.fecha_devolucion, p.estado
            FROM prestamos p
            INNER JOIN usuarios u ON p.usuario_id = u.id
            INNER JOIN libros l ON p.libro_id = l.id
            ORDER BY p.id;");
    }

    public Prestamo? BuscarPorId(int idPrestamo)
    {
        var resultados = Consultar(@"
            SELECT p.id, u.documento, l.isbn,
                   p.fecha_prestamo, p.fecha_limite,
                   p.fecha_devolucion, p.estado
            FROM prestamos p
            INNER JOIN usuarios u ON p.usuario_id = u.id
            INNER JOIN libros l ON p.libro_id = l.id
            WHERE p.id = @id;",
            "@id", idPrestamo);

        return resultados.Count > 0 ? resultados[0] : null;
    }

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        return Consultar(@"
            SELECT p.id, u.documento, l.isbn,
                   p.fecha_prestamo, p.fecha_limite,
                   p.fecha_devolucion, p.estado
            FROM prestamos p
            INNER JOIN usuarios u ON p.usuario_id = u.id
            INNER JOIN libros l ON p.libro_id = l.id
            WHERE p.estado = @estado
            ORDER BY p.fecha_limite;",
            "@estado", estado.ToString());
    }

    public List<Prestamo> OrdenarPorFechaLimite()
    {
        return Consultar(@"
            SELECT p.id, u.documento, l.isbn,
                   p.fecha_prestamo, p.fecha_limite,
                   p.fecha_devolucion, p.estado
            FROM prestamos p
            INNER JOIN usuarios u ON p.usuario_id = u.id
            INNER JOIN libros l ON p.libro_id = l.id
            ORDER BY p.fecha_limite ASC;");
    }

    private List<Prestamo> Consultar(
        string sql,
        string? nombreParametro = null,
        object? valorParametro = null)
    {
        var prestamos = new List<Prestamo>();

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;

        if (nombreParametro != null)
            command.Parameters.AddWithValue(nombreParametro, valorParametro!);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var prestamo = new Prestamo
            {
                IdPrestamo = reader.GetInt32(0),
                IdUsuario = reader.GetString(1),
                IdLibro = reader.GetString(2),
                FechaPrestamo = DateTime.Parse(reader.GetString(3)),
                FechaLimite = DateTime.Parse(reader.GetString(4)),
                FechaDevolucion = reader.IsDBNull(5)
                    ? null
                    : DateTime.Parse(reader.GetString(5)),
                Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(6))
            };

            prestamos.Add(prestamo);
        }

        return prestamos;
    }

    public int ObtenerTotalPrestamos()
    {
        return EjecutarConteo("SELECT COUNT(*) FROM prestamos;");
    }

    public int ContarPrestamosActivos()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM prestamos WHERE estado = 'Activo';");
    }

    public int ContarPrestamosVencidos()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM prestamos WHERE estado = 'Vencido';");
    }

    public int ContarPrestamosDevueltos()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM prestamos WHERE estado = 'Devuelto';");
    }

    public double ObtenerPromedioDiasPrestamo()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT COALESCE(
                AVG(
                    julianday(
                        COALESCE(fecha_devolucion, fecha_limite)
                    ) - julianday(fecha_prestamo)
                ), 0
            )
            FROM prestamos;";

        return Convert.ToDouble(command.ExecuteScalar());
    }

    private int EjecutarConteo(string sql)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = sql;

        return Convert.ToInt32(command.ExecuteScalar());
    }
}
