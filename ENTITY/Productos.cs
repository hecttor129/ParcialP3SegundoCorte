using System;

namespace ENTITY
{
    public class Producto
    {
        public string IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public string IdCategoria { get; set; }
        public string IdProveedor { get; set; }

        public override string ToString()
        {
            return $"{IdProducto};{Nombre};{Descripcion};{Precio};{Stock};{StockMinimo};{IdCategoria};{IdProveedor}";
        }
    }
}
