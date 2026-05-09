using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ENTITY;

namespace DAL
{
    public class MovimientoRepository : BaseRepository<Movimiento>
    {
        public MovimientoRepository(string nombreArchivo) : base(nombreArchivo)
        {
        }

        public override IList<Movimiento> Consultar()
        {
            try
            {
                if (!File.Exists(ruta)) return new List<Movimiento>();

                StreamReader lector = new StreamReader(ruta);
                List<Movimiento> lista = new List<Movimiento>();

                while (!lector.EndOfStream)
                {
                    string linea = lector.ReadLine();
                    if (!string.IsNullOrWhiteSpace(linea))
                    {
                        lista.Add(Mappear(linea));
                    }
                }
                lector.Close();

                return lista;
            }
            catch (Exception)
            {
                return new List<Movimiento>();
            }
        }

        private Movimiento Mappear(string linea)
        {
            Movimiento movimiento = new Movimiento();
            var aux = linea.Split(';');

            if (aux.Length >= 6)
            {
                movimiento.IdMovimiento = aux[0];
                movimiento.IdProducto = aux[1];
                movimiento.Tipo = aux[2];
                if (int.TryParse(aux[3], out int cantidad)) movimiento.Cantidad = cantidad;
                if (DateTime.TryParse(aux[4], out DateTime fecha)) movimiento.Fecha = fecha;
                movimiento.Descripcion = aux[5];
            }

            return movimiento;
        }

        public override Movimiento ObtenerPorId(string id)
        {
            return Consultar().FirstOrDefault(x => x.IdMovimiento == id);
        }
    }
}
