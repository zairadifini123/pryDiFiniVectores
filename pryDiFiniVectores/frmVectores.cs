using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryDiFiniVectores
{
    public partial class frmVectores : Form
    {
        public frmVectores()
        {
            InitializeComponent();
        }

        string [] Usuarios = new string [10];
        int i = 0; 
        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (i < 10)
            {
                Usuarios[i] = txtNombreApellido.Text;
                i = i + 1;
                txtNombreApellido.Text = " ";
                Listar();
            }
            else
            {
                MessageBox.Show("No se pueden ingresar más usuarios, límite alcanzado.");
            }

        }

        private void txtNombreApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Clear();
            for (int j = 0; j < i; j++ )
            {
                lstResultados.Items.Add(Usuarios[j]); 
            }
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Clear();
            int j = 0;
            while (j < i)
            {
                lstResultados.Items.Add(Usuarios[j]);
                j++;
            }
        }

        private void Listar ()
        {
            lstResultados.Items.Clear();
            for (int j = 0; j < i; j++)
            {
                lstResultados.Items.Add(Usuarios[j]);
            }
        }

    }
}
