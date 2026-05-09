using System;
using System.Collections.ObjectModel;
using DAL;
using ENTITY;

namespace BLL
{
    public class ProveedorService : ICrudEscritura<Proveedor>, ICrudLectura<Proveedor>
    {
        private readonly ProveedorRepository proveedorRepository;

        public ProveedorService()
        {
            proveedorRepository = new ProveedorRepository(Config.ARC_PROVEEDORES);
        }

        public string Guardar(Proveedor entidad)
        {
            if (string.IsNullOrWhiteSpace(entidad.IdProveedor)) return "El ID del proveedor es obligatorio.";
            if (string.IsNullOrWhiteSpace(entidad.Nombre)) return "El nombre es obligatorio.";
            if (ObtenerPorId(entidad.IdProveedor) != null) return "El ID del proveedor ya existe.";

            return proveedorRepository.Guardar(entidad);
        }

        public ReadOnlyCollection<Proveedor> Consultar()
        {
            var lista = proveedorRepository.Consultar();
            return new ReadOnlyCollection<Proveedor>(lista);
        }

        public Proveedor ObtenerPorId(string id)
        {
            return proveedorRepository.ObtenerPorId(id);
        }

        public bool Actualizar(Proveedor entidad)
        {
            if (string.IsNullOrWhiteSpace(entidad.Nombre)) throw new Exception("El nombre es obligatorio.");
            return proveedorRepository.Actualizar(entidad);
        }

        public bool Eliminar(Proveedor entidad)
        {
            return proveedorRepository.Eliminar(entidad.IdProveedor);
        }
    }
}
