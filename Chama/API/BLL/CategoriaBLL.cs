using chama.API.DAL;
using chama.API.ML.Categoria;
using System;
using System.Collections.Generic;

namespace chama.API.BLL
{
    public class CategoriaBLL
    {
        public static List<Categoria> ListarCategorias()
        {
            try
            {
                return CategoriaDAL.GetCategorias();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar as categorias na camada de negócios.", ex);
            }
        }

        public static Categoria GetCategoriaById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID da categoria deve ser maior que zero.");

            try
            {
                var categoria = CategoriaDAL.GetCategoriaById(id);

                if (categoria == null)
                    throw new Exception("Categoria não encontrada.");

                return categoria;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar categoria na camada de negócios.", ex);
            }
        }

        public static void CriarCategoria(string nome_categoria)
        {
            if (string.IsNullOrWhiteSpace(nome_categoria))
                throw new ArgumentException("O nome da categoria é obrigatório.");

            try
            {
                CategoriaDAL.CreateCategoria(nome_categoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar categoria na camada de negócios.", ex);
            }
        }

        public static void AtualizarCategoria(int id_categoria, string nome_categoria)
        {
            if (id_categoria <= 0)
                throw new ArgumentException("O ID da categoria deve ser maior que zero.");

            try
            {
                CategoriaDAL.UpdateCategoria(id_categoria, nome_categoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar categoria na camada de negócios.", ex);
            }
        }

        public static void DeletarCategoria(int id_categoria)
        {
            if (id_categoria <= 0)
                throw new ArgumentException("O ID da categoria deve ser maior que zero.");

            try
            {
                CategoriaDAL.DeleteCategoria(id_categoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar categoria na camada de negócios.", ex);
            }
        }
    }
}
