using _Dominio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace _Repositorio
{
    public class ListaFazerRepositorio
    {
        private Contexto contexto;
        public List<ListaFazerDominio> AtividadeRecuperar(string nmatividade, string dcatividade, string snatividade)
        {
            var cmdComando = new SqlCommand("AtividadeRecuperar");
            cmdComando.Parameters.Add(new SqlParameter("@pNmAtividade", SqlDbType.NVarChar)).Value = nmatividade;
            cmdComando.Parameters.Add(new SqlParameter("@pDcAtividade", SqlDbType.NVarChar)).Value = dcatividade;
            cmdComando.Parameters.Add(new SqlParameter("@pSNAtividade", SqlDbType.NVarChar)).Value = snatividade;
            cmdComando.CommandType = System.Data.CommandType.StoredProcedure;
            using (contexto = new Contexto())
            {
                var retornoDataReader = contexto.ExecutarSQLComRetorno(cmdComando);
                var retornoLista = new List<ListaFazerDominio>();
                while (retornoDataReader.Read())
                {
                    var atividade = new ListaFazerDominio
                    {
                        NmAtividade = retornoDataReader["NmAtividade"].ToString(),
                        DcAtividade = retornoDataReader["DcAtividade"].ToString(),
                        SNAtividade = retornoDataReader["SNAtividade"].ToString()
                    };
                    retornoLista.Add(atividade);
                }
                retornoDataReader.Close();
                return retornoLista;
            }
        }

        public StatusProcessamento AtividadeIncluir(ListaFazerDominio atividade)
        {
            var retornoExecucao = new StatusProcessamento();
            var cmdComando = new SqlCommand("AtividadeIncluir");
            cmdComando.Parameters.Add(new SqlParameter("@pNmAtividade", SqlDbType.NVarChar)).Value = atividade.NmAtividade;
            cmdComando.Parameters.Add(new SqlParameter("@pDcAtividade", SqlDbType.NVarChar)).Value = atividade.DcAtividade;
            cmdComando.Parameters.Add(new SqlParameter("@pSNAtividade", SqlDbType.NVarChar)).Value = atividade.SNAtividade;

            cmdComando.Parameters.Add(new SqlParameter("@pCdRetorno", SqlDbType.Int));
            cmdComando.Parameters.Add(new SqlParameter("@pDcRetorno", SqlDbType.NVarChar, 200));
            cmdComando.Parameters["@pCdRetorno"].Direction = ParameterDirection.Output;
            cmdComando.Parameters["@pDcRetorno"].Direction = ParameterDirection.Output;
            cmdComando.CommandType = System.Data.CommandType.StoredProcedure;
            using (contexto = new Contexto())
            {
                retornoExecucao = contexto.ExecutarSQLComOutput(cmdComando);
            }
            return retornoExecucao;
        }
    }
}
