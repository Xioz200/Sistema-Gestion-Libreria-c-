
using System;
using System.Collections.Generic;

public interface IPrestamoRepository
{
    int AgregarPrestamo(Prestamo prestamo);
    bool EliminarPrestamo(int idPrestamo);
    bool RegistrarDevolucion(int idPrestamo, DateTime fechaDevolucion);

    List<Prestamo> ObtenerTodos();
    Prestamo? BuscarPorId(int idPrestamo);
    List<Prestamo> BuscarPorEstado(EstadoPrestamo estado);
    List<Prestamo> OrdenarPorFechaLimite();

    int ObtenerTotalPrestamos();
    int ContarPrestamosActivos();
    int ContarPrestamosVencidos();
    int ContarPrestamosDevueltos();
    double ObtenerPromedioDiasPrestamo();
}

