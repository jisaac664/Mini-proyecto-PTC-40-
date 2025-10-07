using Modelo.Conexion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Entidades
{
    public class Citas
    {
        private int id;
        private string citas;

        public int Id { get => id; set => id = value; }
        public string Citas1 { get => citas; set => citas = value; }

        public static DataTable CargarCitas()
        {
            try
            {
                SqlConnection con = ConexionDB.Conectar();
                string comando = "SELECT *FROM Citas;";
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
        public bool InsertarCitas()
        {
            SqlConnection conexion = ConexionDB.Conectar();
            string consultaQueryInsert = "INSERT INTO Citas (Citas) VALUES(@Citas);";
            SqlCommand insertar = new SqlCommand(consultaQueryInsert, conexion);
            insertar.Parameters.AddWithValue("@Citas", Citas1);
            if (insertar.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool EliminarCitas(int id)
        {
            try
            {
                SqlConnection conexion = ConexionDB.Conectar();
                string ConsultaDelete = "DELETE FROM Citas WHERE idCitass = @id";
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
    }
}
