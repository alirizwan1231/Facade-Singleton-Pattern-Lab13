using FacadeSingletonPatternLab13;

Console.WriteLine("===== Singleton Pattern =====");
// Both variables point to the SAME Logger object.
Logger first = Logger.Instance;
Logger second = Logger.Instance;

first.Log("Application started.");
second.Log("User opened the order page.");
Console.WriteLine($"Are both loggers the same object? {ReferenceEquals(first, second)}");

Console.WriteLine();
Console.WriteLine("===== Facade Pattern =====");
// The client only talks to the facade, not to the three services.
OrderFacade shop = new OrderFacade();
shop.PlaceOrder("Wireless Mouse", 2500);

Logger.Instance.Log("Order placed through the facade.");
