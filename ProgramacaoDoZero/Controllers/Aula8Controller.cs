using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class Aula8Controller : ControllerBase
    {
        
        [Route("olaMundo")]
        [HttpGet]
        public string OlaMundo()
        {
            return "Ola Mundo API";
        }

        [Route("OlaMundoPersonalizado")]
        [HttpGet] 
        public string OlaMundoPersonalizado(string nome)
        {
            return "Ola Mundo API - Personalizado "+nome;
        }

        [Route("Somar")]
        [HttpGet]
        public string Somar(int valor1 , int valor2)
        {
            return "Soma:" + (valor1 + valor2);
        }

        [Route("calculadora")]
        [HttpGet]
        public double Calculadora(double valor1, double valor2)
        {
            return valor1 + valor2;
        }

        [Route("media")]
        [HttpGet]
        public double Media(double valor1, double valor2)
        {
            return (valor1 + valor2) / 2;
        }

        [Route("terreno")]
        [HttpGet]
        public string terreno(double largura, double comprimento, double valorMetro)
        {
            return " Ele tem " + largura * comprimento + "M² o Valor total do terreno custa " + (largura * comprimento) * valorMetro;
        }

        [Route("pagamento")]
        [HttpGet]
        public string pagamento(string nome, double valorHoras, double horasTrabalhadas)
        {
            return "Nome: " + nome + " Valor Horas: " + valorHoras + " Horas trabalhadas" + horasTrabalhadas + "Salario do mes " + (valorHoras * horasTrabalhadas);
        }

        [Route("consumo")]
        [HttpGet]
        public string consumo(double distancia, double litros)
        {
            return "Carro faz " + (distancia / litros) + "litros por KM";
        }
    }
}
