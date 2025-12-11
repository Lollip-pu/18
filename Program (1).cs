//2 задание
class ProductOutOfStockException : Exception
{
    public ProductOutOfStockException(string product, int stock)
        : base($"Товар '{product}' закончился. В наличии: {stock}")
    {
    }
}

class Program
{
    static void Main()
    {
        
        var products = new System.Collections.Generic.Dictionary<string, int>
        {
            {"iPhone", 2},
            {"Samsung", 5},
            {"Xiaomi", 3},
            {"Nokia", 0}
        };

        
        Console.WriteLine("=== ТОВАРЫ В НАЛИЧИИ ===");
        foreach (var item in products)
        {
            Console.WriteLine($"{item.Key}: {item.Value} шт.");
        }
        Console.WriteLine("=======================\n");

        
        Console.Write("Введите название товара: ");
        string product = Console.ReadLine();

        Console.Write("Введите количество: ");
        int quantity = int.Parse(Console.ReadLine());

        try
        {
            
            if (!products.ContainsKey(product))
                throw new Exception($"Товар '{product}' не найден");

           
            if (products[product] < quantity)
                throw new ProductOutOfStockException(product, products[product]);

            
            products[product] -= quantity;
            Console.WriteLine($"\nУспешно! Куплено: {product} x{quantity}");
        }
        catch (ProductOutOfStockException e)
        {
            Console.WriteLine($"\nОшибка: {e.Message}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"\nОшибка: {e.Message}");
        }

        
    }
}