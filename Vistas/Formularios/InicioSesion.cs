using Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class InicioSesion : Form
    {
        public InicioSesion()
        {
            InitializeComponent();
            txtContraseña.PasswordChar = '.';
        }

        private void InicioSesion_Load(object sender, EventArgs e)
        {
   
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(txtCorreo.Text) || string.IsNullOrEmpty(txtContraseña.Text)))
            {
                string contraseña = txtContraseña.Text;
                string correo = txtCorreo.Text;
               
                if (correo == "William@gmail.com" && contraseña == "2365")
                {
                    frmPacientes continuar = new frmPacientes(); 
                    continuar.Show();              
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Datos incorrectos");
                }
            }
            else
            {
                MessageBox.Show("Obligatorio");
            }
        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
