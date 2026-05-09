using System;
using System.Collections.ObjectModel;
using DAL;
using ENTITY;

namespace BLL
{
    public class CategoriaService : ICrudEscritura<Categoria>, ICrudLectura<Categoria>
    {
        private readonly CategoriaRepository categoriaRepository;

        public CategoriaService()
        {
            categoriaRepository = new CategoriaRepository(Config.ARC_CATEGORIAS);
        }

        public string Guardar(Categoria entidad)
        {
            if (string.IsNullOrWhiteSpace(entidad.IdCategoria)) return "El ID de categoría es obligatorio.";
            if (string.IsNullOrWhiteSpace(entidad.NombreCategoria)) return "El nombre de categoría es obligatorio.";
            if (ObtenerPorId(entidad.IdCategoria) != null) return "El ID de categoría ya existe.";

            return categoriaRepository.Guardar(entidad);
        }

        public ReadOnlyCollection<Categoria> Consultar()
        {
            var lista = categoriaRepository.Consultar();
            return new ReadOnlyCollection<Categoria>(lista);
        }

        public Categoria ObtenerPorId(string id)
        {
            return categoriaRepository.ObtenerPorId(id);
        }

        public bool Actualizar(Categoria entidad)
        {
            if (string.IsNullOrWhiteSpace(entidad.NombreCategoria)) throw new Exception("El nombre de categoría es obligatorio.");
            return categoriaRepository.Actualizar(entidad);
        }

        public bool Eliminar(Categoria entidad)
        {
            return categoriaRepository.Eliminar(entidad.IdCategoria);
        }
    }
}
