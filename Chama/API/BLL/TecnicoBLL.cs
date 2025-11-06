using chama.API.DAL;
using chama.API.ML.Tecnico;
using System;
using System.Collections.Generic;

namespace chama.API.BLL
{
    public class TecnicoBLL
    {
        public static List<Tecnico> ListarTecnicos()
        {
            try
            {
                return TecnicoDAL.GetTecnicos();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os técnicos na camada de negócios.", ex);
            }
        }

        public static Tecnico GetTecnicoById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do técnico deve ser maior que zero.");

            try
            {
                var tecnico = TecnicoDAL.GetTecnicoById(id);

                if (tecnico == null)
                    throw new Exception("Técnico não encontrado.");

                return tecnico;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar técnico na camada de negócios.", ex);
            }
        }

        public static void CriarTecnico(string nome_tecnico, string funcional, string senha, int id_setor)
        {
            if (string.IsNullOrWhiteSpace(nome_tecnico))
                throw new ArgumentException("O nome do técnico é obrigatório.");

            if (string.IsNullOrWhiteSpace(funcional))
                throw new ArgumentException("O funcional do técnico é obrigatório.");

            if (string.IsNullOrWhiteSpace(senha))
                throw new ArgumentException("A senha do técnico é obrigatória.");

            try
            {
                TecnicoDAL.CreateTecnico(nome_tecnico, funcional, senha, id_setor);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar técnico na camada de negócios.", ex);
            }
        }

        public static void AtualizarTecnico(int id_tecnico, string nome_tecnico, string funcional, string senha, int id_setor)
        {
            if (id_tecnico <= 0)
                throw new ArgumentException("O ID do técnico deve ser maior que zero.");

            try
            {
                TecnicoDAL.UpdateTecnico(id_tecnico, nome_tecnico, funcional, senha, id_setor);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar técnico na camada de negócios.", ex);
            }
        }

        public static void DeletarTecnico(int id_tecnico)
        {
            if (id_tecnico <= 0)
                throw new ArgumentException("O ID do técnico deve ser maior que zero.");

            try
            {
                TecnicoDAL.DeleteTecnico(id_tecnico);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar técnico na camada de negócios.", ex);
            }
        }
    }
}