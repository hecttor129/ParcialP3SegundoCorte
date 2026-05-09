using System;
using System.Collections.ObjectModel;
using DAL;
using ENTITY;

namespace BLL
{
    public class ProductoService : ICrudEscritura<Producto>, ICrudLectura<Producto>
    {
        private readonly ProductoRepository productoRepository;

        public ProductoService()
        {
            productoRepository = new ProductoRepository(Config.ARC_PRODUCTOS);
        }

        public string Guardar(Producto entidad)
        {
            if (string.IsNullOrWhiteSpace(entidad.IdProducto)) return "El ID del producto es obligatorio.";
            if (string.IsNullOrWhiteSpace(entidad.Nombre)) return "El nombre es obligatorio.";
            if (entidad.Precio <= 0) return "El precio debe ser mayor a cero.";
            if (entidad.Stock < 0) return "El stock no puede ser negativo.";
            if (entidad.StockMinimo < 0) return "El stock mínimo no puede ser negativo.";
            if (string.IsNullOrWhiteSpace(entidad.IdCategoria)) return "Debe seleccionar una categoría.";
            if (string.IsNullOrWhiteSpace(entidad.IdProveedor)) return "Debe seleccionar un proveedor.";
            if (ObtenerPorId(entidad.IdProducto) != null) return "El ID del producto ya existe.";

            return productoRepository.Guardar(entidad);
        }

        public ReadOnlyCollection<Producto> Consultar()
        {
            var lista = productoRepository.Consultar();
            return new ReadOnlyCollection<Producto>(lista);
        }

        public Producto ObtenerPorId(string id)
        {
            return productoRepository.ObtenerPorId(id);
        }

        public bool Actualizar(Producto entidad)
        {
            if (entidad.Precio <= 0) throw new Exception("El precio debe ser mayor a cero.");
            if (entidad.Stock < 0) throw new Exception("El stock no puede ser negativo.");
            if (entidad.StockMinimo < 0) throw new Exception("El stock mínimo no puede ser negativo.");
            return productoRepository.Actualizar(entidad);
        }

        public bool Eliminar(Producto entidad)
        {
            return productoRepository.Eliminar(entidad.IdProducto);
        }
    }
}
