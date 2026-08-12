using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginBiblioteca.BD
{
    internal class LivroCruid
    {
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
