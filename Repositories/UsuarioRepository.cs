
using Microsoft.Data.Sqlite;
using Sistema_Gestion_Libreria.Data;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;

    public UsuarioRepository(Database database)
    {
        _database = database;
    }

    public void Agregar(Usuario usuario)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO usuarios (documento, nombre, telefono, email, activo)
            VALUES (@documento, @nombre, @telefono, @email, @activo);";

        command.Parameters.AddWithValue("@documento", usuario.Documento);
        command.Parameters.AddWithValue("@nombre", usuario.Nombre);
        command.Parameters.AddWithValue("@telefono", usuario.Telefono);
        command.Parameters.AddWithValue("@email", usuario.Email);
        command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

        command.ExecuteNonQuery();
    }

    public bool Actualizar(Usuario usuario)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE usuarios
            SET nombre = @nombre,
                telefono = @telefono,
                email = @email,
                activo = @activo
            WHERE documento = @documento;";

        command.Parameters.AddWithValue("@documento", usuario.Documento);
        command.Parameters.AddWithValue("@nombre", usuario.Nombre);
        command.Parameters.AddWithValue("@telefono", usuario.Telefono);
        command.Parameters.AddWithValue("@email", usuario.Email);
        command.Parameters.AddWithValue("@activo", usuario.Activo ? 1 : 0);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(string documento)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            DELETE FROM usuarios
            WHERE documento = @documento;";

        command.Parameters.AddWithValue("@documento", documento);

        return command.ExecuteNonQuery() > 0;
    }

    public Usuario? BuscarPorDocumento(string documento)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT documento, nombre, telefono, email, activo
            FROM usuarios
            WHERE documento = @documento;";

        command.Parameters.AddWithValue("@documento", documento);

        using var reader = command.ExecuteReader();

        if (reader.Read())
            return MapearUsuario(reader);

        return null;
    }

    public List<Usuario> ObtenerTodos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT documento, nombre, telefono, email, activo
            FROM usuarios
            ORDER BY nombre;";

        using var reader = command.ExecuteReader();

        List<Usuario> usuarios = new();

        while (reader.Read())
            usuarios.Add(MapearUsuario(reader));

        return usuarios;
    }

    public List<Usuario> BuscarPorNombre(string nombre)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT documento, nombre, telefono, email, activo
            FROM usuarios
            WHERE nombre LIKE @nombre
            ORDER BY nombre;";

        command.Parameters.AddWithValue("@nombre", $"%{nombre}%");

        using var reader = command.ExecuteReader();

        List<Usuario> usuarios = new();

        while (reader.Read())
            usuarios.Add(MapearUsuario(reader));

        return usuarios;
    }

    public List<Usuario> OrdenarPorNombre()
    {
        return ObtenerTodos();
    }

    public int ObtenerTotal()
    {
        return EjecutarConteo("SELECT COUNT(*) FROM usuarios;");
    }

    public int ContarActivos()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM usuarios WHERE activo = 1;");
    }

    public int ContarInactivos()
    {
        return EjecutarConteo(
            "SELECT COUNT(*) FROM usuarios WHERE activo = 0;");
    }

    private int EjecutarConteo(string sql)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = sql;

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private Usuario MapearUsuario(SqliteDataReader reader)
    {
        return new Usuario
        {
            Documento = reader.GetString(0),
            Nombre = reader.GetString(1),
            Telefono = reader.GetString(2),
            Email = reader.GetString(3),
            Activo = reader.GetInt64(4) == 1
        };
    }
}
