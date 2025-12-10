using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data;
namespace Prova
{
    class DAL
    {
        private static String strConexao = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=BDFarinha.mdb";
        private static OleDbConnection conn = new OleDbConnection(strConexao);
        private static OleDbCommand strSQL;
        private static OleDbDataReader result;
        private static OleDbDataReader resultVendas;



        public static void conecta()
        {
            try
            {
                conn.Open();
            }
            catch (Exception)
            {
                Erro.setMsg("Problemas ao se conectar ao Banco de Dados");
            }

        }

        public static void desconecta()
        {
            conn.Close();
        }

        public static void consultaClientes()
        {
            string aux = "SELECT cnpj, nome from TabClientes where cnpj='" + Cliente.getCNPJ() + "'";

            strSQL = new OleDbCommand(aux, conn);
            result = strSQL.ExecuteReader();
            Erro.setErro(false);
            if (result.Read())
            {
                Cliente.setNome(result.GetString(1));

            }
            else
                Erro.setMsg("Cliente não cadastrado.");
        }



        public static void populaDR()
        {
            String aux2 = "select * from TabVendasCliente where cnpj='" + Cliente.getCNPJ() + "'";

            strSQL = new OleDbCommand(aux2, conn);
            resultVendas = strSQL.ExecuteReader();
        }

        public static void getVendas()
        {
            Erro.setErro(false);
            if (resultVendas.Read())
            {
                VendaCliente.setData(resultVendas.GetString(2));
                VendaCliente.setToneladas(resultVendas.GetString(3));
                VendaCliente.setValor(resultVendas.GetString(4));
            }
            else
                Erro.setErro(true);
        }


    } 
}
    