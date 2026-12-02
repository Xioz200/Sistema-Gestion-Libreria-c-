
using System;
using System.Collections.Generic;

public class LibroService
{
    private readonly ILibroRepository _repositorio;

    public LibroService(ILibroRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // AGREGAR LIBRO
    public void AgregarLibro(Libro libro)
    {
        if (libro == null)
            throw new ArgumentNullException(nameof(libro));

        if (string.IsNullOrWhiteSpace(libro.Isbn))
            throw new ArgumentException("El ISBN es obligatorio.");

        if (string.IsNullOrWhiteSpace(libro.Titulo))
            throw new ArgumentException("El título es obligatorio.");

        if (libro.Anio <= 0)
            throw new ArgumentException("El año debe ser válido.");

        if (_repositorio.BuscarPorIsbn(libro.Isbn) != null)
        {
            throw new InvalidOperationException(
                "Ya existe un libro registrado con ese ISBN."
            );
        }

        try
        {
            _repositorio.Agregar(libro);
        }
        catch (Microsoft.Data.Sqlite.SqliteException ex)
            when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException(
                "No se pudo registrar el libro porque incumple una restricción de la base de datos.",
                ex
            );
        }
    }


    // ACTUALIZAR LIBRO
    public bool ActualizarLibro(Libro libro)
    {
        if (libro == null)
            throw new ArgumentNullException(nameof(libro));

        if (string.IsNullOrWhiteSpace(libro.Isbn))
            throw new ArgumentException("El ISBN es obligatorio.");

        if (string.IsNullOrWhiteSpace(libro.Titulo))
            throw new ArgumentException("El título es obligatorio.");

        if (string.IsNullOrWhiteSpace(libro.Autor))
            throw new ArgumentException("El autor es obligatorio.");

        if (string.IsNullOrWhiteSpace(libro.Categoria))
            throw new ArgumentException("La categoría es obligatoria.");

        if (libro.Anio <= 0)
            throw new ArgumentException("El año debe ser válido.");

        if (_repositorio.BuscarPorIsbn(libro.Isbn) == null)
            return false;

        try
        {
            return _repositorio.Actualizar(libro);
        }
        catch (Microsoft.Data.Sqlite.SqliteException ex)
            when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException(
                "No se pudo actualizar el libro por una restricción de la base de datos.",
                ex
            );
        }
    }


    // ELIMINAR LIBRO
    
// ELIMINAR LIBRO
public bool EliminarLibro(string isbn)
{
    try
    {
        return _repositorio.Eliminar(isbn);
    }
    catch (Microsoft.Data.Sqlite.SqliteException ex)
        when (ex.SqliteErrorCode == 19)
    {
        throw new InvalidOperationException(
            "No se puede eliminar el libro porque tiene préstamos asociados. Se conserva el historial.",
            ex);
    }
}


    // OBTENER TODOS
    public List<Libro> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    // BUSCAR POR ISBN
    public Libro? BuscarPorIsbn(string isbn)
    {
        return _repositorio.BuscarPorIsbn(isbn);
    }

    // BUSCAR POR TITULO
    public List<Libro> BuscarPorTitulo(string titulo)
    {
        return _repositorio.BuscarPorTitulo(titulo);
    }

    // BUSCAR POR AUTOR
    public List<Libro> BuscarPorAutor(string autor)
    {
        return _repositorio.BuscarPorAutor(autor);
    }

    // ORDENAR POR TITULO
    public List<Libro> OrdenarPorTitulo()
    {
        return _repositorio.OrdenarPorTitulo();
    }

    // ORDENAR POR AÑO
    public List<Libro> OrdenarPorAnio()
    {
        return _repositorio.OrdenarPorAnio();
    }

    // ESTADISTICAS
    public int ObtenerTotalLibros()
    {
        return _repositorio.ObtenerTotal();
    }

    public int ContarLibrosDisponibles()
    {
        return _repositorio.ContarDisponibles();
    }

    public int ContarLibrosPrestados()
    {
        return _repositorio.ContarPrestados();
    }
}
