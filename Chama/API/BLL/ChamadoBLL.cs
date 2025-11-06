using chama.API.DAL;
using chama.API.ML.Chamado;
using System;
using System.Collections.Generic;

namespace chama.API.BLL
{
    public class ChamadoBLL
    {
        public static List<Chamado> ListarChamados()
        {
            try
            {
                return ChamadoDAL.GetChamados();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os chamados na camada de negócios.", ex);
            }
        }

        public static Chamado GetChamadoById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do chamado deve ser maior que zero.");

            try
            {
                var chamado = ChamadoDAL.GetChamadoById(id);

                if (chamado == null)
                    throw new Exception("Chamado não encontrado.");

                return chamado;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar chamado na camada de negócios.", ex);
            }
        }

        public static void CriarChamado(string descricao, int numero_chamado, DateTime data_abertura, string status, int id_usuario, int id_categoria)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("A descrição do chamado é obrigatória.");

            if (numero_chamado <= 0)
                throw new ArgumentException("O número do chamado deve ser maior que zero.");

            try
            {
                ChamadoDAL.CreateChamado(descricao, numero_chamado, data_abertura, status, id_usuario, id_categoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar chamado na camada de negócios.", ex);
            }
        }

        public static void AtualizarChamado(int id_chamado, string descricao, int numero_chamado, DateTime data_abertura, string status, int id_usuario, int id_categoria)
        {
            if (id_chamado <= 0)
                throw new ArgumentException("O ID do chamado deve ser maior que zero.");

            try
            {
                ChamadoDAL.UpdateChamado(id_chamado, descricao, numero_chamado, data_abertura, status, id_usuario, id_categoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar chamado na camada de negócios.", ex);
            }
        }

        public static void DeletarChamado(int id_chamado)
        {
            if (id_chamado <= 0)
                throw new ArgumentException("O ID do chamado deve ser maior que zero.");

            try
            {
                ChamadoDAL.DeleteChamado(id_chamado);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar chamado na camada de negócios.", ex);
            }
        }
    }
}
