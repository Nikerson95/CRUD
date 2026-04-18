using _Dominio;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Net.Http;
using System.Web;

namespace _Repositorio
{
    public class Contexto : IDisposable
    {
        private readonly SqlConnection DBConn;
        public Contexto()
        {
            DBConn = new SqlConnection(ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString);
            DBConn.Open();
        } 
        public SqlCommand ExecutarSQLComOutputGenerico(SqlCommand cmdComando)
        {
            var statusprocessamento = new StatusProcessamento();
            try
            {
                cmdComando.Connection = DBConn;
                cmdComando.ExecuteNonQuery();
                return cmdComando;
            }
            catch (SqlException ex)
            {
                ExceptionUtility(ex);
                return null;
            }
        }
        public StatusProcessamento ExecutarSQLComOutput(SqlCommand cmdComando)
        {
            var statusprocessamento = new StatusProcessamento();
            try
            {
                cmdComando.Connection = DBConn;
                cmdComando.ExecuteNonQuery();
                statusprocessamento.NrTransacao = int.Parse(cmdComando.Parameters["@pNrTransacao"].Value.ToString());
                statusprocessamento.CdRetorno = int.Parse(cmdComando.Parameters["@pCdRetorno"].Value.ToString());
                statusprocessamento.DcRetorno = cmdComando.Parameters["@pDcRetorno"].Value.ToString().Replace("'", "").Replace("\r\n", " ");
                return statusprocessamento;
            }
            catch (SqlException ex)
            {
                ExceptionUtility(ex);
                statusprocessamento.CdRetorno = 0;
                statusprocessamento.DcRetorno = ex.Message.Replace("'", "").Replace("\r\n", " ");
                return statusprocessamento;
            }
        }
        public StatusProcessamento ExecutarSQLComStatusProcessamento(SqlCommand cmdComando)
        {
            var statusprocessamento = new StatusProcessamento();
            try
            {
                cmdComando.Connection = DBConn;
                cmdComando.ExecuteNonQuery();
                statusprocessamento.CdRetorno = int.Parse(cmdComando.Parameters["@pCdRetorno"].Value.ToString());
                statusprocessamento.DcRetorno = cmdComando.Parameters["@pDcRetorno"].Value.ToString().Replace("'", "").Replace("\r\n", " ");
                return statusprocessamento;
            }
            catch (SqlException ex)
            {
                ExceptionUtility(ex);
                statusprocessamento.CdRetorno = 0;
                statusprocessamento.DcRetorno = ex.Message.Replace("'", "").Replace("\r\n", " ");
                return statusprocessamento;
            }
        }
        public SqlDataReader ExecutarSQLComRetorno(SqlCommand cmdComando)
        {
            try
            {
                cmdComando.Connection = DBConn;
                var sqldatareader = cmdComando.ExecuteReader();
                return sqldatareader;
            }
            catch (SqlException ex)
            {
                ExceptionUtility(ex);
                cmdComando = new SqlCommand("Select 1 From sys.objects Where 1 = 2");
                cmdComando.Connection = DBConn;
                var sqldatareader = cmdComando.ExecuteReader();
                return sqldatareader;
            }
        }

        private void ExceptionUtility(SqlException exc)
        {
            string logFile = "~/App_Data/ErrorLog.txt";

            logFile = HttpContext.Current.Server.MapPath(logFile);

            // Open the log file for append and write the log
            StreamWriter sw = new StreamWriter(logFile, true);
            sw.WriteLine("********** {0} DATABASE **********", DateTime.Now);
            if (exc.InnerException != null)
            {
                sw.Write("Inner Exception Type: ");
                sw.WriteLine(exc.InnerException.GetType().ToString());
                sw.Write("Inner Exception: ");
                sw.WriteLine(exc.InnerException.Message);
                sw.Write("Inner Source: ");
                sw.WriteLine(exc.InnerException.Source);
                if (exc.InnerException.StackTrace != null)
                {
                    sw.WriteLine("Inner Stack Trace: ");
                    sw.WriteLine(exc.InnerException.StackTrace);
                }
            }
            sw.Write("Exception Type: ");
            sw.WriteLine(exc.GetType().ToString());
            sw.WriteLine("Exception: " + exc.Message);
            sw.WriteLine("Stack Trace: ");
            if (exc.StackTrace != null)
            {
                sw.WriteLine(exc.StackTrace);
                sw.WriteLine();
            }
            sw.Close();
        }
        public void Dispose()
        {
            if (DBConn.State == System.Data.ConnectionState.Open)
                DBConn.Close();
        }
    }
}