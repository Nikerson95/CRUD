using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _Dominio
{
    public class ListaFazerDominio
    {
        [DisplayName("Nome da Atividade")]
        public string NmAtividade { get; set; }
        [DisplayName("Descrição da Atividade")]
        public string DcAtividade { get; set; }
        [DisplayName("Status da Atividade")]
        public string SNAtividade { get; set; }
    }
}
