using System;
using System.Data.OleDb;

namespace Arduino
{
    class arduinoDAL
    {
        private static string strCon = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=./BD.mdb";

        public static void InserirLog(string dispositivo, string operacao)
        {
            using (OleDbConnection conn = new OleDbConnection(strCon))
            {
                string sql = "INSERT INTO TabLog (dispositivo, operacao, data, hora) VALUES (@dispositivo, @operacao, @data, @hora)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@dispositivo", dispositivo);
                cmd.Parameters.AddWithValue("@operacao", operacao);
                cmd.Parameters.AddWithValue("@data", DateTime.Now.ToShortDateString());
                cmd.Parameters.AddWithValue("@hora", DateTime.Now.ToLongTimeString());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
