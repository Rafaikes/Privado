using LoginBiblioteca.BD;

internal static class Form1Helpers
{
    public static void SalvarLivro(string titulo, int anopublicacao, string categoria, string autor)
    {
        try
        {
            Conexao.Conectar();

            Conexao.cmd.CommandText =
                "INSERT INTO livro (Titulo, AnoPublicacao, Categoria, Autor) " +
                "VALUES (@titulo, @ano, @categoria, @autor)";

            Conexao.cmd.Parameters.Clear();
            Conexao.cmd.Parameters.AddWithValue("@titulo", titulo);
            Conexao.cmd.Parameters.AddWithValue("@ano", anopublicacao);
            Conexao.cmd.Parameters.AddWithValue("@categoria", categoria);
            Conexao.cmd.Parameters.AddWithValue("@autor", autor);

            Conexao.cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao cadastrar livro: " + ex.Message);
        }
        finally
        {
            Conexao.Desconectar();
        }
    }
}