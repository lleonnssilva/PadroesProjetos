namespace FactoryMethod_Assinatura.ValueObjects
{
    public class Periodo
    {
        public DateTime DataInicio { get; private set; }
        public DateTime DataFim { get; private set; }

        public Periodo(DateTime inicio, DateTime fim)
        {
            if (fim <= inicio)
                throw new ArgumentException("Data fim deve ser maior que início");

            DataInicio = inicio;
            DataFim = fim;
        }

        public void Renovar(int dias)
        {
            DataInicio = DateTime.Now;
            DataFim = DataInicio.AddDays(dias);
        }
    }
}
