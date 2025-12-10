using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace ConsoleApplication1
{
    class Program
    {

        static int Fibo(int n)
        {
            if (n == 1 || n == 2)  return 1;
            else return Fibo(n - 1) + Fibo(n - 2);
        }
        static void Main(string[] args)
        {
            FileStream iofile;
            int tam;
            char x;

            iofile = new System.IO.FileStream("teste.txt",
                                               System.IO.FileMode.Open,
                                               System.IO.FileAccess.ReadWrite);

            tam = (int)iofile.Length;
            for (int i = 0; i < tam; ++i)
            {
                x = (char)(iofile.ReadByte()+Fibo(i%10 +1));
                --iofile.Position;
                iofile.WriteByte((byte)x);
            }
            iofile.Close();
        }
    }
}
