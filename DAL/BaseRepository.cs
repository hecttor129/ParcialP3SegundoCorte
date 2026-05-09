using System;
using System.Collections.Generic;
using System.IO;

namespace DAL
{
    public abstract class BaseRepository<T>
    {
        protected string ruta;

        protected BaseRepository(string nombreArchivo)
        {
            this.ruta = nombreArchivo;
        }

        public string Guardar(T entidad)
        {
            StreamWriter sw = new StreamWriter(ruta, true);
            sw.WriteLine(entidad.ToString());
            sw.Close();
            return $"Se guardó los datos de la entidad {typeof(T).Name}";
        }

        public abstract IList<T> Consultar();
        public abstract T ObtenerPorId(string id);
    }
}
