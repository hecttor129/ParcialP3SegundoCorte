using System;
using System.Collections.ObjectModel;
using DAL;
using ENTITY;

namespace BLL
{
    public class MovimientoService : ICrudLectura<Movimiento>
    {
        private readonly MovimientoRepository movimientoRepository;
        private readonly ProductoRepository productoRepository;

        public MovimientoService()
        {
            movimientoRepository = new MovimientoRepository(Config.ARC_MOVIMIENTOS);
            productoRepository = new ProductoRepository(Config.ARC_PRODUCTOS);
        }

        public string RegistrarMovimiento(Movimiento entidad)
        {
            if (string.IsNullOrWhiteSpace(entidad.IdMovimiento)) return "El ID del movimiento es obligatorio.";
            if (entidad.Cantidad <= 0) return "La cantidad debe ser mayor a cero.";
            if (ObtenerPorId(entidad.IdMovimiento) != null) return "El ID del movimiento ya existe.";

            var producto = productoRepository.ObtenerPorId(entidad.IdProducto);
            if (producto == null) return "El producto especificado no existe.";

            if (entidad.Tipo.ToUpper() == "SALIDA")
            {
                if (producto.Stock < entidad.Cantidad)
                {
                    return "No hay suficiente stock para realizar la salida.";
                }
                producto.Stock -= entidad.Cantidad;
            }
            else if (entidad.Tipo.ToUpper() == "ENTRADA")
            {
                producto.Stock += entidad.Cantidad;
            }
            else
            {
                return "El tipo de movimiento debe ser ENTRADA o SALIDA.";
            }

            // Actualizar stock del producto
            if (!productoRepository.Actualizar(producto))
            {
                return "Error al actualizar el stock del producto.";
            }

            return movimientoRepository.Guardar(entidad);
        }

        public ReadOnlyCollection<Movimiento> Consultar()
        {
            var lista = movimientoRepository.Consultar();
            return new ReadOnlyCollection<Movimiento>(lista);
        }

        public Movimiento ObtenerPorId(string id)
        {
            return movimientoRepository.ObtenerPorId(id);
        }
    }
}
