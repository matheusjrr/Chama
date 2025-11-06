using chama.API.DAL;
using chama.API.ML.Designacao_tecnico;
using System;
using System.Collections.Generic;

namespace chama.API.BLL
{
    public class Designacao_tecnicoBLL
    {
        public static List<Designacao_tecnico> ListarDesignacoes()
        {
            try
            {
                return Designacao_tecnicoDAL.GetDesignacoes();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar as designações na camada de negócios.", ex);
            }
        }

        public static Designacao_tecnico GetDesignacaoById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID da designação deve ser maior que zero.");

            try
            {
                var designacao = Designacao_tecnicoDAL.GetDesignacaoById(id);

                if (designacao == null)
                    throw new Exception("Designação não encontrada.");

                return designacao;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar designação na camada de negócios.", ex);
            }
        }

        public static void CriarDesignacao(int id_chamado, int id_tecnico, DateTime data_designacao, string observacao, string status_atendimento)
        {
            if (id_chamado <= 0)
                throw new ArgumentException("O ID do chamado deve ser maior que zero.");

            if (id_tecnico <= 0)
                throw new ArgumentException("O ID do técnico deve ser maior que zero.");

            if (string.IsNullOrWhiteSpace(status_atendimento))
                throw new ArgumentException("O status do atendimento é obrigatório.");

            try
            {
                Designacao_tecnicoDAL.CreateDesignacao(id_chamado, id_tecnico, data_designacao, observacao, status_atendimento);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar designação na camada de negócios.", ex);
            }
        }

        public static void AtualizarDesignacao(int id_designacao, int id_chamado, int id_tecnico, DateTime data_designacao, string observacao, string status_atendimento)
        {
            if (id_designacao <= 0)
                throw new ArgumentException("O ID da designação deve ser maior que zero.");

            try
            {
                Designacao_tecnicoDAL.UpdateDesignacao(id_designacao, id_chamado, id_tecnico, data_designacao, observacao, status_atendimento);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar designação na camada de negócios.", ex);
            }
        }

        public static void DeletarDesignacao(int id_designacao)
        {
            if (id_designacao <= 0)
                throw new ArgumentException("O ID da designação deve ser maior que zero.");

            try
            {
                Designacao_tecnicoDAL.DeleteDesignacao(id_designacao);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar designação na camada de negócios.", ex);
            }
        }
    }
}
