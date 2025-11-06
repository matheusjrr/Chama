using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chama.API.ML.Especialidade
{
    public class Especialidade
    {
        public int Id_especialidade { get; set; }

        public string Nome_especialidade { get; set; }

        public Especialidade(int id_especialidade, string nome_especialidade)
        {
            Id_especialidade = id_especialidade;
            Nome_especialidade = nome_especialidade;
        }

        public Especialidade() { }
    }
}
