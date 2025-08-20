using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VerificadorDeClima
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            lblDataAtual.Text = DateTime.Now.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txbTemperatura.Text == "")
            {
                MessageBox.Show("é preciso digitar uma temperatura!", "Erro!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                double temperatura = double.Parse(txbTemperatura.Text);

                if(temperatura <= 15)
                {
                    pibTemperatura.Image = Properties.Resources.frio;
                }
                else if(temperatura < 30)
                {
                    pibTemperatura.Image = Properties.Resources.nublado;
                }
                else if(temperatura >= 30)
                {
                    pibTemperatura.Image = Properties.Resources.quente;
                }
            }

        }
    }
}
