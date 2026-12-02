
using System.Collections.Generic;

public interface IUsuarioRepository
{
    void Agregar(Usuario usuario);
    bool Actualizar(Usuario usuario);
    bool Eliminar(string documento);

    Usuario? BuscarPorDocumento(string documento);
    List<Usuario> ObtenerTodos();
    List<Usuario> BuscarPorNombre(string nombre);
    List<Usuario> OrdenarPorNombre();

    int ObtenerTotal();
    int ContarActivos();
    int ContarInactivos();
}
