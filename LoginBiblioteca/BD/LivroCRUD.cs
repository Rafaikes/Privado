using LoginBiblioteca.BD;
using System.Data.SqlClient;
using System.Data;
using WindowsFormsApp1.BD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WindowsFormsApp1.BD

{

    public static class LivroCRUD

    {

        public static DataTable CarregarLivros(string filtro)

        {

            try

            {

                Conexao.Conectar();

                Conexao.cmd.CommandText = $@"
                SELECT
                    L.IdLivro,
                    L.Titulo,
                    L.Autor,
                    L.Categoria,
                    L.AnoPublicacao,
                    CASE
                        WHEN E.IdLivro IS NULL THEN 'Disponível'
                        ELSE 'Emprestado'
                    END AS Status
                FROM Livro L
                LEFT JOIN Emprestimo E
                    ON L.IdLivro = E.IdLivro
                    AND E.StatusEmprestimo = 'EMPRESTADO'
                WHERE L.Titulo LIKE '%{filtro}%'or L.Autor LIKE '%{filtro}%' or L.Categoria LIKE '%{filtro}%' "; 

                SqlDataReader dr = Conexao.cmd.ExecuteReader();

                DataTable dt = new DataTable();

                dt.Load(dr);

                dr.Close();

                Conexao.Desconectar();

                return dt;

            }

            catch (Exception)

            {

                try { Conexao.Desconectar(); } catch { }

                return new DataTable();

            }

        }


        public static bool Excluir(int idLivro)

        {

            try

            {

                Conexao.Conectar();

                Conexao.cmd.CommandText = $"DELETE FROM Livro WHERE IdLivro = {idLivro};";

                Conexao.cmd.ExecuteNonQuery();

                Conexao.Desconectar();

                return true;

            }

            catch (Exception)

            {

                try { Conexao.Desconectar(); } catch { }

                return false;

            }

        }

        public static bool Atualizar(int idLivro, string titulo, int ano, string categoria, string autor)

        {

            try

            {

                Conexao.Conectar();

                Conexao.cmd.CommandText = $"UPDATE Livro SET Titulo = '{titulo}', AnoPublicacao = {ano}, " +

                                          $"Categoria = '{categoria}', Autor = '{autor}' WHERE IdLivro = {idLivro};";

                Conexao.cmd.ExecuteNonQuery();

                Conexao.Desconectar();

                return true;

            }

            catch (Exception)

            {

                try { Conexao.Desconectar(); } catch { }

                return false;

            }

        }

        public static void Cadastrar(string titulo, int anopublicacao, string categoria, string autor)

        {

            Conexao.Conectar();

            Conexao.cmd.CommandText =

                "insert into Livro (Titulo, AnoPublicacao, Categoria, Autor)" +

                $"VALUES ('{titulo}', {anopublicacao},'{categoria}', '{autor}')";

            Conexao.cmd.ExecuteNonQuery();

            Conexao.Desconectar();

        }

    }

}

