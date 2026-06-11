using ProgramacaoDoZero.Common;
using ProgramacaoDoZero.Entities;
using ProgramacaoDoZero.Models;
using ProgramacaoDoZero.Repositories;

namespace ProgramacaoDoZero.Services
{
    public class UsuarioService
    {
        private string _connectionString;

        public UsuarioService(string connectionString) { 
            
            _connectionString = connectionString;
        }
        public LoginResult Login(string email, string senha)
        {
            LoginResult result = new LoginResult();
            Usuario usuarioExistente = new UsuarioRepository(_connectionString).ObterUsuarioPorEmail(email);

           
            if(usuarioExistente != null)
            {
                //usuario existe

                if(usuarioExistente.Senha == senha)
                {
                    result.sucesso = true;
                    result.mensagem = "logado com sucesso!";
                    result.usuarioGuid = usuarioExistente.UsuarioGuid;
                }
                else
                {
                    //senha invalida
                    result.sucesso = false;
                    result.mensagem = "Usuario ou senha invalidos";
                }

            }
            else
            {
                result.sucesso = false;
                result.mensagem = "Usuario ou senha invalidos";
            }

                return result;
        }

        public CadastroResult Cadastro(string nome,
            string sobrenome,
            string telefone,
            string email,
            string genero,
            string senha)
        {

            CadastroResult result = new CadastroResult();

            UsuarioRepository usuarioRepository=new UsuarioRepository(_connectionString);
            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario != null)
            {
                result.sucesso = false;
                result.mensagem = "Usuario já existe no sistema";
            }
            else
            {
                usuario = new Usuario();
                
                usuario.Nome = nome;
                usuario.Sobrenome = sobrenome;
                usuario.Telefone = telefone;
                usuario.Email = email;
                usuario.Genero = genero;
                usuario.Senha = senha;
                usuario.UsuarioGuid = Guid.NewGuid();

               var affectedRows =  usuarioRepository.Inserir(usuario);

                if (affectedRows > 0)
                {
                    result.sucesso =true;
                    result.usuarioGuid = usuario.UsuarioGuid;

                }
                else
                {
                    result.sucesso = false;
                    result.mensagem = "Erro ao inserir usuário !";
                }
            }

                return result;
        }

        public EsqueceuSenhaResult EsqueceuSenha(string email)
        {
            EsqueceuSenhaResult result = new EsqueceuSenhaResult();
            UsuarioRepository usuarioRepository = new UsuarioRepository(_connectionString);
            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if(usuario == null)
            {
                //Usuário não existe
                result.sucesso = false;
                result.mensagem = "Usuário não existe";
            }
            else
            {
                EmailSender emailSender = new EmailSender();
                string corpo = "sua senha e " + usuario.Senha;
                emailSender.EnviarEmail("recuperação senha", corpo, "leandro.celini@teltelecom.com.br");
                result.sucesso = true;
            }
                return result;
        }

        public Usuario ObterUsuario(Guid usuarioGuid)
        {
          

            var usuario = new UsuarioRepository(_connectionString).ObterUsuario(usuarioGuid);

            return usuario;
        }
    }
}
