using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;

namespace LoginBiblioteca.BD
{
    public static class Conexao
    {
        public static SqlConnection Conn = new SqlConnection(
            "Data Source = SNCTP04LABMA13\\SQLEXPRESS;" +
            "integrated security = SSPI;" +
            "initial catalog = Biblioteca");

        public static SqlCommand cmd = new SqlCommand();

        public static void Conectar()
        {
            cmd.Connection = Conn;
            Conn.Open();
        }

        public static void Desconectar()
        {
            Conn.Close();
        }
    }
}

