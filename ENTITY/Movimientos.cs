using System;

namespace ENTITY
{
    public class Movimiento
    {
        public string IdMovimiento { get; set; }
        public string IdProducto { get; set; }
        public string Tipo { get; set; } // Entrada o Salida
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }

        public override string ToString()
        {
            return $"{IdMovimiento};{IdProducto};{Tipo};{Cantidad};{Fecha.ToString("o")};{Descripcion}";
        }
    }
}
