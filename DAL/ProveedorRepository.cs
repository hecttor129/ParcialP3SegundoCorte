using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ENTITY;

namespace DAL
{
    public class ProveedorRepository : BaseRepository<Proveedor>
    {
        public ProveedorRepository(string nombreArchivo) : base(nombreArchivo)
        {
        }

        public override IList<Proveedor> Consultar()
        {
            try
            {
                if (!File.Exists(ruta)) return new List<Proveedor>();

                StreamReader lector = new StreamReader(ruta);
                List<Proveedor> lista = new List<Proveedor>();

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
                return new List<Proveedor>();
            }
        }

        private Proveedor Mappear(string linea)
        {
            Proveedor proveedor = new Proveedor();
            var aux = linea.Split(';');

            if (aux.Length >= 5)
            {
                proveedor.IdProveedor = aux[0];
                proveedor.Nombre = aux[1];
                proveedor.Contacto = aux[2];
                proveedor.Telefono = aux[3];
                proveedor.Email = aux[4];
            }

            return proveedor;
        }

        public override Proveedor ObtenerPorId(string id)
        {
            return Consultar().FirstOrDefault(x => x.IdProveedor == id);
        }

        public bool Eliminar(string id)
        {
            try
            {
                IList<Proveedor> lista = Consultar();
                List<Proveedor> listaActualizada = new List<Proveedor>();
                bool eliminado = false;

                foreach (var item in lista)
                {
                    if (item.IdProveedor != id)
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

        public bool Actualizar(Proveedor entidad)
        {
            try
            {
                List<Proveedor> lista = Consultar().ToList();
                bool encontrado = false;

                for (int i = 0; i < lista.Count; i++)
                {
                    if (lista[i].IdProveedor == entidad.IdProveedor)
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
