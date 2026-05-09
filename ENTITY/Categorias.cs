using System;

namespace ENTITY
{
    public class Categoria
    {
        public string IdCategoria { get; set; }
        public string NombreCategoria { get; set; }
        public string Descripcion { get; set; }

        public override string ToString()
        {
            return $"{IdCategoria};{NombreCategoria};{Descripcion}";
        }
    }
}
