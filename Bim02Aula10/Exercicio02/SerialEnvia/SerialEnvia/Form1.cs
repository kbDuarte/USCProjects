using System;
using System.IO.Ports;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SerialEnvia
{
    public partial class Form1 : Form
    {
        SerialPort porta = new SerialPort();

        public Form1()
        {
            InitializeComponent();

            // Configurar e tentar abrir porta COM5 (ajuste se necessário)
            try
            {
                porta.PortName = "COM5"; // troque conforme necessário
                porta.BaudRate = 9600;
                porta.Open();
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao se conectar à porta " + porta.PortName + " (" + erro.Message + ")");
            }

            // Inicializa o gráfico
            chart1.Series.Clear();
            chart1.Series.Add("Amostras");
            chart1.Series["Amostras"].ChartType = SeriesChartType.Column;
            chart1.ChartAreas[0].AxisY.Maximum = 100;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "Iniciar")
            {
                button1.Text = "Finalizar";
                timer1.Enabled = true;
            }
            else
            {
                button1.Text = "Iniciar";
                timer1.Enabled = false;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random gerador = new Random();
            int amostra = gerador.Next(100);

            listBox1.Items.Add(amostra);

            // Exibe no gráfico
            chart1.Series["Amostras"].Points.AddY(amostra);

            // Envia pela porta serial
            try
            {
                if (porta.IsOpen)
                    porta.WriteLine(amostra.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar dado: " + ex.Message);
            }

            // Grava no banco via BLL
            SerialEnviaBLL.GravarAmostra(amostra);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (porta.IsOpen)
                porta.Close();
        }
    }
}
