namespace ProgramacaoDoZero.Models
{
    public class Veiculo
    {
        public string Cor { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Placa { get; set; }
        public int TanqueCombustivel { get; set; }

        public Veiculo()
        {
            TanqueCombustivel = 40;
        }

        public virtual void Acelerar(int x)
        {
            InjetarCombustível(1);
        }

        private void InjetarCombustível(int qtdCombustivel)
        {
            TanqueCombustivel -= qtdCombustivel;
        }

        public void Frear()
        {

        }
    }
}
