namespace SerialEnvia
{
    class SerialEnviaBLL
    {
        public static void GravarAmostra(int amostra)
        {
            SerialEnviaDAL.InserirAmostra(amostra);
        }
    }
}
