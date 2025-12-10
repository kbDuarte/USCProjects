using System;
using System.Data.OleDb;

namespace SerialEnvia
{
    class SerialEnviaDAL
    {
        private static string strCon = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=./BD.mdb";

        public static void InserirAmostra(int amostra)
        {
            try
            {
                using (OleDbConnection conn = new OleDbConnection(strCon))
                {
                    string sql = "INSERT INTO TabAmostras (amostra, data, hora) VALUES (@amostra, @data, @hora)";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@amostra", amostra);
                    cmd.Parameters.AddWithValue("@data", DateTime.Now.ToShortDateString());
                    cmd.Parameters.AddWithValue("@hora", DateTime.Now.ToLongTimeString());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Erro ao inserir amostra: " + ex.Message);
            }
        }
    }
}
