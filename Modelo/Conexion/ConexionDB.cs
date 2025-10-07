using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Conexion
{
    public class ConexionDB
    {
        private static string servidor = "DESKTOP-JIFS3AO\\SQLEXPRESS";
        private static string dbData = "Actividad_CRUD";
        public static SqlConnection Conectar()
        {
            string cadena = $"Data Source={servidor};Initial Catalog={dbData};Integrated Security =true";
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}
