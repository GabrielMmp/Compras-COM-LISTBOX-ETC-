using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Compras
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void LTBPRODUTO_SelectedIndexChanged(object sender, EventArgs e)
        {
            TXTPRODUTO.Text = LTBPRODUTO.SelectedItem.ToString();
        }

        private void CBBPRECO_SelectedIndexChanged(object sender, EventArgs e)
        {
            TXTPRECO.Text = CBBPRECO.SelectedItem.ToString();
        }

        private void BTNCALCULAR_Click(object sender, EventArgs e)
        {
            TXTTOTAL.Text=Convert.ToString(Convert.ToDecimal(TXTQUANT.Text)*Convert.ToDecimal(TXTPRECO.Text));
        }

        private void BTNVISCAR_Click(object sender, EventArgs e)
        {
            if (LTBCARRINHO.Visible == false)
            {
                LTBCARRINHO.Visible = true;
            }
            else
            {
                LTBCARRINHO.Visible = false;
            }
        }

        private void BTNLIMPAR_Click(object sender, EventArgs e)
        {
            TXTPRECO.Text = "0";
            TXTPRODUTO.Text = "0";
            TXTQUANT.Text = "0";
            TXTTOTAL.Clear();
        }

        private void BTNSAIR_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BTNENV_Click(object sender, EventArgs e)
        {
            String FRASE;
            FRASE = "PRODUTO " + TXTPRODUTO.Text + " PREÇO " + TXTPRECO.Text + "  " + TXTQUANT.Text + " R$ " + TXTTOTAL.Text;

            LTBCARRINHO.Items.Add(FRASE);
        }
    }
}
