using System;
using System.Collections.Generic;
using Sistema_Gestion_Libreria.Data;

class Program
{
    // ==========================================
    // PUNTO DE ENTRADA
    // ==========================================


    static void Main()
    {
        Database database = new Database();
        database.Initialize();

        ILibroRepository libroRepository = new LibroRepository(database);
        LibroService servicioLibros = new LibroService(libroRepository);

        IUsuarioRepository usuarioRepository = new UsuarioRepository(database);
        UsuarioService servicioUsuarios = new UsuarioService(usuarioRepository);

        IPrestamoRepository prestamoRepository = new PrestamoRepository(database);
        PrestamoService servicioPrestamos = new PrestamoService(prestamoRepository);

        ShowMainMenu(servicioLibros, servicioUsuarios, servicioPrestamos);
    }


    // ==========================================
    static void AgregarLibroSiNoExiste(LibroService servicioLibros, Libro libro)
    {
        if (servicioLibros.BuscarPorIsbn(libro.Isbn) == null)
        {
            servicioLibros.AgregarLibro(libro);
        }
    }
    // MENU PRINCIPAL
    // ==========================================

    static void ShowMainMenu(
    LibroService servicioLibros,
    UsuarioService servicioUsuarios,
    PrestamoService servicioPrestamos)
    {
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("       SISTEMA DE GESTION DE BIBLIOTECA");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Prestamos");
            Console.WriteLine("4. Busquedas y reportes");
            Console.WriteLine("5. Guardar / Cargar datos");
            Console.WriteLine("6. Salir");
            Console.WriteLine("========================================");

            int opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    ShowBooksMenu(servicioLibros);
                    break;

                case 2:
                    ShowUsersMenu(servicioUsuarios);
                    break;

                case 3:
                    ShowLoansMenu(servicioPrestamos);
                    break;

                case 4:
                    UpdateUserMenu(servicioUsuarios);
                    break;

                case 5:
                    DeleteUser(servicioUsuarios);
                    break;

                case 6:
                    continuar = !ConfirmExitAndSave();
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }
        }
    }

    // ==========================================
    // FEATURE: BOOKS MENU
    // ==========================================

    static void ShowBooksMenu(LibroService servicioLibros)
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             GESTION DE LIBROS");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Registrar libro");
            Console.WriteLine("2. Listar libros");
            Console.WriteLine("3. Ver detalle de libro");
            Console.WriteLine("4. Actualizar libro");
            Console.WriteLine("5. Eliminar libro");
            Console.WriteLine("0. Volver al menu principal");
            Console.WriteLine("========================================");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    RegisterBook(servicioLibros);
                    break;

                case 2:
                    ListBooksMenu(servicioLibros);
                    break;

                case 3:
                    ViewBookDetail(servicioLibros);
                    break;

                case 4:
                    UpdateBookMenu(servicioLibros);
                    break;

                case 5:
                    DeleteBook(servicioLibros);
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu principal...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    // REGISTRAR LIBRO


    // REGISTRAR LIBRO

    static void RegisterBook(LibroService servicioLibros)
    {
        Console.WriteLine();
        Console.WriteLine("========== REGISTRAR LIBRO ==========");

        try
        {
            Console.Write("ISBN: ");
            string isbn = Console.ReadLine() ?? "";

            Console.Write("Título: ");
            string titulo = Console.ReadLine() ?? "";

            Console.Write("Autor: ");
            string autor = Console.ReadLine() ?? "";

            Console.Write("Categoría: ");
            string categoria = Console.ReadLine() ?? "";

            Console.Write("Año de publicación: ");
            if (!int.TryParse(Console.ReadLine(), out int anio))
            {
                Console.WriteLine("Error: debes introducir un año válido.");
                return;
            }

            Libro nuevoLibro = new Libro(
                isbn,
                titulo,
                autor,
                categoria,
                anio,
                true
            );

            servicioLibros.AgregarLibro(nuevoLibro);

            Console.WriteLine();
            Console.WriteLine("¡Libro registrado correctamente!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error de validación: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            Console.WriteLine("Error al guardar el libro en SQLite.");
        }
    }


    // LISTAR LIBROS

    static void ListBooksMenu(LibroService servicioLibros)
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========== LISTAR LIBROS ==========");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Listar disponibles");
            Console.WriteLine("3. Listar prestados");
            Console.WriteLine("0. Volver");

            opcion = ReadOption();


            switch (opcion)
            {
                case 1:
                    ListBooksAll(servicioLibros);
                    break;

                case 2:
                    ListBooksAvailable();
                    break;

                case 3:
                    ListBooksBorrowed();
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu de libros...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }


        } while (opcion != 0);
    }

    static void ListBooksAll(LibroService servicioLibros)
    {
        Console.WriteLine();
        Console.WriteLine("========== TODOS LOS LIBROS ==========");

        List<Libro> libros = servicioLibros.ObtenerTodos();

        if (libros.Count == 0)
        {
            Console.WriteLine("No hay libros registrados.");
            return;
        }

        foreach (Libro libro in libros)
        {
            Console.WriteLine(libro);
        }
    }

    static void ListBooksAvailable()
    {
        Console.WriteLine(
            "Se ha seleccionado listar los libros disponibles."
        );
    }

    static void ListBooksBorrowed()
    {
        Console.WriteLine(
            "Se ha seleccionado listar los libros prestados."
        );
    }

    // DETALLE DE LIBRO


    static void ViewBookDetail(LibroService servicioLibros)
    {
        Console.WriteLine();
        Console.WriteLine("========== DETALLE DE LIBRO ==========");

        Console.Write("Introduce el ISBN del libro: ");
        string isbn = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(isbn))
        {
            Console.WriteLine("Debes introducir un ISBN.");
            return;
        }

        Libro? libro = servicioLibros.BuscarPorIsbn(isbn);

        if (libro == null)
        {
            Console.WriteLine("No se encontró ningún libro con ese ISBN.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("========== INFORMACIÓN DEL LIBRO ==========");
        Console.WriteLine($"ISBN: {libro.Isbn}");
        Console.WriteLine($"Título: {libro.Titulo}");
        Console.WriteLine($"Autor: {libro.Autor}");
        Console.WriteLine($"Categoría: {libro.Categoria}");
        Console.WriteLine($"Año de publicación: {libro.Anio}");
        Console.WriteLine($"Estado: {(libro.Disponible ? "Disponible" : "Prestado")}");
    }


    // ACTUALIZAR LIBRO

    static void UpdateBookMenu(LibroService servicioLibros)
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========== ACTUALIZAR LIBRO ==========");
            Console.WriteLine("1. Editar titulo");
            Console.WriteLine("2. Editar autor");
            Console.WriteLine("3. Editar año / categoria");
            Console.WriteLine("0. Volver");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    EditBookTitle(servicioLibros);
                    break;

                case 2:
                    EditBookAuthor(servicioLibros);
                    break;

                case 3:
                    EditBookYearCategory(servicioLibros);
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu de libros...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }


    static void EditBookTitle(LibroService servicioLibros)
    {
        Console.Write("ISBN del libro: ");
        string isbn = Console.ReadLine() ?? "";

        Libro? libro = servicioLibros.BuscarPorIsbn(isbn);

        if (libro == null)
        {
            Console.WriteLine("No se encontró el libro.");
            return;
        }

        Console.Write($"Nuevo título (actual: {libro.Titulo}): ");
        libro.Titulo = Console.ReadLine() ?? "";

        GuardarCambiosLibro(servicioLibros, libro);
    }

    static void EditBookAuthor(LibroService servicioLibros)
    {
        Console.Write("ISBN del libro: ");
        string isbn = Console.ReadLine() ?? "";

        Libro? libro = servicioLibros.BuscarPorIsbn(isbn);

        if (libro == null)
        {
            Console.WriteLine("No se encontró el libro.");
            return;
        }

        Console.Write($"Nuevo autor (actual: {libro.Autor}): ");
        libro.Autor = Console.ReadLine() ?? "";

        GuardarCambiosLibro(servicioLibros, libro);
    }

    static void EditBookYearCategory(LibroService servicioLibros)
    {
        Console.Write("ISBN del libro: ");
        string isbn = Console.ReadLine() ?? "";

        Libro? libro = servicioLibros.BuscarPorIsbn(isbn);

        if (libro == null)
        {
            Console.WriteLine("No se encontró el libro.");
            return;
        }

        Console.Write($"Nuevo año (actual: {libro.Anio}): ");
        string entradaAnio = Console.ReadLine() ?? "";

        if (!int.TryParse(entradaAnio, out int nuevoAnio) || nuevoAnio <= 0)
        {
            Console.WriteLine("El año introducido no es válido.");
            return;
        }

        Console.Write($"Nueva categoría (actual: {libro.Categoria}): ");
        string nuevaCategoria = Console.ReadLine() ?? "";

        libro.Anio = nuevoAnio;
        libro.Categoria = nuevaCategoria;

        GuardarCambiosLibro(servicioLibros, libro);
    }

    static void GuardarCambiosLibro(
        LibroService servicioLibros,
        Libro libro)
    {
        try
        {
            if (servicioLibros.ActualizarLibro(libro))
                Console.WriteLine("¡Libro actualizado correctamente!");
            else
                Console.WriteLine("No se pudo encontrar el libro.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error de validación: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }


    // ELIMINAR LIBRO


    // ELIMINAR LIBRO
    static void DeleteBook(LibroService servicioLibros)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("             ELIMINAR LIBRO");
        Console.WriteLine("========================================");

        Console.Write("Ingrese el ISBN del libro: ");
        string isbn = Console.ReadLine() ?? "";

        Libro? libro = servicioLibros.BuscarPorIsbn(isbn);

        if (libro == null)
        {
            Console.WriteLine("No se encontró ningún libro con ese ISBN.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Título: {libro.Titulo}");
        Console.WriteLine($"Autor: {libro.Autor}");
        Console.WriteLine($"ISBN: {libro.Isbn}");

        if (!libro.Disponible)
        {
            Console.WriteLine("No se puede eliminar: el libro figura como prestado.");
            return;
        }

        Console.WriteLine();
        Console.Write("¿Está seguro de eliminar este libro? (S/N): ");
        string confirmacion = Console.ReadLine() ?? "";

        if (!confirmacion.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Eliminación cancelada.");
            return;
        }

        try
        {
            if (servicioLibros.EliminarLibro(isbn))
                Console.WriteLine("¡Libro eliminado correctamente!");
            else
                Console.WriteLine("No se pudo eliminar el libro.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }


    // ==========================================
    // FEATURE: USERS MENU
    // ==========================================

    static void ShowUsersMenu(UsuarioService servicioUsuarios)
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("           GESTION DE USUARIOS");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Registrar usuario");
            Console.WriteLine("2. Listar usuarios");
            Console.WriteLine("3. Ver detalle de usuario");
            Console.WriteLine("4. Actualizar usuario");
            Console.WriteLine("5. Eliminar usuario");
            Console.WriteLine("0. Volver al menu principal");
            Console.WriteLine("========================================");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    RegisterUser(servicioUsuarios);
                    break;

                case 2:
                    ListUsers(servicioUsuarios);
                    break;

                case 3:
                    ViewUserDetail(servicioUsuarios);
                    break;

                case 4:
                    Console.WriteLine("\nModulo de busquedas y reportes pendiente de conectar.");
                    break;

                case 5:
                    Console.WriteLine("\nModulo de guardar y cargar datos pendiente de conectar.");
                    break;
                case 0:
                    Console.WriteLine("Regresando al menu principal...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }


    static void RegisterUser(UsuarioService servicioUsuarios)
    {
        Console.WriteLine("\n========== REGISTRAR USUARIO ==========");

        Console.Write("Documento: ");
        string documento = Console.ReadLine() ?? "";

        Console.Write("Nombre completo: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Teléfono: ");
        string telefono = Console.ReadLine() ?? "";

        Console.Write("Correo electrónico: ");
        string email = Console.ReadLine() ?? "";

        try
        {
            Usuario usuario = new Usuario(
                documento,
                nombre,
                telefono,
                email,
                true
            );

            servicioUsuarios.AgregarUsuario(usuario);

            Console.WriteLine("\n¡Usuario registrado correctamente!");
        }
        catch (Exception ex) when (
            ex is InvalidOperationException ||
            ex is ArgumentException)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    static void ListUsers(UsuarioService servicioUsuarios)
    {
        Console.WriteLine("\n========== USUARIOS REGISTRADOS ==========");

        List<Usuario> usuarios = servicioUsuarios.ObtenerTodos();

        if (usuarios.Count == 0)
        {
            Console.WriteLine("No hay usuarios registrados.");
            return;
        }

        foreach (Usuario usuario in usuarios)
        {
            Console.WriteLine(usuario.ResumenCorto());
        }

        Console.WriteLine($"\nTotal: {servicioUsuarios.ObtenerTotalUsuarios()}");
        Console.WriteLine($"Activos: {servicioUsuarios.ContarUsuariosActivos()}");
        Console.WriteLine($"Inactivos: {servicioUsuarios.ContarUsuariosInactivos()}");
    }

    static void ViewUserDetail(UsuarioService servicioUsuarios)
    {
        Console.WriteLine("\n========== CONSULTAR USUARIO ==========");

        Console.Write("Ingrese el documento: ");
        string documento = Console.ReadLine() ?? "";

        Usuario? usuario = servicioUsuarios.BuscarPorDocumento(documento);

        if (usuario == null)
        {
            Console.WriteLine("No se encontró el usuario.");
            return;
        }

        Console.WriteLine("\n========== DETALLE DEL USUARIO ==========");
        Console.WriteLine(usuario.DetalleCompleto());
    }


    // ACTUALIZAR USUARIO


    static void UpdateUserMenu(UsuarioService servicioUsuarios)
    {
        int opcion;

        do
        {
            Console.WriteLine("\n========== ACTUALIZAR USUARIO ==========");
            Console.WriteLine("1. Editar nombre");
            Console.WriteLine("2. Editar contacto");
            Console.WriteLine("3. Activar / desactivar");
            Console.WriteLine("0. Volver");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    EditUserName(servicioUsuarios);
                    break;

                case 2:
                    EditUserContact(servicioUsuarios);
                    break;

                case 3:
                    ToggleUserActiveStatus(servicioUsuarios);
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu de usuarios...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    static void EditUserName(UsuarioService servicioUsuarios)
    {
        Console.Write("\nDocumento del usuario: ");
        string documento = Console.ReadLine() ?? "";

        Usuario? usuario = servicioUsuarios.BuscarPorDocumento(documento);

        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        usuario.Nombre = Console.ReadLine() ?? "";

        try
        {
            if (servicioUsuarios.ActualizarUsuario(usuario))
                Console.WriteLine("Nombre actualizado correctamente.");
            else
                Console.WriteLine("No se pudo actualizar el usuario.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void EditUserContact(UsuarioService servicioUsuarios)
    {
        Console.Write("\nDocumento del usuario: ");
        string documento = Console.ReadLine() ?? "";

        Usuario? usuario = servicioUsuarios.BuscarPorDocumento(documento);

        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            return;
        }

        Console.Write("Nuevo teléfono: ");
        usuario.Telefono = Console.ReadLine() ?? "";

        Console.Write("Nuevo correo: ");
        usuario.Email = Console.ReadLine() ?? "";

        try
        {
            if (servicioUsuarios.ActualizarUsuario(usuario))
                Console.WriteLine("Contacto actualizado correctamente.");
            else
                Console.WriteLine("No se pudo actualizar el usuario.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ToggleUserActiveStatus(UsuarioService servicioUsuarios)
    {
        Console.Write("\nDocumento del usuario: ");
        string documento = Console.ReadLine() ?? "";

        Usuario? usuario = servicioUsuarios.BuscarPorDocumento(documento);

        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            return;
        }

        usuario.Activo = !usuario.Activo;

        try
        {
            if (servicioUsuarios.ActualizarUsuario(usuario))
            {
                Console.WriteLine(
                    usuario.Activo
                        ? "Usuario activado correctamente."
                        : "Usuario desactivado correctamente."
                );
            }
            else
            {
                Console.WriteLine("No se pudo actualizar el estado.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void DeleteUser(UsuarioService servicioUsuarios)
    {
        Console.Write("\nDocumento del usuario que desea eliminar: ");
        string documento = Console.ReadLine() ?? "";

        Usuario? usuario = servicioUsuarios.BuscarPorDocumento(documento);

        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            return;
        }

        Console.WriteLine(usuario.DetalleCompleto());

        Console.Write("¿Confirma la eliminación? (S/N): ");
        string confirmacion = Console.ReadLine() ?? "";

        if (!confirmacion.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Eliminación cancelada.");
            return;
        }

        try
        {
            if (servicioUsuarios.EliminarUsuario(documento))
                Console.WriteLine("Usuario eliminado correctamente.");
            else
                Console.WriteLine("No se pudo eliminar el usuario.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"No se puede eliminar: {ex.Message}");
        }
    }


    // ==========================================
    // FEATURE: LOANS MENU
    // ==========================================

    static void ShowLoansMenu(PrestamoService servicioPrestamos)
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("           GESTION DE PRESTAMOS");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Crear prestamo");
            Console.WriteLine("2. Listar prestamos");
            Console.WriteLine("3. Ver detalle de prestamo");
            Console.WriteLine("4. Registrar devolucion");
            Console.WriteLine("5. Eliminar prestamo");
            Console.WriteLine("0. Volver al menu principal");
            Console.WriteLine("========================================");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    CreateLoan(servicioPrestamos);
                    break;

                case 2:
                    ListLoansMenu(servicioPrestamos);
                    break;

                case 3:
                    ViewLoanDetail(servicioPrestamos);
                    break;

                case 4:
                    RegisterReturn(servicioPrestamos);
                    break;

                case 5:
                    DeleteLoan(servicioPrestamos);
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu principal...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    static void CreateLoan(PrestamoService servicioPrestamos)
    {
        Console.WriteLine("\n========== REGISTRAR PRESTAMO ==========");

        Console.Write("Documento del usuario: ");
        string documento = Console.ReadLine() ?? "";

        Console.Write("ISBN del libro: ");
        string isbn = Console.ReadLine() ?? "";

        DateTime fechaPrestamo = DateTime.Now;
        DateTime fechaLimite = fechaPrestamo.AddDays(14);

        Prestamo prestamo = new Prestamo(
            0,
            documento,
            isbn,
            fechaPrestamo,
            fechaLimite,
            null,
            EstadoPrestamo.Activo
        );

        try
        {
            servicioPrestamos.AgregarPrestamo(prestamo);

            Console.WriteLine("\n¡Prestamo registrado correctamente!");
            Console.WriteLine($"Numero de prestamo: {prestamo.IdPrestamo}");
            Console.WriteLine($"Fecha limite: {fechaLimite:dd/MM/yyyy}");
        }
        catch (Exception ex) when (
            ex is InvalidOperationException ||
            ex is ArgumentException)
        {
            Console.WriteLine($"\nNo se pudo registrar el prestamo: {ex.Message}");
        }
    }
    static void DeleteLoan(PrestamoService servicioPrestamos)
    {
        Console.WriteLine("\n========== ELIMINAR PRESTAMO ==========");
        Console.Write("ID del prestamo: ");

        if (!int.TryParse(Console.ReadLine(), out int idPrestamo) || idPrestamo <= 0)
        {
            Console.WriteLine("Ingrese un ID valido.");
            return;
        }

        Prestamo? prestamo = servicioPrestamos.BuscarPorId(idPrestamo);

        if (prestamo == null)
        {
            Console.WriteLine("Prestamo no encontrado.");
            return;
        }

        Console.WriteLine("\n" + prestamo.DetalleCompleto());
        Console.Write("\n¿Confirma la eliminacion? (S/N): ");

        string confirmacion = Console.ReadLine() ?? "";

        if (!confirmacion.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Eliminacion cancelada.");
            return;
        }

        try
        {
            if (servicioPrestamos.EliminarPrestamo(idPrestamo))
                Console.WriteLine("Prestamo eliminado correctamente.");
            else
                Console.WriteLine("No se pudo eliminar el prestamo.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar el prestamo: {ex.Message}");
        }
    }

    // ==========================================
    // PRUEBAS DEL SERVICIO DE USUARIOS
    // ==========================================

    static void MostrarPruebaUsuarioService(UsuarioService servicioUsuarios)
    {
        servicioUsuarios.AgregarUsuario(new Usuario(
            "1001001001", "Ana López", "3001234567",
            "ana@email.com", true
        ));

        servicioUsuarios.AgregarUsuario(new Usuario(
            "1001001001", "Ana López", "3001234567",
            "ana@email.com", true
        ));

        servicioUsuarios.AgregarUsuario(new Usuario(
            "1002002002", "Carlos Pérez", "3107654321",
            "carlos@email.com", false
        ));

        servicioUsuarios.AgregarUsuario(new Usuario(
            "1003003003", "María Gómez", "3209876543",
            "maria@email.com", true
        ));

        servicioUsuarios.AgregarUsuario(new Usuario(
            "1004004004", "Andrés Rodríguez", "3155555555",
            "andres@email.com", true
        ));

        Console.WriteLine("\n===== PRUEBAS DEL SERVICIO DE USUARIOS =====");

        Console.WriteLine("\n--- Todos los usuarios ---");

        foreach (Usuario usuario in servicioUsuarios.ObtenerTodos())
        {
            Console.WriteLine(usuario.ResumenCorto());
        }

        Console.WriteLine("\n--- Buscar por documento ---");

        Usuario? encontrado =
            servicioUsuarios.BuscarPorDocumento("1001001001");

        Console.WriteLine(
            encontrado?.ResumenCorto() ?? "Usuario no encontrado."
        );

        Console.WriteLine("\n--- Buscar por nombre: Carlos ---");

        foreach (Usuario usuario in servicioUsuarios.BuscarPorNombre("Carlos"))
        {
            Console.WriteLine(usuario.ResumenCorto());
        }

        Console.WriteLine("\n--- Usuarios ordenados por nombre ---");

        foreach (Usuario usuario in servicioUsuarios.OrdenarPorNombre())
        {
            Console.WriteLine(usuario.Nombre);
        }

        Console.WriteLine("\n--- Eliminar usuario ---");

        bool eliminado = servicioUsuarios.EliminarUsuario("1004004004");

        Console.WriteLine(
            eliminado ? "Usuario eliminado correctamente."
                      : "No se encontró el usuario."
        );

        Console.WriteLine(
            $"Total de usuarios después de eliminar: {servicioUsuarios.ObtenerTodos().Count}"
        );
        Console.WriteLine("\n--- ESTADÍSTICAS DE USUARIOS ---");

        Console.WriteLine(
            $"Total de usuarios: {servicioUsuarios.ObtenerTotalUsuarios()}");

        Console.WriteLine(
            $"Usuarios activos: {servicioUsuarios.ContarUsuariosActivos()}");

        Console.WriteLine(
            $"Usuarios inactivos: {servicioUsuarios.ContarUsuariosInactivos()}");

        // ==========================================
        // PRUEBAS DE CASOS NEGATIVOS
        // ==========================================

        Console.WriteLine("\n--- Pruebas de casos negativos ---");

        // Intentar registrar un usuario duplicado.
        Console.WriteLine("\nIntentar agregar un usuario duplicado:");

        try
        {
            servicioUsuarios.AgregarUsuario(new Usuario(
                "1001001001",
                "Usuario duplicado",
                "3000000000",
                "duplicado@email.com",
                true
            ));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error controlado: {ex.Message}");
        }

        // Buscar un usuario inexistente.
        Console.WriteLine("\nBuscar un documento inexistente:");

        Usuario? usuarioInexistente =
            servicioUsuarios.BuscarPorDocumento("9999999999");

        Console.WriteLine(
            usuarioInexistente == null
                ? "Usuario no encontrado. Prueba correcta."
                : usuarioInexistente.ToString()
        );

        // Intentar eliminar un usuario inexistente.
        Console.WriteLine("\nEliminar un documento inexistente:");

        bool eliminacionInexistente =
            servicioUsuarios.EliminarUsuario("9999999999");

        Console.WriteLine(
            eliminacionInexistente
                ? "Usuario eliminado."
                : "No se encontró el usuario. Prueba correcta."
        );
    }


    // LISTAR PRESTAMOS

    static void ListLoansMenu(PrestamoService servicioPrestamos)
    {
        int opcion;

        do
        {
            Console.WriteLine("\n========== LISTAR PRESTAMOS ==========");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Listar activos");
            Console.WriteLine("3. Listar cerrados");
            Console.WriteLine("0. Volver");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    ListLoansAll(servicioPrestamos);
                    break;

                case 2:
                    ListLoansActive(servicioPrestamos);
                    break;

                case 3:
                    ListLoansClosed(servicioPrestamos);
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu de prestamos...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    static void ListLoansAll(PrestamoService servicioPrestamos)
    {
        Console.WriteLine("\n========== TODOS LOS PRESTAMOS ==========");

        List<Prestamo> prestamos = servicioPrestamos.ObtenerTodos();

        if (prestamos.Count == 0)
        {
            Console.WriteLine("No hay prestamos registrados.");
            return;
        }

        foreach (Prestamo prestamo in prestamos)
        {
            Console.WriteLine(prestamo.ResumenCorto());
        }

        Console.WriteLine($"\nTotal: {servicioPrestamos.ObtenerTotalPrestamos()}");
        Console.WriteLine($"Activos: {servicioPrestamos.ContarPrestamosActivos()}");
        Console.WriteLine($"Vencidos: {servicioPrestamos.ContarPrestamosVencidos()}");
        Console.WriteLine($"Devueltos: {servicioPrestamos.ContarPrestamosDevueltos()}");
        Console.WriteLine(
            $"Promedio de dias: {servicioPrestamos.ObtenerPromedioDiasPrestamo():F1}");
    }

    static void ListLoansActive(PrestamoService servicioPrestamos)
    {
        Console.WriteLine("\n========== PRESTAMOS ACTIVOS ==========");

        List<Prestamo> prestamos =
            servicioPrestamos.BuscarPorEstado(EstadoPrestamo.Activo);

        if (prestamos.Count == 0)
        {
            Console.WriteLine("No hay prestamos activos.");
            return;
        }

        foreach (Prestamo prestamo in prestamos)
        {
            Console.WriteLine(prestamo.ResumenCorto());

            if (prestamo.EstaVencido())
                Console.WriteLine("  ADVERTENCIA: Este prestamo esta vencido.");
        }
    }

    static void ListLoansClosed(PrestamoService servicioPrestamos)
    {
        Console.WriteLine("\n========== PRESTAMOS CERRADOS ==========");

        List<Prestamo> prestamos =
            servicioPrestamos.BuscarPorEstado(EstadoPrestamo.Devuelto);

        if (prestamos.Count == 0)
        {
            Console.WriteLine("No hay prestamos devueltos.");
            return;
        }

        foreach (Prestamo prestamo in prestamos)
        {
            Console.WriteLine(prestamo.ResumenCorto());
        }
    }

    static void ListLoansAll()
    {
        Console.WriteLine(
            "Se ha seleccionado listar todos los prestamos."
        );
    }

    static void ListLoansActive()
    {
        Console.WriteLine(
            "Se ha seleccionado listar los prestamos activos."
        );
    }

    static void ListLoansClosed()
    {
        Console.WriteLine(
            "Se ha seleccionado listar los prestamos cerrados o devueltos."
        );
    }

    static void ViewLoanDetail(PrestamoService servicioPrestamos)
    {
        Console.WriteLine("\n========== CONSULTAR PRESTAMO ==========");

        Console.Write("ID del prestamo: ");

        if (!int.TryParse(Console.ReadLine(), out int idPrestamo) ||
            idPrestamo <= 0)
        {
            Console.WriteLine("Ingrese un ID valido.");
            return;
        }

        Prestamo? prestamo = servicioPrestamos.BuscarPorId(idPrestamo);

        if (prestamo == null)
        {
            Console.WriteLine("Prestamo no encontrado.");
            return;
        }

        Console.WriteLine("\n========== DETALLE DEL PRESTAMO ==========");
        Console.WriteLine(prestamo.DetalleCompleto());
    }

    static void RegisterReturn(PrestamoService servicioPrestamos)
    {
        Console.WriteLine("\n========== REGISTRAR DEVOLUCION ==========");

        Console.Write("ID del prestamo: ");

        if (!int.TryParse(Console.ReadLine(), out int idPrestamo) ||
            idPrestamo <= 0)
        {
            Console.WriteLine("Ingrese un ID valido.");
            return;
        }

        Prestamo? prestamo = servicioPrestamos.BuscarPorId(idPrestamo);

        if (prestamo == null)
        {
            Console.WriteLine("Prestamo no encontrado.");
            return;
        }

        Console.WriteLine(prestamo.DetalleCompleto());

        if (prestamo.Estado == EstadoPrestamo.Devuelto)
        {
            Console.WriteLine("\nEste prestamo ya fue devuelto.");
            return;
        }

        Console.Write("\n¿Confirma la devolucion? (S/N): ");
        string confirmacion = Console.ReadLine() ?? "";

        if (!confirmacion.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Devolucion cancelada.");
            return;
        }

        try
        {
            if (servicioPrestamos.RegistrarDevolucion(idPrestamo))
                Console.WriteLine("Devolucion registrada correctamente.");
            else
                Console.WriteLine("No se pudo registrar la devolucion.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al registrar la devolucion: {ex.Message}");
        }
    }


    // ==========================================
    // FEATURE: SEARCH AND REPORTS MENU
    // ==========================================

    static void ShowSearchReportsMenu()
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("       BUSQUEDAS Y REPORTES");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Buscar libro");
            Console.WriteLine("2. Buscar usuario");
            Console.WriteLine("3. Reportes");
            Console.WriteLine("0. Volver al menu principal");
            Console.WriteLine("========================================");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    SearchBook();
                    break;

                case 2:
                    SearchUser();
                    break;

                case 3:
                    ShowReportsMenu();
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu principal...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    // BUSQUEDA DE LIBROS

    static void SearchBook()
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========== BUSCAR LIBRO ==========");
            Console.WriteLine("1. Buscar por titulo");
            Console.WriteLine("2. Buscar por autor");
            Console.WriteLine("3. Buscar por ID / ISBN");
            Console.WriteLine("4. Buscar por categoria");
            Console.WriteLine("0. Volver");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    SearchBookByTitle();
                    break;

                case 2:
                    SearchBookByAuthor();
                    break;

                case 3:
                    SearchBookByIdIsbn();
                    break;

                case 4:
                    SearchBookByCategory();
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu de busquedas...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    static void SearchBookByTitle()
    {
        Console.WriteLine(
            "Se ha seleccionado buscar libros por titulo."
        );
    }

    static void SearchBookByAuthor()
    {
        Console.WriteLine(
            "Se ha seleccionado buscar libros por autor."
        );
    }

    static void SearchBookByIdIsbn()
    {
        Console.WriteLine(
            "Se ha seleccionado buscar libros por ID o ISBN."
        );
    }

    static void SearchBookByCategory()
    {
        Console.WriteLine(
            "Se ha seleccionado buscar libros por categoria."
        );
    }

    // BUSQUEDA DE USUARIOS

    static void SearchUser()
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========== BUSCAR USUARIO ==========");
            Console.WriteLine("1. Buscar por nombre");
            Console.WriteLine("2. Buscar por ID / documento");
            Console.WriteLine("0. Volver");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    SearchUserByName();
                    break;

                case 2:
                    SearchUserById();
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu de busquedas...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    static void SearchUserByName()
    {
        Console.WriteLine(
            "Se ha seleccionado buscar usuarios por nombre."
        );
    }

    static void SearchUserById()
    {
        Console.WriteLine(
            "Se ha seleccionado buscar usuarios por ID o documento."
        );
    }

    // REPORTES

    static void ShowReportsMenu()
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========== REPORTES ==========");
            Console.WriteLine("1. Prestamos por usuario");
            Console.WriteLine("2. Prestamos por libro");
            Console.WriteLine("3. Prestamos vencidos");
            Console.WriteLine("4. Resumen general de libros");
            Console.WriteLine("0. Volver");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    ReportByUser();
                    break;

                case 2:
                    ReportByBook();
                    break;

                case 3:
                    ReportOverdue();
                    break;

                case 4:
                    ReportSummary();
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu de busquedas...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    static void ReportByUser()
    {
        Console.WriteLine(
            "Se ha seleccionado el reporte de prestamos por usuario."
        );
    }

    static void ReportByBook()
    {
        Console.WriteLine(
            "Se ha seleccionado el reporte de prestamos por libro."
        );
    }

    static void ReportOverdue()
    {
        Console.WriteLine(
            "Se ha seleccionado el reporte de prestamos vencidos."
        );
    }

    static void ReportSummary()
    {
        Console.WriteLine(
            "Se ha seleccionado el resumen general de libros."
        );

        Console.WriteLine(
            "El resumen contempla total de libros, disponibles y prestados."
        );
    }

    // ==========================================
    // FEATURE: PERSISTENCE MENU
    // ==========================================

    static void ShowPersistenceMenu()
    {
        int opcion;

        do
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             GESTION DE DATOS");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Guardar datos");
            Console.WriteLine("2. Cargar datos");
            Console.WriteLine("3. Reiniciar datos");
            Console.WriteLine("0. Volver al menu principal");
            Console.WriteLine("========================================");

            opcion = ReadOption();

            switch (opcion)
            {
                case 1:
                    SaveData();
                    break;

                case 2:
                    LoadData();
                    break;

                case 3:
                    ConfirmResetData();
                    break;

                case 0:
                    Console.WriteLine("Regresando al menu principal...");
                    break;

                default:
                    ShowInvalidOption();
                    break;
            }

        } while (opcion != 0);
    }

    static void SaveData()
    {
        Console.WriteLine(
            "Se ha seleccionado guardar los datos de la biblioteca."
        );

        Console.WriteLine(
            "La persistencia real no se implementa en esta actividad."
        );
    }

    static void LoadData()
    {
        Console.WriteLine(
            "Se ha seleccionado cargar los datos de la biblioteca."
        );

        Console.WriteLine(
            "La carga real de datos no se implementa en esta actividad."
        );
    }

    static void ConfirmResetData()
    {
        while (true)
        {
            Console.Write(
                "¿Confirma que desea reiniciar los datos? (S/N): "
            );

            string respuesta = (
                Console.ReadLine() ?? string.Empty
            ).Trim();

            if (respuesta.Equals(
                "S", StringComparison.OrdinalIgnoreCase))
            {
                ResetData();
                return;
            }

            if (respuesta.Equals(
                "N", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(
                    "Se ha cancelado el reinicio de datos."
                );

                return;
            }

            Console.WriteLine(
                "Respuesta no valida. Escriba S o N."
            );
        }
    }

    static void ResetData()
    {
        Console.WriteLine(
            "Se ha seleccionado reiniciar los datos de la biblioteca."
        );

        Console.WriteLine(
            "El reinicio real no se implementa en esta actividad."
        );
    }

    // ==========================================
    // FEATURE: EXIT FLOW
    // ==========================================

    static bool ConfirmExitAndSave()
    {
        while (true)
        {
            Console.Write(
                "¿Desea guardar antes de salir? (S/N): "
            );

            string respuesta = (
                Console.ReadLine() ?? string.Empty
            ).Trim();

            if (respuesta.Equals(
                "S", StringComparison.OrdinalIgnoreCase))
            {
                SaveData();

                Console.WriteLine(
                    "Gracias por utilizar el sistema de biblioteca."
                );

                Console.WriteLine("Programa finalizado.");

                return true;
            }

            if (respuesta.Equals(
                "N", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(
                    "Se saldra sin guardar los datos."
                );

                Console.WriteLine(
                    "Gracias por utilizar el sistema de biblioteca."
                );

                Console.WriteLine("Programa finalizado.");

                return true;
            }

            Console.WriteLine(
                "Respuesta no valida. Escriba S o N."
            );
        }
    }

    // ==========================================
    // FUNCIONES AUXILIARES
    // ==========================================

    static int ReadOption()
    {
        Console.Write("Seleccione una opcion: ");

        string entrada = Console.ReadLine() ?? string.Empty;

        if (int.TryParse(entrada, out int opcion))
        {
            return opcion;
        }

        return -1;
    }

    static void ShowInvalidOption()
    {
        Console.WriteLine(
            "Opcion no valida. Intente nuevamente."
        );
    }

    // ==========================================
    // PRUEBAS DE LOS MODELOS DEL DOMINIO
    // ==========================================

    static void MostrarPruebaLibros()
    {
        Libro libro1 = new Libro(
            "ISBN-001",
            "Cien años de soledad",
            "Gabriel García Márquez",
            "Novela",
            1967,
            true
        );

        Libro libro2 = new Libro(
            "ISBN-002",
            "El principito",
            "Antoine de Saint-Exupéry",
            "Literatura",
            1943,
            false
        );

        Console.WriteLine("\n===== PRUEBA DE MODELO LIBRO =====");

        Console.WriteLine("\n--- Resumen de libros ---");
        Console.WriteLine(libro1.ResumenCorto());
        Console.WriteLine(libro2.ResumenCorto());

        Console.WriteLine("\n--- Detalle del primer libro ---");
        Console.WriteLine(libro1.DetalleCompleto());

        Console.WriteLine("\n--- Detalle del segundo libro ---");
        Console.WriteLine(libro2.DetalleCompleto());

        Console.WriteLine("\n--- Disponibilidad ---");
        Console.WriteLine($"Libro 1 disponible: {libro1.Disponible}");
        Console.WriteLine($"Libro 2 disponible: {libro2.Disponible}");

        Console.WriteLine("\n--- Método ToString ---");
        Console.WriteLine(libro1.ToString());
        Console.WriteLine(libro2.ToString());
    }

    static void MostrarPruebaUsuarios()
    {
        Usuario usuario1 = new Usuario(
            "1001001001",
            "Ana López",
            "3001234567",
            "ana@email.com",
            true
        );

        Usuario usuario2 = new Usuario(
            "1002002002",
            "Carlos Pérez",
            "3107654321",
            "carlos@email.com",
            false
        );

        Console.WriteLine("\n===== PRUEBA DE MODELO USUARIO =====");

        Console.WriteLine("\n--- Resumen de usuarios ---");
        Console.WriteLine(usuario1.ResumenCorto());
        Console.WriteLine(usuario2.ResumenCorto());

        Console.WriteLine("\n--- Detalle del primer usuario ---");
        Console.WriteLine(usuario1.DetalleCompleto());

        Console.WriteLine("\n--- Detalle del segundo usuario ---");
        Console.WriteLine(usuario2.DetalleCompleto());

        Console.WriteLine("\n--- Estado de los usuarios ---");
        Console.WriteLine($"Usuario 1 activo: {usuario1.Activo}");
        Console.WriteLine($"Usuario 2 activo: {usuario2.Activo}");

        Console.WriteLine("\n--- Método ToString ---");
        Console.WriteLine(usuario1.ToString());
        Console.WriteLine(usuario2.ToString());
    }

    static void MostrarPruebaPrestamo()
    {
        Prestamo prestamo1 = new Prestamo(
            1,
            "1001001001",
            "ISBN-001",
            DateTime.Today.AddDays(-10),
            DateTime.Today.AddDays(-3),
            null,
            EstadoPrestamo.Vencido
        );

        Console.WriteLine("\n===== PRUEBA DE MODELO PRESTAMO =====");

        Console.WriteLine("\n--- Resumen del préstamo ---");
        Console.WriteLine(prestamo1.ResumenCorto());

        Console.WriteLine("\n--- Detalle completo ---");
        Console.WriteLine(prestamo1.DetalleCompleto());

        Console.WriteLine("\n--- Validación del préstamo ---");
        Console.WriteLine($"Estado: {prestamo1.Estado}");
        Console.WriteLine($"¿Está vencido?: {prestamo1.EstaVencido()}");
        Console.WriteLine($"Días transcurridos: {prestamo1.DiasTranscurridos()}");

        Console.WriteLine("\n--- Método ToString ---");
        Console.WriteLine(prestamo1.ToString());
    }

    // ==========================================
    // PRUEBAS DEL SERVICIO DE LIBROS
    // ==========================================

    static void MostrarPruebaLibroService(LibroService servicioLibros)
    {

        // Registrar libros de prueba.
        AgregarLibroSiNoExiste(servicioLibros, new Libro(
            "ISBN-S001",
            "El principito",
            "Antoine de Saint-Exupéry",
            "Literatura",
            1943,
            true
        ));

        AgregarLibroSiNoExiste(servicioLibros, new Libro(
            "ISBN-S002",
            "Cien años de soledad",
            "Gabriel García Márquez",
            "Novela",
            1967,
            false
        ));

        AgregarLibroSiNoExiste(servicioLibros, new Libro(
            "ISBN-S003",
            "La vorágine",
            "José Eustasio Rivera",
            "Novela",
            1924,
            true
        ));

        AgregarLibroSiNoExiste(servicioLibros, new Libro(
            "ISBN-S004",
            "Don Quijote de la Mancha",
            "Miguel de Cervantes",
            "Novela",
            1605,
            true
        ));

        Console.WriteLine("\n===== PRUEBAS DEL SERVICIO DE LIBROS =====");

        // Obtener todos los libros.
        Console.WriteLine("\n--- Todos los libros ---");

        foreach (Libro libro in servicioLibros.ObtenerTodos())
        {
            Console.WriteLine(libro.ResumenCorto());
        }

        // Buscar por ISBN.
        Console.WriteLine("\n--- Buscar por ISBN: ISBN-S001 ---");

        Libro? encontrado = servicioLibros.BuscarPorIsbn("ISBN-S001");

        Console.WriteLine(
            encontrado?.ResumenCorto() ?? "Libro no encontrado."
        );

        // Buscar por título.
        Console.WriteLine("\n--- Buscar por título: cien ---");

        foreach (Libro libro in servicioLibros.BuscarPorTitulo("cien"))
        {
            Console.WriteLine(libro.ResumenCorto());
        }

        // Buscar por autor.
        Console.WriteLine("\n--- Buscar por autor: Gabriel ---");

        foreach (Libro libro in servicioLibros.BuscarPorAutor("Gabriel"))
        {
            Console.WriteLine(libro.ResumenCorto());
        }

        // Ordenar por título.
        Console.WriteLine("\n--- Libros ordenados por título ---");

        foreach (Libro libro in servicioLibros.OrdenarPorTitulo())
        {
            Console.WriteLine(libro.Titulo);
        }

        // Ordenar por año.
        Console.WriteLine("\n--- Libros ordenados por año ---");

        foreach (Libro libro in servicioLibros.OrdenarPorAnio())
        {
            Console.WriteLine($"{libro.Anio} - {libro.Titulo}");
        }

        // Eliminar por ISBN.
        Console.WriteLine("\n--- Eliminar libro ISBN-S004 ---");

        bool eliminado = servicioLibros.EliminarLibro("ISBN-S004");

        Console.WriteLine(
            eliminado
                ? "Libro eliminado correctamente."
                : "No se encontró el libro."
        );

        Console.WriteLine(
            $"Total de libros después de eliminar: {servicioLibros.ObtenerTodos().Count}"
        );
        Console.WriteLine("\n--- ESTADISTICAS DE LIBROS ---");

        Console.WriteLine(
            $"Total de libros: {servicioLibros.ObtenerTotalLibros()}");

        Console.WriteLine(
            $"Libros disponibles: {servicioLibros.ContarLibrosDisponibles()}");

        Console.WriteLine(
            $"Libros prestados: {servicioLibros.ContarLibrosPrestados()}");
        // ==========================================
        // PRUEBAS DE CASOS NEGATIVOS
        // ==========================================

        Console.WriteLine("\n--- Pruebas de casos negativos ---");

        // Intentar agregar un libro con ISBN duplicado.
        Console.WriteLine("\nIntentar agregar un libro duplicado:");

        try
        {
            AgregarLibroSiNoExiste(servicioLibros, new Libro(
                "ISBN-S001",
                "Libro duplicado",
                "Autor de prueba",
                "Literatura",
                2020,
                true
            ));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error controlado: {ex.Message}");
        }

        // Buscar un libro que no existe.
        Console.WriteLine("\nBuscar un ISBN inexistente:");

        Libro? libroInexistente = servicioLibros.BuscarPorIsbn("ISBN-999");

        Console.WriteLine(
            libroInexistente == null
                ? "Libro no encontrado. Prueba correcta."
                : libroInexistente.ResumenCorto()
        );

        // Intentar eliminar un libro inexistente.
        Console.WriteLine("\nEliminar un ISBN inexistente:");

        bool eliminacionInexistente =
            servicioLibros.EliminarLibro("ISBN-999");

        Console.WriteLine(
            eliminacionInexistente
                ? "Libro eliminado."
                : "No se encontró el libro. Prueba correcta."
        );
    }

    static void MostrarPruebaPrestamoService()
    {
        PrestamoService servicioPrestamos = new PrestamoService(
    new PrestamoRepository(new Database())
);

        DateTime hoy = DateTime.Today;

        // Préstamo activo
        Prestamo prestamo1 = new Prestamo(
            1, "1001001001", "ISBN-S001",
            hoy.AddDays(-2), hoy.AddDays(5)
        );

        // Préstamo vencido
        Prestamo prestamo2 = new Prestamo(
            2, "1002002002", "ISBN-S002",
            hoy.AddDays(-10), hoy.AddDays(-5)
        );

        // Préstamo devuelto
        Prestamo prestamo3 = new Prestamo(
            3, "1003003003", "ISBN-S003",
            hoy.AddDays(-20), hoy.AddDays(-6),
            hoy.AddDays(-12), EstadoPrestamo.Devuelto
        );

        servicioPrestamos.AgregarPrestamo(prestamo1);
        servicioPrestamos.AgregarPrestamo(prestamo2);
        servicioPrestamos.AgregarPrestamo(prestamo3);

        Console.WriteLine("\n===== PRUEBAS DEL SERVICIO DE PRESTAMOS =====");

        // Obtener todos
        Console.WriteLine("\n--- Todos los prestamos ---");

        foreach (Prestamo prestamo in servicioPrestamos.ObtenerTodos())
        {
            Console.WriteLine(prestamo.ResumenCorto());
        }

        // Buscar por ID
        Console.WriteLine("\n--- Buscar prestamo por ID: 2 ---");

        Prestamo? encontrado = servicioPrestamos.BuscarPorId(2);

        Console.WriteLine(encontrado != null
            ? encontrado.DetalleCompleto()
            : "Prestamo no encontrado.");

        // Buscar por estado
        Console.WriteLine("\n--- Prestamos devueltos ---");

        foreach (Prestamo prestamo in servicioPrestamos.BuscarPorEstado(
            EstadoPrestamo.Devuelto))
        {
            Console.WriteLine(prestamo.ResumenCorto());
        }

        // Ordenar por fecha limite
        Console.WriteLine("\n--- Prestamos ordenados por fecha limite ---");

        foreach (Prestamo prestamo in servicioPrestamos.OrdenarPorFechaLimite())
        {
            Console.WriteLine(
                $"{prestamo.IdPrestamo} - {prestamo.FechaLimite:dd/MM/yyyy}"
            );
        }

        // KPIs
        Console.WriteLine("\n--- ESTADISTICAS DE PRESTAMOS ---");

        Console.WriteLine(
            $"Total de prestamos: {servicioPrestamos.ObtenerTotalPrestamos()}");

        Console.WriteLine(
            $"Prestamos activos: {servicioPrestamos.ContarPrestamosActivos()}");

        Console.WriteLine(
            $"Prestamos vencidos: {servicioPrestamos.ContarPrestamosVencidos()}");

        Console.WriteLine(
            $"Prestamos devueltos: {servicioPrestamos.ContarPrestamosDevueltos()}");

        Console.WriteLine(
            $"Promedio de dias: {servicioPrestamos.ObtenerPromedioDiasPrestamo():F2}");

        // Eliminar
        Console.WriteLine("\n--- Eliminar prestamo con ID 3 ---");

        bool eliminado = servicioPrestamos.EliminarPrestamo(3);

        Console.WriteLine(eliminado
            ? "Prestamo eliminado correctamente."
            : "No se encontro el prestamo.");

        Console.WriteLine(
            $"Total despues de eliminar: {servicioPrestamos.ObtenerTotalPrestamos()}");
        // ==========================================
        // PRUEBAS DE CASOS NEGATIVOS
        // ==========================================

        Console.WriteLine("\n--- Pruebas de casos negativos ---");

        // Intentar registrar un préstamo duplicado.
        Console.WriteLine("\nIntentar agregar un préstamo duplicado:");

        Prestamo? prestamoExistente = servicioPrestamos.BuscarPorId(1);

        if (prestamoExistente != null)
        {
            try
            {
                servicioPrestamos.AgregarPrestamo(prestamoExistente);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error controlado: {ex.Message}");
            }
        }

        // Buscar un préstamo inexistente.
        Console.WriteLine("\nBuscar un préstamo con ID inexistente:");

        Prestamo? prestamoInexistente =
            servicioPrestamos.BuscarPorId(999);

        Console.WriteLine(
            prestamoInexistente == null
                ? "Préstamo no encontrado. Prueba correcta."
                : prestamoInexistente.ResumenCorto()
        );

        // Intentar eliminar un préstamo inexistente.
        Console.WriteLine("\nEliminar un préstamo con ID inexistente:");

        bool eliminacionInexistente =
            servicioPrestamos.EliminarPrestamo(999);

        Console.WriteLine(
            eliminacionInexistente
                ? "Préstamo eliminado."
                : "No se encontró el préstamo. Prueba correcta."
        );
    }
    static void MostrarComparacionArrayList()
    {
        Console.WriteLine("\n===== COMPARACION ARRAY VS LIST =====");

        // ARRAY: tiene un tamaño fijo.
        string[] librosArray = new string[2];

        librosArray[0] = "El principito";
        librosArray[1] = "La voragine";

        Console.WriteLine("\n--- Array ---");

        foreach (string libro in librosArray)
        {
            Console.WriteLine(libro);
        }

        Console.WriteLine($"Cantidad de elementos: {librosArray.Length}");

        // LIST: permite agregar y eliminar elementos dinamicamente.
        List<string> librosList = new List<string>();

        librosList.Add("El principito");
        librosList.Add("La voragine");
        librosList.Add("Cien años de soledad");

        Console.WriteLine("\n--- List ---");

        foreach (string libro in librosList)
        {
            Console.WriteLine(libro);
        }

        Console.WriteLine($"Cantidad de elementos: {librosList.Count}");

        // Comparación.
        Console.WriteLine("\n--- Diferencias ---");
        Console.WriteLine("Array: tiene un tamaño fijo.");
        Console.WriteLine("List: permite agregar y eliminar elementos.");

    }


}