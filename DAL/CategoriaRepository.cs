using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ENTITY;

namespace DAL
{
    public class CategoriaRepository : BaseRepository<Categoria>
    {
        public CategoriaRepository(string nombreArchivo) : base(nombreArchivo)
        {
        }

        public override IList<Categoria> Consultar()
        {
            try
            {
                if (!File.Exists(ruta)) return new List<Categoria>();

                StreamReader lector = new StreamReader(ruta);
                List<Categoria> lista = new List<Categoria>();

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
                return new List<Categoria>();
            }
        }

        private Categoria Mappear(string linea)
        {
            Categoria categoria = new Categoria();
            var aux = linea.Split(';');
            
            if (aux.Length >= 3)
            {
                categoria.IdCategoria = aux[0];
                categoria.NombreCategoria = aux[1];
                categoria.Descripcion = aux[2];
            }

            return categoria;
        }

        public override Categoria ObtenerPorId(string id)
        {
            return Consultar().FirstOrDefault(x => x.IdCategoria == id);
        }

        public bool Eliminar(string id)
        {
            try
            {
                IList<Categoria> lista = Consultar();
                List<Categoria> listaActualizada = new List<Categoria>();
                bool eliminado = false;

                foreach (var item in lista)
                {
                    if (item.IdCategoria != id)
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

        public bool Actualizar(Categoria entidad)
        {
            try
            {
                List<Categoria> lista = Consultar().ToList();
                bool encontrado = false;

                for (int i = 0; i < lista.Count; i++)
                {
                    if (lista[i].IdCategoria == entidad.IdCategoria)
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
