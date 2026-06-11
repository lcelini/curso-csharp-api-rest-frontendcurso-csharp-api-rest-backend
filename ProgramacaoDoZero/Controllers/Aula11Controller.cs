using Microsoft.AspNetCore.Mvc;
using ProgramacaoDoZero.Models;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula11")]
    [ApiController]
    public class Aula11Controller : ControllerBase
    {
        [HttpGet]
        [Route("obterVeiculo")]
        public Veiculo obterVeiculo()
        {
            Veiculo veiculo = new Veiculo();
            veiculo.Cor = "Prata";
            veiculo.Marca = "Honda";
            veiculo.Modelo = "Civic";
            veiculo.Placa = "CVD3423";
            veiculo.Acelerar(1);
            veiculo.Acelerar(1);
            return veiculo;
        
        }
        [HttpGet]
        [Route("obterCarro")]
        public Carro obterCarro()
        {
            Carro carro = new Carro();
            carro.Cor = "Preto";
            carro.Marca = "GM";
            carro.Modelo = "Onix";
            carro.Placa = "EUR8470";
            carro.Acelerar(3);
            return carro;
        }

        [HttpGet]
        [Route("obterMoto")]
        public Moto obterMoto()
        {
            Moto moto = new Moto();
            moto.Cor = "Verde";
            moto.Marca = "Kawasaki";
            moto.Modelo = "Ninja";
            moto.Placa = "EUR8470";
            moto.Acelerar(2);
            return moto;
        }


    }
}
