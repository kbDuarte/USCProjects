using System;
using System.Collections;
using System.IO;
using System.Text;

namespace CabecalhoBMP
{
    class Program
    {
        static int converteBinDec(String _s)
        {
            BitArray original = new BitArray(Encoding.Default.GetBytes(_s));
            String binario = "";

            for (int i = original.Count - 1; i >= 0; i--)
                binario += Convert.ToInt32(original[i]);

            return Convert.ToInt32(binario, 2);
        }

        static void Main(string[] args)
        {

            FileStream infile, outfile;
            String buffer = "";
            int tamcabec;
            char anterior, lido;
            int contador = 1;

            infile = new FileStream("imagem.bmp", FileMode.Open, FileAccess.Read);
            outfile = new FileStream("imagem.compac", FileMode.Create, FileAccess.Write);

            infile.Position = 10;
            for (int i = 0; i < 4; ++i) buffer += (char)infile.ReadByte();
            tamcabec = converteBinDec(buffer);

            infile.Position = 0;
            for (int i = 0; i < tamcabec; ++i)
            {
                outfile.WriteByte((byte)infile.ReadByte());
            }

            anterior = (char)infile.ReadByte();
            for (int i = 1; i <= (infile.Length - tamcabec); ++i)
            {
                lido = (char)infile.ReadByte();
                if (lido != anterior || contador == 255)
                {
                    outfile.WriteByte((byte)contador);
                    outfile.WriteByte((byte)anterior);
                    anterior = lido;
                    contador = 1;
                }
                else
                {
                    ++contador;
                }
            }
            infile.Close();
            outfile.Close();




            FileStream infile2, outfile2;
            infile2 = new FileStream("imagem.compac", FileMode.Open, FileAccess.Read);
            outfile2 = new FileStream("imagem_descompactada.bmp", FileMode.Create, FileAccess.Write);

            buffer = "";
            infile2.Position = 10;
            for (int i = 0; i < 4; i++) buffer += (char)infile2.ReadByte();
            tamcabec = converteBinDec(buffer);

            infile2.Position = 0;
            for (int i = 0; i < tamcabec; i++)
            {
                outfile2.WriteByte((byte)infile2.ReadByte());
            }

            int cont;
            int valor;

            while (infile2.Position < infile2.Length)
            {
                cont = infile2.ReadByte();
                valor = infile2.ReadByte();

                if (cont == -1 || valor == -1) break;

                for (int i = 0; i < cont; i++)
                {
                    outfile2.WriteByte((byte)valor);
                }
            }

            infile2.Close();
            outfile2.Close();

            Console.ReadKey();
        }
    }
}
