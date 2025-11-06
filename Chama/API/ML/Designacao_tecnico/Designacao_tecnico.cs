using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chama.API.ML.Designacao_tecnico
{
    public class Designacao_tecnico
    {
        public int Id_designacao { get; set; }
        public int Id_chamado { get; set; }
        public int Id_tecnico { get; set; }
        public DateTime Data_designacao { get; set; }
        public string Observacao { get; set; }
        public string Status_atendimento { get; set; }

        public Designacao_tecnico(int id_designacao, int id_chamado, int id_tecnico, DateTime data_designacao, string observacao, string status_atendimento)
        {
            Id_designacao = id_designacao;
            Id_chamado = id_chamado;
            Id_tecnico = id_tecnico;
            Data_designacao = data_designacao;
            Observacao = observacao;
            Status_atendimento = status_atendimento;
        }

        public Designacao_tecnico() { }
    }
}
