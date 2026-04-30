using _Dominio;
using _Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _Aplicacao
{
    public class ListaFazerAplicacao
    {
        private readonly ListaFazerRepositorio repositorio;
        public ListaFazerAplicacao(ListaFazerRepositorio repo)
        {
            repositorio = repo;
        }

        public List<ListaFazerDominio> AtividadeRecuperar(string nmatividade, string dcatividade, string snatividade)
        {
            return repositorio.AtividadeRecuperar(nmatividade, dcatividade, snatividade);
        }
        public StatusProcessamento AtividadeIncluir(ListaFazerDominio atividade)
        {
            return repositorio.AtividadeIncluir(atividade);
        }
    }
}
