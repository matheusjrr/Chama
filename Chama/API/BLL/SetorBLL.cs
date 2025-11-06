using chama.API.DAL;
using chama.API.ML.Setor;
using System;
using System.Collections.Generic;

namespace chama.API.BLL
{
    public class SetorBLL
    {
        public static List<Setor> ListarSetores()
        {
            try
            {
                return SetorDAL.GetSetores();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os setores na camada de negócios.", ex);
            }
        }

        public static Setor GetSetorById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do setor deve ser maior que zero.");

            try
            {
                var setor = SetorDAL.GetSetorById(id);

                if (setor == null)
                    throw new Exception("Setor não encontrado.");

                return setor;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar setor na camada de negócios.", ex);
            }
        }

        public static void CriarSetor(string nome_setor)
        {
            if (string.IsNullOrWhiteSpace(nome_setor))
                throw new ArgumentException("O nome do setor é obrigatório.");

            try
            {
                SetorDAL.CreateSetor(nome_setor);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar setor na camada de negócios.", ex);
            }
        }

        public static void AtualizarSetor(int id_setor, string nome_setor)
        {
            if (id_setor <= 0)
                throw new ArgumentException("O ID do setor deve ser maior que zero.");

            try
            {
                SetorDAL.UpdateSetor(id_setor, nome_setor);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar setor na camada de negócios.", ex);
            }
        }

        public static void DeletarSetor(int id_setor)
        {
            if (id_setor <= 0)
                throw new ArgumentException("O ID do setor deve ser maior que zero.");

            try
            {
                SetorDAL.DeleteSetor(id_setor);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar setor na camada de negócios.", ex);
            }
        }
    }
}
