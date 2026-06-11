using MySql.Data.MySqlClient;
using ProgramacaoDoZero.Entities;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Security.Cryptography;

namespace ProgramacaoDoZero.Repositories
{
    public class UsuarioRepository
    {
        private string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int Inserir(Usuario usuario)
        {
            var cnn = new MySqlConnection(_connectionString);
            var cmd = new MySqlCommand();
            cmd.Connection = cnn;
            cmd.CommandText = @"INSERT INTO usuario (nome, sobrenome, email, telefone, genero, senha, usuarioGuid) VALUES(@Nome, @Sobrenome, @Email, @Telefone, @Genero , @Senha, @UsuarioGuid)";
            cmd.Parameters.AddWithValue("nome", usuario.Nome);
            cmd.Parameters.AddWithValue("sobrenome", usuario.Sobrenome);
            cmd.Parameters.AddWithValue("email", usuario.Email);
            cmd.Parameters.AddWithValue("telefone", usuario.Telefone);
            cmd.Parameters.AddWithValue("genero", usuario.Genero);
            cmd.Parameters.AddWithValue("senha", usuario.Senha);
            cmd.Parameters.AddWithValue("usuarioGuid", usuario.UsuarioGuid);

            cnn.Open();
            var affectedRows = cmd.ExecuteNonQuery();
            cnn.Close();
            return affectedRows;

        }

        public Usuario ObterUsuarioPorEmail(string email)
        {
            Usuario usuario = null;
            MySqlConnection cnn = new MySqlConnection(_connectionString);
            MySqlCommand cm = new MySqlCommand();
            cm.Connection = cnn;
            cm.CommandText = @"select * from usuario where email = @Email";
            cm.Parameters.AddWithValue("email", email);
            cnn.Open();
            MySqlDataReader reader = cm.ExecuteReader();

            if (reader.Read())
            {
                usuario = new Usuario();
                usuario.Nome = reader["nome"].ToString();
                usuario.Email = reader["email"].ToString();
                usuario.Sobrenome = reader["sobrenome"].ToString();
                usuario.Telefone = reader["telefone"].ToString();
                usuario.Senha = reader["senha"].ToString();
                usuario.Genero = reader["genero"].ToString();
                //usuario.UsuarioGuid = Guid.Parse(reader["UsuarioGuid"].ToString());
                usuario.UsuarioGuid = new Guid(reader["UsuarioGuid"].ToString());
            }

            return usuario;

        }

        public Usuario ObterUsuario(Guid usuarioGuid)
        {
            Usuario usuario = null;
            MySqlConnection cnn = new MySqlConnection(_connectionString);
            MySqlCommand cm = new MySqlCommand();
            cm.Connection = cnn;
            cm.CommandText = @"select * from usuario where usuarioGuid = @UsuarioGuid";
            cm.Parameters.AddWithValue("UsuarioGuid", usuarioGuid);
            cnn.Open();
            MySqlDataReader reader = cm.ExecuteReader();

            if (reader.Read())
            {
                usuario = new Usuario();
                usuario.Nome = reader["nome"].ToString();
                usuario.Email = reader["email"].ToString();
                usuario.Sobrenome = reader["sobrenome"].ToString();
                usuario.Telefone = reader["telefone"].ToString();
                usuario.Senha = reader["senha"].ToString();
                usuario.Genero = reader["genero"].ToString();
                //usuario.UsuarioGuid = Guid.Parse(reader["UsuarioGuid"].ToString());
                usuario.UsuarioGuid = new Guid(reader["UsuarioGuid"].ToString());
            }
            cnn.Close();
            return usuario;

        }
    }
}
