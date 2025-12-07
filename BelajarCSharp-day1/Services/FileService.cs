using BelajarCSharp.Models;
using System.Text.Json;

namespace BelajarCSharp.Services;

public class FileService
{
    public void SaveToFile(string path, List<Product> products)
    {
        var json = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, json);
    }

    public List<Product> LoadFromFile(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File tidak ditemukan. Membuat file baru...");
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, "[]");
                return new List<Product>();
            }

            var json = File.ReadAllText(path);

            // Jika file kosong atau isinya tidak valid JSON
            if (string.IsNullOrWhiteSpace(json) || json.Trim() == "")
            {
                Console.WriteLine("File kosong. Menginisialisasi dengan array kosong...");
                File.WriteAllText(path, "[]");
                return new List<Product>();
            }

            return JsonSerializer.Deserialize<List<Product>>(json)!;
        }
        catch
        {
            // Jika JSON rusak/corrupt → reset
            Console.WriteLine("File JSON rusak. Reset ke array kosong...");
            File.WriteAllText(path, "[]");
            return new List<Product>();
        }
    }
}
