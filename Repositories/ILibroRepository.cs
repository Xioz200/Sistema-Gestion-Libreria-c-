
using System.Collections.Generic;

public interface ILibroRepository
{
    bool Actualizar(Libro libro);
    void Agregar(Libro libro);

    bool Eliminar(string isbn);

    List<Libro> ObtenerTodos();

    Libro? BuscarPorIsbn(string isbn);

    List<Libro> BuscarPorTitulo(string titulo);

    List<Libro> BuscarPorAutor(string autor);

    List<Libro> OrdenarPorTitulo();

    List<Libro> OrdenarPorAnio();

    int ObtenerTotal();

    int ContarDisponibles();

    int ContarPrestados();
}
