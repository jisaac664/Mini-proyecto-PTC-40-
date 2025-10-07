using Modelo;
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
    public partial class frmPaciente2 : Form
    {
        public frmPaciente2()
        {
            InitializeComponent();
        }

        private void MostrarPacientes()
        {
            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = Paciente2.CargarPaciente2();
        }

        private void btnPacientes_Click(object sender, EventArgs e)
        {
            frmPacientes continuar = new frmPacientes();
            continuar.Show();
            this.Hide();
        }

        private void Paciente2_Load(object sender, EventArgs e)
        {
            MostrarPacientes();
        }

        private void dgvPacientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMedicos.Text = dgvPacientes.CurrentRow.Cells[1].Value.ToString();
            txtCitas.Text = dgvPacientes.CurrentRow.Cells[2].Value.ToString();
            txtEspecialidad.Text = dgvPacientes.CurrentRow.Cells[3].Value.ToString();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Paciente2 p = new Paciente2();
            p.Medicos1 = txtMedicos.Text;
            p.Citas1 = txtCitas.Text;
            p.Especialidades1 = txtEspecialidad.Text;
            p.InsertarPaciente2();
            MostrarPacientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Paciente2 paciente2Eliminar = new Paciente2();
            int id = int.Parse(dgvPacientes.CurrentRow.Cells[0].Value.ToString());
            string registroEliminar = dgvPacientes.CurrentRow.Cells[0].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Quieres eliminar este registro?\n" + registroEliminar, "Advertencia eliminaras un registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                if (paciente2Eliminar.EliminarPaciente2(id) == true)
                {
                    MessageBox.Show("Registro eliminado\n" + registroEliminar, "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarPacientes();
                }
            }
            else
            {
                MessageBox.Show("Registro no eliminado", "seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Paciente2 p = new Paciente2();
            p.Medicos1 = txtMedicos.Text;
            p.Citas1 = txtCitas.Text;
            p.Especialidades1 = txtEspecialidad.Text;
            string registroAactualizar = dgvPacientes.CurrentRow.Cells[0].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Quieres actualizar este registro?\n" + registroAactualizar, "Éxito", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (p.ActualizarPaciente2() == true)
            {
                MessageBox.Show("Paciente actualizado correctamente\n", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MostrarPacientes();          
            }
            else
            {
                MessageBox.Show("Hubo un error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPacientes_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
