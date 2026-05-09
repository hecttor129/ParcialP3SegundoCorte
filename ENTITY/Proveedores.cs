using System;

namespace ENTITY
{
    public class Proveedor
    {
        public string IdProveedor { get; set; }
        public string Nombre { get; set; }
        public string Contacto { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return $"{IdProveedor};{Nombre};{Contacto};{Telefono};{Email}";
        }
    }
}
