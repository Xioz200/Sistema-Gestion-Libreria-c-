
using Microsoft.Data.Sqlite;

namespace Sistema_Gestion_Libreria.Data
{
    public class Database
    {
        private readonly string _connectionString;

        public Database()
        {
            string carpetaDatos = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData
            );

            string carpetaBiblioteca = Path.Combine(
                carpetaDatos,
                "SistemaGestionLibreria"
            );

            Directory.CreateDirectory(carpetaBiblioteca);

            string rutaBaseDatos = Path.Combine(
                carpetaBiblioteca,
                "biblioteca.db"
            );

            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = rutaBaseDatos,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            };

            _connectionString = builder.ToString();
        }

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);

            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public void Initialize()
        {
            using var connection = GetConnection();

            string sql = """
            CREATE TABLE IF NOT EXISTS libros (
                id INTEGER PRIMARY KEY,
                isbn TEXT NOT NULL UNIQUE,
                titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
                autor TEXT NOT NULL,
                categoria TEXT NOT NULL,
                anio INTEGER NOT NULL CHECK(anio > 0),
                disponible INTEGER NOT NULL DEFAULT 1
                CHECK(disponible IN (0, 1))
                ) STRICT;

            CREATE TABLE IF NOT EXISTS usuarios (
                id INTEGER PRIMARY KEY,
                documento TEXT NOT NULL UNIQUE,
                nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
                telefono TEXT NOT NULL,
                email TEXT NOT NULL,
                activo INTEGER NOT NULL DEFAULT 1
                    CHECK(activo IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS prestamos (
                id INTEGER PRIMARY KEY,
                libro_id INTEGER NOT NULL,
                usuario_id INTEGER NOT NULL,
                fecha_prestamo TEXT NOT NULL,
                fecha_limite TEXT NOT NULL,
                fecha_devolucion TEXT,
                estado TEXT NOT NULL
                    CHECK(estado IN ('Activo', 'Devuelto', 'Vencido')),
                FOREIGN KEY (libro_id) REFERENCES libros(id),
                FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
            ) STRICT;
            """;

            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}
