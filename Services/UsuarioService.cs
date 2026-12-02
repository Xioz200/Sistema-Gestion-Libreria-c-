
using Microsoft.Data.Sqlite;

public class UsuarioService
{
    private readonly IUsuarioRepository _repositorio;

    public UsuarioService(IUsuarioRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public void AgregarUsuario(Usuario usuario)
    {
        if (usuario == null)
            throw new ArgumentNullException(nameof(usuario));

        if (string.IsNullOrWhiteSpace(usuario.Documento))
            throw new ArgumentException("El documento es obligatorio.");

        if (string.IsNullOrWhiteSpace(usuario.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (_repositorio.BuscarPorDocumento(usuario.Documento) != null)
            throw new InvalidOperationException(
                "Ya existe un usuario registrado con ese documento.");

        try
        {
            _repositorio.Agregar(usuario);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException(
                "No se pudo registrar el usuario: el documento ya existe o los datos no son válidos.", ex);
        }
    }

    public bool ActualizarUsuario(Usuario usuario)
    {
        if (usuario == null)
            throw new ArgumentNullException(nameof(usuario));

        try
        {
            return _repositorio.Actualizar(usuario);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException(
                "No se pudo actualizar el usuario.", ex);
        }
    }

    public bool EliminarUsuario(string documento)
    {
        try
        {
            return _repositorio.Eliminar(documento);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new InvalidOperationException(
                "No se puede eliminar el usuario porque tiene préstamos relacionados.", ex);
        }
    }

    public List<Usuario> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public Usuario? BuscarPorDocumento(string documento)
    {
        return _repositorio.BuscarPorDocumento(documento);
    }

    public List<Usuario> BuscarPorNombre(string nombre)
    {
        return _repositorio.BuscarPorNombre(nombre);
    }

    public List<Usuario> OrdenarPorNombre()
    {
        return _repositorio.OrdenarPorNombre();
    }

    public int ObtenerTotalUsuarios()
    {
        return _repositorio.ObtenerTotal();
    }

    public int ContarUsuariosActivos()
    {
        return _repositorio.ContarActivos();
    }

    public int ContarUsuariosInactivos()
    {
        return _repositorio.ContarInactivos();
    }
}
