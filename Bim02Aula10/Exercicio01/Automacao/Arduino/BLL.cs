using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Arduino
{
    class ArduinoBLL
    {
        private static int display = 0;

        public static void setDisplay(int _display) { display = _display; }
        public static int getDisplay() { return display; }

        public static string mostraBits(int _x)
        {
            string retorno = "";
            int aux = 128;

            for (int i = 0; i < 8; ++i)
            {
                if ((_x & aux) != 0)
                    retorno += "1";
                else
                    retorno += "0";
                aux = aux >> 1;
            }
            return retorno;
        }

        public static void ligaDispositivo(string _n)
        {
            int aux = 1 << (int.Parse(_n) - 1);
            display = display | aux;

            arduinoDAL.InserirLog("Dispositivo " + _n, "Ligar");
        }

        public static void desligaDispositivo(string _n)
        {
            int aux = 1 << (int.Parse(_n) - 1);
            display = display & ~aux;

            arduinoDAL.InserirLog("Dispositivo " + _n, "Desligar");
        }

        public static void desligaTodos()
        {
            display = 0;
            arduinoDAL.InserirLog("Todos", "Desligar Todos");
        }
    }
}
