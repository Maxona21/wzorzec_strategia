using System;

namespace wzorzec_strategia
{
    public interface IDeliveryStrategy
    {
        decimal CalculateCost();
        string GetName();
    }
    public class CourierDelivery : IDeliveryStrategy
    {
        public decimal CalculateCost() => 20m;
        public string GetName() => "Kurier";
    }
    public class ParcelLockerDelivery : IDeliveryStrategy
    {
        public decimal CalculateCost() => 12m;
        public string GetName() => "Paczkomat";
    }
    public class PersonalPickupDelivery : IDeliveryStrategy
    {
        public decimal CalculateCost() => 0m;
        public string GetName() => "Odbiór osobisty";
    }
    public class OnlineStore
    {
        private IDeliveryStrategy _deliveryStrategy;

        public OnlineStore(IDeliveryStrategy deliveryStrategy)
        {
            _deliveryStrategy = deliveryStrategy;
        }
        public void SetDeliveryStrategy(IDeliveryStrategy strategy)
        {
            _deliveryStrategy = strategy;
        }
        public void Checkout()
        {
            Console.WriteLine($"Dostawa: {_deliveryStrategy.GetName()}");
            Console.WriteLine($"Koszt: {_deliveryStrategy.CalculateCost()} zł");
        }
    }

    class Program
    {
        static void Main()
        {
            var store = new OnlineStore(new CourierDelivery());
            Console.WriteLine("=== WYBOR DOSTAWY ===");
            store.Checkout();
            Console.WriteLine("\nKlient zmienia sposób dostawy...");
            store.SetDeliveryStrategy(new ParcelLockerDelivery());
            store.Checkout();

            Console.WriteLine("\nKlient wybiera odbior osobisty...\n");
            store.SetDeliveryStrategy(new PersonalPickupDelivery());
            store.Checkout();
        }
    }
}