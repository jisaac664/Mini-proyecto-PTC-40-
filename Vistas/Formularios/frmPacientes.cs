using Modelo.Conexion;
using Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Vistas.Formularios
{
    public partial class frmPacientes : Form
    {
        public frmPacientes()
        {
            InitializeComponent();
        }

        private void MostrarCitas()
        {
            dgvCitas.DataSource = null;
            dgvCitas.DataSource = Citas.CargarCitas();
        }

        private void Medico_Load(object sender, EventArgs e)
        {
            MostrarCitas();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmPaciente2 continuar = new frmPaciente2();
            continuar.Show();
            this.Hide();
        }

        private void btnRecepcionista_Click(object sender, EventArgs e)
        {

        }

        private void btnMedicos_Click(object sender, EventArgs e)
        {
           
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {
                        
        }

        private void lbNombre_Click(object sender, EventArgs e)
        {

        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            Citas citasEliminar = new Citas();
            int id = int.Parse(dgvCitas.CurrentRow.Cells[0].Value.ToString());
            string registroEliminar = dgvCitas.CurrentRow.Cells[0].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Quieres eliminar este registro?\n" + registroEliminar, "Advertencia eliminaras un registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                if (citasEliminar.EliminarCitas(id) == true)
                {
                    MessageBox.Show("Registro eliminado\n" + registroEliminar, "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarCitas();
                }
            }
            else
            {
                MessageBox.Show("Registro no eliminado", "seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void dgvcitas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCitas.Text = dgvCitas.CurrentRow.Cells[1].Value.ToString();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Citas p = new Citas();
            p.Citas1 = txtCitas.Text;
            p.InsertarCitas();
            MostrarCitas();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

        }
    }
    
}
