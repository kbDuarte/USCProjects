using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Arduino
{
    public partial class ArduinoIHM : Form
    {
        public ArduinoIHM()
        {
            InitializeComponent();
        }

        private void tratarBotoes(object sender, EventArgs e)
        {
            Button generico = (Button)sender;

            if (generico.Text == "Ligar")
            {
                generico.Text = "Desligar";
                ArduinoBLL.ligaDispositivo(generico.Tag.ToString());
                textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
            }
            else
            {
                generico.Text = "Ligar";
                ArduinoBLL.desligaDispositivo(generico.Tag.ToString());
                textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ArduinoBLL.setDisplay(0);
            textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
            button1.Text = "Ligar";
            button2.Text = "Ligar";
            button3.Text = "Ligar";
            button4.Text = "Ligar";
            button5.Text = "Ligar";
            button6.Text = "Ligar";
            button7.Text = "Ligar";
            button8.Text = "Ligar";
        }


        private async void button10_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 5; i++)
            {
                // liga tudo
                ArduinoBLL.setDisplay(255);
                textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
                AtualizaBotoes("Desligar");
                await Task.Delay(2000); 

                // desliga
                ArduinoBLL.setDisplay(0);
                textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
                AtualizaBotoes("Ligar");
                await Task.Delay(2000);
            }
        }
        private async void button11_Click(object sender, EventArgs e)
        {
            ArduinoBLL.setDisplay(0); 
            textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
            AtualizaBotoes("Ligar");

            for (int i = 0; i < 8; i++)
            {
                ArduinoBLL.ligaDispositivo((i + 1).ToString());
                textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
                AtualizaBotaoIndividual(i + 1, "Desligar");
                await Task.Delay(2000); 
            }
        }

        private void AtualizaBotoes(string texto)
        {
            button1.Text = texto;
            button2.Text = texto;
            button3.Text = texto;
            button4.Text = texto;
            button5.Text = texto;
            button6.Text = texto;
            button7.Text = texto;
            button8.Text = texto;
        }

        private void AtualizaBotaoIndividual(int num, string texto)
        {
            switch (num)
            {
                case 1: button1.Text = texto; 
                    break;
                case 2: button2.Text = texto; 
                    break;
                case 3: button3.Text = texto; 
                    break;
                case 4: button4.Text = texto; 
                    break;
                case 5: button5.Text = texto; 
                    break;
                case 6: button6.Text = texto; 
                    break;
                case 7: button7.Text = texto; 
                    break;
                case 8: button8.Text = texto; 
                    break;
            }
        }
    }
}
