using BelajarCSharp.Models;
using BelajarCSharp.Services;
using BelajarCSharp.Utils;

var productService = new ProductService();
var fileService = new FileService();
var apiClient = new ApiClient();

const string filePath = "Data/produk.json";

// Load data existing
var products = fileService.LoadFromFile(filePath);

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Manajemen Inventori ===");
    Console.WriteLine("1. Tambah Produk");
    Console.WriteLine("2. Lihat Semua Produk");
    Console.WriteLine("3. Cari Produk");
    Console.WriteLine("4. Simpan ke File");
    Console.WriteLine("5. Load dari File");
    Console.WriteLine("6. Ambil Data API");
    Console.WriteLine("0. Keluar");
    Console.Write("Pilihan: ");
    
    var pilihan = Console.ReadLine();
    Console.WriteLine();

    switch (pilihan)
    {
        case "1":
            Console.Write("Nama: ");
            var name = Console.ReadLine();

            Console.Write("Harga: ");
            var price = int.Parse(Console.ReadLine()!);

            products = productService.AddProduct(products, name!, price);
            Console.WriteLine("Produk berhasil ditambahkan!");
            break;

        case "2":
            productService.DisplayProducts(products);
            break;

        case "3":
            Console.Write("Masukkan nama produk: ");
            var keyword = Console.ReadLine();
            productService.SearchProduct(products, keyword!);
            break;

        case "4":
            fileService.SaveToFile(filePath, products);
            Console.WriteLine("Data disimpan!");
            break;

        case "5":
            products = fileService.LoadFromFile(filePath);
            Console.WriteLine("Data berhasil di-load!");
            break;

        case "6":
            await apiClient.GetPublicApiData();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Pilihan tidak valid.");
            break;
    }

    Console.WriteLine("\nTekan Enter untuk melanjutkan...");
    Console.ReadLine();
}
