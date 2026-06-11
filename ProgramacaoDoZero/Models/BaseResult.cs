using ProgramacaoDoZero.Entities;

namespace ProgramacaoDoZero.Models
{
    public class BaseResult
    {
        public string mensagem { get; set; }
        public bool sucesso { get; set; }

        public Guid usuarioGuid { get; set; }

        public string  nome { get; set; }
    }
}
