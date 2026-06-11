using Microsoft.AspNetCore.Mvc;
using ProgramacaoDoZero.Models;
using ProgramacaoDoZero.Services;


namespace ProgramacaoDoZero.Controllers
{

    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private IConfiguration _configuration;
        public UsuarioController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [Route("login")]
        [HttpPost]
        public LoginResult Login(LoginRequest request)
        {
            LoginResult result = new LoginResult();
            if (request == null)
            {
                result.sucesso = false;
                result.mensagem = "Parâmetro request veio nulo";
            }
            else if (request.Email == "")
            {
                result.sucesso = false;
                result.mensagem = "E-mail obrigatorio";
                return result;
            }
            else if (request.Senha == "")
            {
                result.sucesso = false;
                result.mensagem = "E-mail obrigatorio";

            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");
                UsuarioService usuarioService = new UsuarioService(connectionString);

                result = usuarioService.Login(request.Email, request.Senha);
            }
            return result;
        }

        [Route("cadastro")]
        [HttpPost]
        public CadastroResult Cadastro(CadastroRequest request)
        {

            CadastroResult result = new CadastroResult();
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Nome) ||
                string.IsNullOrWhiteSpace(request.Sobrenome) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Telefone) ||
                string.IsNullOrWhiteSpace(request.Genero) ||
                string.IsNullOrWhiteSpace(request.Senha))
            {
                result.sucesso = false;
                result.mensagem = "Todos campos são obrigatorio";
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");
                UsuarioService usuarioService = new UsuarioService(connectionString);
                result = usuarioService.Cadastro(request.Nome, request.Sobrenome, request.Telefone, request.Email, request.Genero, request.Senha);

            }

            return result;
        }

        [Route("esqueceuSenha")]
        [HttpPost]
        public EsqueceuSenhaResult EsqueceuSenhaResult(EsqueceuSenhaRequest esqueceuSenhaRequest)
        {
            EsqueceuSenhaResult result = new EsqueceuSenhaResult();

            if (string.IsNullOrWhiteSpace(esqueceuSenhaRequest.Email) || esqueceuSenhaRequest == null)
            {
                result.sucesso = false;
                result.mensagem = "campo vazio!";

            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");
                UsuarioService usuarioService = new UsuarioService(connectionString);
                result = usuarioService.EsqueceuSenha(esqueceuSenhaRequest.Email);
                

            }

            return result;

        }
        [Route("obterUsuario")]
        [HttpGet]
        public ObterUsuarioResult ObterUsuario(Guid usuarioGuid)
        {
            ObterUsuarioResult result = new ObterUsuarioResult();

            if (usuarioGuid == null)
            {

                result.mensagem = "usuario vazio";
            }
            else
            {

                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");
                var usuario = new UsuarioService(connectionString).ObterUsuario(usuarioGuid);

                if (usuario == null)
                {
                    result.mensagem = "Usuario não existe";
                }
                else
                {
                    result.sucesso=true;
                    result.nome = usuario.Nome;
                }

            }

            return result;
        }


    }
}
