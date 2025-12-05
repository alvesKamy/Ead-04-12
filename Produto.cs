namespace _04_12
{
    public class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public double ValorTotal()
        {
            return Preco * Quantidade;
        }
    }
}
