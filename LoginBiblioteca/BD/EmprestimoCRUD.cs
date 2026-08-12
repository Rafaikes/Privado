using LoginBiblioteca.BD;
using System;
using System.Data.SqlClient;

namespace WindowsFormsApp1.BD
{
    public static class EmprestimoCRUD
    {
        public static bool CadastrarEmprestimo(int IdUsuario, int IdLivro, string DataDevolucao, string StatusEmprestimo)
        {
            Conexao.Conectar();
            Conexao.cmd.CommandText =
                $"SELECT COUNT(*) FROM Emprestimo WHERE IdLivro = {IdLivro} AND StatusEmprestimo = 'DISPONÍVEL'";

            int quantidade = (int)Conexao.cmd.ExecuteScalar();
            if (quantidade > 0)
            {
                Conexao.Desconectar();
                return false;
            }

            Conexao.Desconectar();
            Conexao.Conectar();

            Conexao.cmd.CommandText =
       $"INSERT INTO Emprestimo (IdUsuario, IdLivro, DataDevolucao, StatusEmprestimo) VALUES ({IdUsuario}, {IdLivro}, '{DataDevolucao}', '{StatusEmprestimo}')";
            Conexao.cmd.ExecuteNonQuery();
            Conexao.Desconectar();
            return true;
        }
        public static void DevolverLivro(int IdUsuario, int IdLivro, string DataDevolucao, string StatusEmprestimo)
        {
            Conexao.Conectar();


            Conexao.cmd.CommandText =
                  $"update Emprestimo  set StatusEmprestimo = '{StatusEmprestimo}' ";
            Conexao.cmd.ExecuteNonQuery();
            Conexao.Desconectar();
        }
    }
}