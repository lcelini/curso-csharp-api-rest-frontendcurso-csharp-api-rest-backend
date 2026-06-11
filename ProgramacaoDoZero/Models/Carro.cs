namespace ProgramacaoDoZero.Models
{
    public class Carro : Veiculo
    {
        public Carro() : base()
        {

            TanqueCombustivel = 50;
            QuantidadeDeRodas = 4;
        }

        public override void Acelerar(int x)
        {
            base.Acelerar(x);
        }
        
        public int QuantidadeDeRodas { get; set; }


    }
}
