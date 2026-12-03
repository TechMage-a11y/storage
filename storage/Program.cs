using System;
using System.Text;
using storage.Models;
using storage.Repositories;

namespace storage
{
    static class Program
    {
        static void Main()
        {
            var db = new Db("storage.db");
            bool isRunning = true;

            while (isRunning)
            {
                PrintMenu();
                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1":
                        ShowAllProducts(db);
                        break;
                    case "2":
                        ShowSortedProducts(db);
                        break;
                    case "3":
                        ShowByCategory(db);
                        break;
                    case "4":
                        ShowSearchResults(db);
                        break;
                    case "5":
                        ShowCategorySummary(db);
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                        break;
                }
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine("Меню");
            Console.WriteLine("1. Полный список товаров");
            Console.WriteLine("2. Сортировка списка");
            Console.WriteLine("3. Фильтр по категории");
            Console.WriteLine("4. Поиск по названию или бренду");
            Console.WriteLine("5. Сводка по категориям");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
        }

        static void ShowAllProducts(Db db)
        {
            var result = db.GetAllProducts();
            PrintProductsResult(result);
        }

        static void ShowSortedProducts(Db db)
        {
            Console.Write("Поле (1 - Код, 2 - Название, 3 - Бренд, 4 - Категория, 5 - Цена, 6 - Остаток): ");
            string fieldInput = (Console.ReadLine() ?? "").Trim();
            string sortField = fieldInput switch
            {
                "1" => "code",
                "2" => "name",
                "3" => "brand",
                "4" => "category",
                "5" => "price",
                "6" => "quantity",
                _ => ""
            };

            if (string.IsNullOrEmpty(sortField))
            {
                Console.WriteLine("Неверный выбор поля.");
                return;
            }

            Console.Write("Направление (1 - по возрастанию, 2 - по убыванию): ");
            string dirInput = (Console.ReadLine() ?? "").Trim();
            if (dirInput != "1" && dirInput != "2")
            {
                Console.WriteLine("Неверное направление сортировки.");
                return;
            }

            var result = db.GetSortedProducts(sortField, dirInput == "2");
            PrintProductsResult(result);
        }

        static void ShowByCategory(Db db)
        {
            Console.Write("Введите название категории: ");
            string category = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrEmpty(category))
            {
                Console.WriteLine("Категория не может быть пустой.");
                return;
            }

            var result = db.GetByCategory(category);
            PrintProductsResult(result);
        }

        static void ShowSearchResults(Db db)
        {
            Console.Write("Введите подстроку для поиска (название или бренд): ");
            string searchText = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                Console.WriteLine("Поисковый запрос не может быть пустым.");
                return;
            }

            var result = db.SearchProducts(searchText);
            PrintProductsResult(result);
        }

        static void ShowCategorySummary(Db db)
        {
            var result = db.GetCategorySummary();
            PrintSummaryResult(result);
        }

        static void PrintProductsResult(DbResult<ProductRow> result)
        {
            if (!result.IsSuccess)
            {
                Console.WriteLine(result.ErrorMessage);
                return;
            }

            Console.WriteLine("\nКод | Наименование | Бренд | Категория | Цена | Остаток");

            if (result.Data.Count == 0)
            {
                Console.WriteLine("Список пуст");
            }
            else
            {
                foreach (var p in result.Data)
                {
                    Console.WriteLine($"{p.Code} | {p.Name} | {p.Brand} | {p.Category} | {p.Price} | {p.Quantity}");
                }
            }
        }

        static void PrintSummaryResult(DbResult<CatSummary> result)
        {
            if (!result.IsSuccess)
            {
                Console.WriteLine(result.ErrorMessage);
                return;
            }

            Console.WriteLine("\nКатегория | Позиций | Всего шт. | Общая стоимость");

            if (result.Data.Count == 0)
            {
                Console.WriteLine("Список пуст");
            }
            else
            {
                foreach (var s in result.Data)
                {
                    Console.WriteLine($"{s.Category} | {s.ItemsCount} | {s.TotalQuantity} | {s.TotalValue}");
                }
            }
        }
    }
}
