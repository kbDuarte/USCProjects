using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

class ClienteEnvia
{
    static void Main()
    {
        string msg = "";
        string nomeArquivo = "testeJSON.json";
        FileStream infile;
        int tam;
        char x;

        // Abrindo arquivo
        infile = new System.IO.FileStream(nomeArquivo,
                                           System.IO.FileMode.Open,
                                           System.IO.FileAccess.Read);

        // Lendo conteúdo
        tam = (int)infile.Length;
        for (int i = 0; i < tam; ++i)
        {
            x = (char)infile.ReadByte();
            msg += x;
        }
        infile.Close();

        // Concatenando o nome do arquivo + separador + conteúdo
        string mensagemCompleta = nomeArquivo + "||" + msg;

        // Envio via UDP
        Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        IPEndPoint destino = new IPEndPoint(IPAddress.Loopback, 9060);

        byte[] dados = Encoding.UTF8.GetBytes(mensagemCompleta);
        s.SendTo(dados, destino);
        Console.WriteLine("Mensagem enviada!");
        s.Close();
    }
}
