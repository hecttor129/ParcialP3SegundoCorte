using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ENTITY;

namespace DAL
{
    public class ProductoRepository : BaseRepository<Producto>
    {
        public ProductoRepository(string nombreArchivo) : base(nombreArchivo)
        {
        }

        public override IList<Producto> Consultar()
        {
            try
            {
                if (!File.Exists(ruta)) return new List<Producto>();

                StreamReader lector = new StreamReader(ruta);
                List<Producto> lista = new List<Producto>();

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
                return new List<Producto>();
            }
        }

        private Producto Mappear(string linea)
        {
            Producto producto = new Producto();
            var aux = linea.Split(';');

            if (aux.Length >= 8)
            {
                producto.IdProducto = aux[0];
                producto.Nombre = aux[1];
                producto.Descripcion = aux[2];
                if (decimal.TryParse(aux[3], out decimal precio)) producto.Precio = precio;
                if (int.TryParse(aux[4], out int stock)) producto.Stock = stock;
                if (int.TryParse(aux[5], out int stockMin)) producto.StockMinimo = stockMin;
                producto.IdCategoria = aux[6];
                producto.IdProveedor = aux[7];
            }

            return producto;
        }

        public override Producto ObtenerPorId(string id)
        {
            return Consultar().FirstOrDefault(x => x.IdProducto == id);
        }

        public bool Eliminar(string id)
        {
            try
            {
                IList<Producto> lista = Consultar();
                List<Producto> listaActualizada = new List<Producto>();
                bool eliminado = false;

                foreach (var item in lista)
                {
                    if (item.IdProducto != id)
                    {
                        listaActualizada.Add(item);
                    }
                    else
                    {
                        eliminado = true;
                    }
                }

                if (eliminado)
                {
                    StreamWriter escritor = new StreamWriter(ruta, false);
                    foreach (var item in listaActualizada)
                    {
                        escritor.WriteLine(item.ToString());
                    }
                    escritor.Close();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Actualizar(Producto entidad)
        {
            try
            {
                List<Producto> lista = Consultar().ToList();
                bool encontrado = false;

                for (int i = 0; i < lista.Count; i++)
                {
                    if (lista[i].IdProducto == entidad.IdProducto)
                    {
                        lista[i] = entidad;
                        encontrado = true;
                        break;
                    }
                }

                if (encontrado)
                {
                    StreamWriter escritor = new StreamWriter(ruta, false);
                    foreach (var item in lista)
                    {
                        escritor.WriteLine(item.ToString());
                    }
                    escritor.Close();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
