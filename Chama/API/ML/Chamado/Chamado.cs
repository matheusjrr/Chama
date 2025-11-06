using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chama.API.ML.Chamado
{
    public class Chamado
    {
        public int Id_chamado { get; set; }
        public string Descricao { get; set; }
        public int Numero_chamado { get; set; }
        public DateTime Data_abertura { get; set; }
        public string Status { get; set; }
        public int Id_usuario { get; set; }
        public int Id_categoria { get; set; }

        public Chamado(int id_chamado, string descricao, int numero_chamado, DateTime data_abertura, string status, int id_usuario, int id_categoria)
        {
            Id_chamado = id_chamado;
            Descricao = descricao;
            Numero_chamado = numero_chamado;
            Data_abertura = data_abertura;
            Status = status;
            Id_usuario = id_usuario;
            Id_categoria = id_categoria;
        }

        public Chamado() { }
    }
}
