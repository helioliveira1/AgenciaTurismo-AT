namespace AgenciaTurismo.Services
{
    public delegate decimal CalculateDelegate(decimal preco);

    public class DescontoService
    {
        public decimal AplicarDesconto10Porcento(decimal preco)
        {
            return preco * 0.90m;
        }
    }
}
