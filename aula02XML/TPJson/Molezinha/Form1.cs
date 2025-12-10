using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace Molezinha
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.tabLivroTableAdapter.Fill(this.bDLivrosDataSet.TabLivro);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string json = JsonConvert.SerializeObject(bDLivrosDataSet);
                File.WriteAllText("teste.json", json);
                MessageBox.Show("Arquivo JSON salvo com sucesso!", "Sucesso");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar o arquivo JSON:\n" + ex.Message, "Erro");
            }
        }
    }
}
