namespace FacadeSingletonPatternLab13;

// ----- Subsystem classes (the complicated parts) -----

public class InventoryService
{
    public bool CheckStock(string product)
    {
        Console.WriteLine($"Inventory: '{product}' is available in stock.");
        return true;
    }
}

public class PaymentService
{
    public void TakePayment(string product, decimal amount)
    {
        Console.WriteLine($"Payment: Rs. {amount} received for '{product}'.");
    }
}

public class ShippingService
{
    public void ShipOrder(string product)
    {
        Console.WriteLine($"Shipping: '{product}' has been packed and shipped.");
    }
}

// ----- Facade -----
// Facade pattern: one simple class hides many subsystem classes.
// The client calls a single method, PlaceOrder(), and the facade
// does all the steps in the correct order.
public class OrderFacade
{
    private readonly InventoryService _inventory = new();
    private readonly PaymentService _payment = new();
    private readonly ShippingService _shipping = new();

    public void PlaceOrder(string product, decimal amount)
    {
        Console.WriteLine($"--- Placing order for '{product}' ---");
        if (_inventory.CheckStock(product))
        {
            _payment.TakePayment(product, amount);
            _shipping.ShipOrder(product);
            Console.WriteLine("Order completed successfully.");
        }
        else
        {
            Console.WriteLine("Sorry, the product is out of stock.");
        }
    }
}
