using Modelo.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Entidades
{
    public class Paciente2
    {
        private int id;
        private string Medicos;
        private string Citas;
        private string Especialidades;

        public int Id { get => id; set => id = value; }
        public string Medicos1 { get => Medicos; set => Medicos = value; }
        public string Citas1 { get => Citas; set => Citas = value; }
        public string Especialidades1 { get => Especialidades; set => Especialidades = value; }

        public static DataTable CargarPaciente2()
        {
            try
            {
                SqlConnection con = ConexionDB.Conectar();
                string comando = "SELECT *FROM Pacientes;";
                SqlDataAdapter ad = new SqlDataAdapter(comando, con);
                DataTable dt = new DataTable();
                ad.Fill(dt);
                return dt;
            }
            catch
            {
                return null;
            }           
        }
        public bool InsertarPaciente2()
        {
            SqlConnection conexion = ConexionDB.Conectar();
            string consultaQueryInsert = "INSERT INTO Pacientes (Medicos, Citas, Especialidades) VALUES(@Medicos, @Citas, @Especialidades);";
            SqlCommand insertar = new SqlCommand(consultaQueryInsert, conexion);
            insertar.Parameters.AddWithValue("@Medicos", Medicos);
            insertar.Parameters.AddWithValue("@Citas", Citas);
            insertar.Parameters.AddWithValue("@Especialidades", Especialidades);
            if (insertar.ExecuteNonQuery() >0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool EliminarPaciente2(int id)
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string ConsultaDelete = "DELETE FROM Pacientes WHERE idPacientes = @id";
                SqlCommand delete = new SqlCommand(ConsultaDelete, conexion);
                delete.Parameters.AddWithValue("@id", id);
                delete.ExecuteNonQuery();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool ActualizarPaciente2()
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string ConsultaUpdate = "UPDATE Pacientes set Medicos=@Medicos, Citas=@Citas, Especialidades=@Especialidades where idPacientes=@id";
                SqlCommand update = new SqlCommand(ConsultaUpdate, conexion);
                update.Parameters.AddWithValue("@Medicos", Medicos1);
                update.Parameters.AddWithValue("@Citas", Citas1);
                update.Parameters.AddWithValue("@Especialidades", Especialidades1);
                update.Parameters.AddWithValue("@id", id);
                return true;
            }
            catch (Exception)
            {
                return false;
            }     
        }
    }
}
