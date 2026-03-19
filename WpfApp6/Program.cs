using EfCategoriesWpfApp.Data;
using EfCategoriesWpfApp.Models;
using System;
using System.Linq;

namespace EfCategoriesWpfApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            using var db = new AppDbContext();

            while (true)
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1. Показати всі категорії");
                Console.WriteLine("2. Додати категорію");
                Console.WriteLine("3. Видалити категорію");
                Console.WriteLine("4. Знайти категорію");
                Console.WriteLine("5. Оновити категорію");
                Console.WriteLine("0. Вихід");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var categories = db.Categories.ToList();
                        foreach (var c in categories)
                            Console.WriteLine($"{c.Id}: {c.Name} - {c.Description}");
                        break;

                    case "2":
                        Console.Write("Назва: ");
                        var name = Console.ReadLine();
                        Console.Write("Опис: ");
                        var desc = Console.ReadLine();
                        db.Categories.Add(new Category { Name = name, Description = desc });
                        db.SaveChanges();
                        break;

                    case "3":
                        Console.Write("ID для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out int delId))
                        {
                            var del = db.Categories.Find(delId);
                            if (del != null) { db.Categories.Remove(del); db.SaveChanges(); }
                        }
                        break;

                    case "4":
                        Console.WriteLine("1 - Пошук по ID");
                        Console.WriteLine("2 - Пошук по імені");
                        var searchType = Console.ReadLine();
                        if (searchType == "1")
                        {
                            Console.Write("ID: ");
                            if (int.TryParse(Console.ReadLine(), out int id))
                            {
                                var cat = db.Categories.Find(id);
                                if (cat != null) Console.WriteLine($"{cat.Name} - {cat.Description}");
                            }
                        }
                        else
                        {
                            Console.Write("Name: ");
                            var searchName = Console.ReadLine();
                            var result = db.Categories.Where(c => c.Name.Contains(searchName)).ToList();
                            foreach (var c in result) Console.WriteLine($"{c.Id}: {c.Name}");
                        }
                        break;

                    case "5":
                        Console.Write("ID: ");
                        if (int.TryParse(Console.ReadLine(), out int updId))
                        {
                            var upd = db.Categories.Find(updId);
                            if (upd != null)
                            {
                                Console.Write("Нова назва: ");
                                upd.Name = Console.ReadLine();
                                Console.Write("Новий опис: ");
                                upd.Description = Console.ReadLine();
                                db.SaveChanges();
                            }
                        }
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}