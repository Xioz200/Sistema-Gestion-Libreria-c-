using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class PrestamoService
{
    private readonly IPrestamoRepository _repositorio;

    public PrestamoService(IPrestamoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public void AgregarPrestamo(Prestamo prestamo)
    {
        if (prestamo == null)
            throw new ArgumentNullException(nameof(prestamo));

        if (string.IsNullOrWhiteSpace(prestamo.IdUsuario) ||
            string.IsNullOrWhiteSpace(prestamo.IdLibro))
            throw new ArgumentException("El documento y el ISBN son obligatorios.");

        if (prestamo.FechaPrestamo == DateTime.MinValue ||
            prestamo.FechaLimite == DateTime.MinValue ||
            prestamo.FechaLimite < prestamo.FechaPrestamo)
            throw new ArgumentException("Las fechas del préstamo no son válidas.");

        try
        {
            prestamo.IdPrestamo = _repositorio.AgregarPrestamo(prestamo);
            prestamo.Estado = EstadoPrestamo.Activo;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException(
                "No se pudo registrar el préstamo por una restricción de la base de datos.", ex);
        }
    }

    public bool RegistrarDevolucion(int idPrestamo) =>
        _repositorio.RegistrarDevolucion(idPrestamo, DateTime.Now);

    public bool EliminarPrestamo(int idPrestamo) =>
        _repositorio.EliminarPrestamo(idPrestamo);

    public List<Prestamo> ObtenerTodos() =>
        _repositorio.ObtenerTodos();

    public Prestamo? BuscarPorId(int idPrestamo) =>
        _repositorio.BuscarPorId(idPrestamo);

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado) =>
        _repositorio.BuscarPorEstado(estado);

    public List<Prestamo> OrdenarPorFechaLimite() =>
        _repositorio.OrdenarPorFechaLimite();

    public int ObtenerTotalPrestamos() =>
        _repositorio.ObtenerTotalPrestamos();

    public int ContarPrestamosActivos() =>
        _repositorio.ContarPrestamosActivos();

    public int ContarPrestamosVencidos() =>
        _repositorio.ContarPrestamosVencidos();

    public int ContarPrestamosDevueltos() =>
        _repositorio.ContarPrestamosDevueltos();

    public double ObtenerPromedioDiasPrestamo() =>
        _repositorio.ObtenerPromedioDiasPrestamo();
}
