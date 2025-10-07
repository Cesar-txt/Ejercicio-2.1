using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Listas
{
    public partial class Form1 : Form
    {
        ListaSimple lista = new ListaSimple();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDato.Text, out int dato))
            {
                lista.InsertarInicio(dato);
                txtDato.Clear();
                txtDato.Focus();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDato.Text, out int dato))
            {
                lista.InsertarFinal(dato);
                txtDato.Clear();
                txtDato.Focus();
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            lstElementos.Items.Clear();
            var elementos = lista.ObtenerElementos();
            foreach (var item in elementos)
            {
                lstElementos.Items.Add(item);
            }
        }
    }
}
