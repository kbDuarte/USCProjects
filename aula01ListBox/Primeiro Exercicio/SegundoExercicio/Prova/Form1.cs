using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prova
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BLL.conecta();
            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            BLL.desconecta();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int contTon = 0;
            float contValor = 0;

            Cliente.setCNPJ(textBox1.Text);
            BLL.validaCNPJ();
            if (Erro.getErro())
                MessageBox.Show(Erro.getMsg());
            else
            {
                textBox1.Text = Cliente.getCNPJ();
                textBox2.Text = Cliente.getNome();

            }
            chart1.Series[0].Points.Clear();
            BLL.populaDR();
            BLL.getVendas();
            while (!Erro.getErro())
            {

                if(radioButton1.Checked == true)
                {
                    chart1.Series[0].Points.AddXY(VendaCliente.getData(),VendaCliente.getToneladas());
                    contTon+= int.Parse(VendaCliente.getToneladas());
                    textBox4.Text = "Toneladas totais = " + contTon;

                }

                else if(radioButton2.Checked == true)
                {
                    chart1.Series[0].Points.AddXY(VendaCliente.getData(), VendaCliente.getValor());
                    contValor += float.Parse(VendaCliente.getValor());
                    contValor += float.Parse(VendaCliente.getValor());
                    textBox4.Text = "Valor total = " + contValor;

                }
                //listBox1.Items.Add(VendaCliente.getData());
                //listBox2.Items.Add(VendaCliente.getToneladas());
                //listBox3.Items.Add(VendaCliente.getValor());


                BLL.getVendas();
            }


        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
