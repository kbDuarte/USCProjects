using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Collections;

namespace CabecalhoBMP
{
    class Program
    {
        static int converteBinDec(String _s)
        {
            BitArray original = new BitArray(Encoding.Default.GetBytes(_s));
            String binario = "";

            for (int i = original.Count - 1; i >= 0; i--) binario += Convert.ToInt32(original[i]);
            return Convert.ToInt32(binario,2);
        }
        static void Main(string[] args)
        {
            FileStream infile;
            String cabecarq = "";

            infile = new System.IO.FileStream("imagem.bmp",FileMode.Open,FileAccess.Read);

            for (int i = 0; i < 54; ++i) cabecarq += (char)infile.ReadByte();

            CabecalhoArquivo.tipo = cabecarq.Substring(0, 2);
            CabecalhoArquivo.tamarquivo = converteBinDec(cabecarq.Substring(2, 4));
            CabecalhoArquivo.reservado1 = cabecarq.Substring(6, 2);
            CabecalhoArquivo.reservado2 = cabecarq.Substring(8, 2);
            CabecalhoArquivo.tamcabec = converteBinDec(cabecarq.Substring(10, 4));

            CabecalhoMapaBits.biSize = converteBinDec(cabecarq.Substring(14, 4));
            CabecalhoMapaBits.biWidth = converteBinDec(cabecarq.Substring(18, 4));
            CabecalhoMapaBits.biHeight = converteBinDec(cabecarq.Substring(22, 4));
            CabecalhoMapaBits.biPlanes = (short)converteBinDec(cabecarq.Substring(26, 2));
            CabecalhoMapaBits.biBitCount = (short)converteBinDec(cabecarq.Substring(28, 2));
            CabecalhoMapaBits.biCompress = converteBinDec(cabecarq.Substring(30, 4));
            CabecalhoMapaBits.biSizeImage = converteBinDec(cabecarq.Substring(34, 4));
            CabecalhoMapaBits.biXPelsPerMeter = converteBinDec(cabecarq.Substring(38, 4));
            CabecalhoMapaBits.biYPelsPerMeter = converteBinDec(cabecarq.Substring(42, 4));
            CabecalhoMapaBits.biClrUsed = converteBinDec(cabecarq.Substring(46, 4));
            CabecalhoMapaBits.biClrImportant = converteBinDec(cabecarq.Substring(50, 4));

            Console.WriteLine("Tipo = " + CabecalhoArquivo.tipo);
            Console.WriteLine("Tamanho Arquivo = " + CabecalhoArquivo.tamarquivo + " bytes ou " + (float)CabecalhoArquivo.tamarquivo / 1024 + " KB.");
            Console.WriteLine("Reservado1 = " + CabecalhoArquivo.reservado1);
            Console.WriteLine("Reservado2 = " + CabecalhoArquivo.reservado2);
            Console.WriteLine("Tamanho Cabeçalho = " + CabecalhoArquivo.tamcabec + " bytes.");
            Console.WriteLine("Tamanho da Imagem = " + (CabecalhoArquivo.tamarquivo - CabecalhoArquivo.tamcabec) + " bytes.");

            Console.WriteLine("Parte 2:");

            Console.WriteLine("Tamanho do Cabeçalho: " + CabecalhoMapaBits.biSize + " bytes");
            Console.WriteLine("Largura da Imagem: " + CabecalhoMapaBits.biWidth + " px");
            Console.WriteLine("Altura da Imagem: " + CabecalhoMapaBits.biHeight + " px");
            Console.WriteLine("Planos de Imagem: " + CabecalhoMapaBits.biPlanes);
            Console.WriteLine("Bits por Pixel: " + CabecalhoMapaBits.biBitCount);
            Console.WriteLine("Compressão: " + CabecalhoMapaBits.biCompress);
            Console.WriteLine("Tamanho da Imagem (dados): " + CabecalhoMapaBits.biSizeImage + " bytes");
            Console.WriteLine("Resolução Horizontal: " + CabecalhoMapaBits.biXPelsPerMeter + " px/m");
            Console.WriteLine("Resolução Vertical: " + CabecalhoMapaBits.biYPelsPerMeter + " px/m");
            Console.WriteLine("Cores Usadas: " + CabecalhoMapaBits.biClrUsed);
            Console.WriteLine("Cores Importantes: " + CabecalhoMapaBits.biClrImportant);

            infile.Close();
            Console.ReadKey();
        }
    }
}
