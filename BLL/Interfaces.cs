using System;
using System.Collections.ObjectModel;

namespace BLL
{
    public interface ICrudEscritura<T>
    {
        string Guardar(T entidad);
        bool Actualizar(T entidad);
        bool Eliminar(T entidad);
    }

    public interface ICrudLectura<T>
    {
        ReadOnlyCollection<T> Consultar();
        T ObtenerPorId(string id);
    }
}
