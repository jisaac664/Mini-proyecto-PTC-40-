using Modelo.Conexion;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Modelo.Entidades
{
    public class Usuario
    {
        private int id;
        private string nombre;
        private string email;
        private string clave;
        
        
        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Email { get => email; set => email = value; }
        public string Clave { get => clave; set => clave = value; }
        
        public bool RegistrarUsuario()
        { 
            try
            {
                SqlConnection conn = ConexionDB.Conectar();
                string queryhas = "INSERT INTO Usuarios (Nombre, Email,clave) VALUES (@Nombre, @Email, @clave)";
                SqlCommand insertar = new SqlCommand(queryhas, conn);
                insertar.Parameters.AddWithValue("@Nombre", nombre);
                insertar.Parameters.AddWithValue("@Email", email);
                insertar.Parameters.AddWithValue("@clave", clave);
                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
