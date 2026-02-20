using FactoryMethod_Assinatura.ValueObjects;

namespace FactoryMethod_Assinatura.Entities
{
    public class Assinatura
    {
        public Guid Id { get; private set; }
        public decimal Valor { get; private set; }
        public Periodo Periodo { get; private set; }
        public string Tipo { get; private set; }
        public bool Ativa { get; private set; }

        private Assinatura() { } // Para ORM

        internal Assinatura(decimal valor, Periodo periodo, string tipo)
        {
            if (valor <= 0)
                throw new ArgumentException("Valor da assinatura deve ser maior que zero");

            Id = Guid.NewGuid();
            Valor = valor;
            Periodo = periodo;
            Tipo = tipo;
            Ativa = true;
        }

        // 💼 Método de negócio
        public void Cancelar()
        {
            if (!Ativa)
                throw new InvalidOperationException("Assinatura já está cancelada.");

            Ativa = false;
            Console.WriteLine($"Assinatura {Tipo} cancelada.");
        }

        // 💼 Método de negócio
        public void Renovar(decimal valor)
        {
            if (!Ativa)
                throw new InvalidOperationException("Não é possível renovar uma assinatura cancelada.");

            switch (Tipo)
            {
                case "Mensal":
                    Periodo.Renovar(30);
                    break;
                case "Trimestral":
                    Periodo.Renovar(90);
                    break;
                case "Anual":
                    Periodo.Renovar(365);
                    valor *= 0.9m; // aplica desconto anual
                    break;
            }

            Valor = valor;
            Console.WriteLine($"Assinatura {Tipo} renovada. Novo período: {Periodo.DataInicio.ToShortDateString()} - {Periodo.DataFim.ToShortDateString()}");
        }
    }
}
