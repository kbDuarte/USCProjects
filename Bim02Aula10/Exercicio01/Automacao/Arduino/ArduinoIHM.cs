using System;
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
            string dispositivo = generico.Tag.ToString();

            try
            {
                if (generico.Text == "Ligar")
                {
                    generico.Text = "Desligar";
                    ArduinoBLL.ligaDispositivo(dispositivo);
                }
                else
                {
                    generico.Text = "Ligar";
                    ArduinoBLL.desligaDispositivo(dispositivo);
                }

                textBox1.Text = ArduinoBLL.mostraBits(ArduinoBLL.getDisplay());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao processar botão: " + ex.Message);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                ArduinoBLL.desligaTodos();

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
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao desligar todos: " + ex.Message);
            }
        }

        private void ArduinoIHM_Load(object sender, EventArgs e)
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
    }
}
