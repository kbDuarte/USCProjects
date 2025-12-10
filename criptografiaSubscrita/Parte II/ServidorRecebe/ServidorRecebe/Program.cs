using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

class ServidorRecebe
{
    static void Main()
    {
        Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        IPEndPoint ep = new IPEndPoint(IPAddress.Any, 9060);

        try
        {
            s.Bind(ep);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro no bind: " + ex.Message);
            return;
        }

        Console.WriteLine("Servidor pronto na porta 9060...");

        byte[] buffer = new byte[65535];
        EndPoint remoto = new IPEndPoint(IPAddress.Any, 0);

        int bytesRecebidos = s.ReceiveFrom(buffer, ref remoto);
        string mensagem = Encoding.UTF8.GetString(buffer, 0, bytesRecebidos);
        Console.WriteLine($"Recebido de {remoto}: {mensagem}");

        // Separar nome do arquivo e conteúdo usando o separador "||"
        string[] partes = mensagem.Split(new string[] { "||" }, StringSplitOptions.None);
        if (partes.Length != 2)
        {
            Console.WriteLine("Formato de mensagem inválido!");
            return;
        }

        string nomeArquivo = partes[0];
        string conteudo = partes[1];

        // Criar/Salvar o arquivo com o nome recebido
        using (FileStream outfile = new FileStream(nomeArquivo,
                                                   FileMode.Create,
                                                   FileAccess.Write))
        {
            byte[] dados = Encoding.UTF8.GetBytes(conteudo);
            outfile.Write(dados, 0, dados.Length);
        }

        Console.WriteLine($"Arquivo '{nomeArquivo}' salvo com sucesso!");
    }
}
