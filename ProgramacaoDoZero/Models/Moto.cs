namespace ProgramacaoDoZero.Models
{
    public class Moto : Veiculo
    {
        public int QuantidadeDeRodas { get; set; }

        public Moto() : base()
        {
            TanqueCombustivel = 20;
            QuantidadeDeRodas = 2;
        }

        public override void Acelerar( int x)
        {
            base.Acelerar(x);
        }
    }
}
