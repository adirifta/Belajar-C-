using BelajarCSharp.Models;
using System.Linq;

namespace BelajarCSharp.Services;

public class ProductService
{
    public List<Product> AddProduct(List<Product> products, string name, int price)
    {
        products.Add(new Product(name, price));
        return products;
    }

    public void DisplayProducts(List<Product> products)
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Tidak ada produk.");
            return;
        }

        Console.WriteLine("=== Daftar Produk ===");
        foreach (var p in products)
        {
            Console.WriteLine($"{p.Name} - Rp{p.Price}");
        }
    }

    public void SearchProduct(List<Product> products, string keyword)
    {
        var result = products
            .Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (result.Count == 0)
        {
            Console.WriteLine("Produk tidak ditemukan.");
            return;
        }

        Console.WriteLine("=== Hasil Pencarian ===");
        foreach (var p in result)
        {
            Console.WriteLine($"{p.Name} - Rp{p.Price}");
        }
    }
}
