using System;
using System.Linq;

namespace LinqProject
{
    internal class HardTask
    {
        public static void Run()
        {
            // 9 задача Найди топ-2 сотрудников с самой высокой зарплатой.
            var employees = new[]
            {
                new { Name = "Tom", Salary = 5000 },
                new { Name = "Anna", Salary = 7000 },
                new { Name = "Bob", Salary = 6000 },
                new { Name = "Diana", Salary = 8000 }
            };
            var result = employees.OrderByDescending(x => x.Salary).Take(2);
            foreach (var employee in result)
            {
                Console.WriteLine($"{employee.Name} -- {employee.Salary} ");
            }
            Console.WriteLine("--");
            // 10 задача Посчитай общую сумму заказов для каждого клиента.
            var orders = new[]
            {
                new { Customer = "Tom", Amount = 100 },
                new { Customer = "Tom", Amount = 200 },
                new { Customer = "Anna", Amount = 150 },
                new { Customer = "Bob", Amount = 300 }
            };

            var sum = orders.GroupBy(x => x.Customer).Select(g => new
            {
                Customer = g.Key,
                Amount = g.Sum(x => x.Amount)
            });
            foreach (var order in sum)
            {
                Console.WriteLine($"{order.Customer} -- {order.Amount}");
            }
            Console.WriteLine("--");
            // 11 задача Найди всех студентов, которые изучают "Math".
            var Students = new[]
            {
                new { Name = "Tom", Subjects = new[] { "Math", "Physics" } },
                new { Name = "Anna", Subjects = new[] { "Biology", "Chemistry", "Math" } }
            };

            var mathStudents = Students.Where(s => s.Subjects.Contains("Math")).ToList();
            foreach (var student in mathStudents)
            {
                Console.WriteLine(student.Name);
            }
            Console.WriteLine("--");
            // 12 задача Построй новый список вида: Name, Price, DiscountedPrice (цена со скидкой 10 %).
            var products = new[]
            {
                new { Name = "Laptop", Price = 1000 },
                new { Name = "Phone", Price = 500 },
                new { Name = "Tablet", Price = 700 }
            };
            var resultProduct = products.Select(g => new
            {
                name = g.Name,
                price = g.Price,
                DiscountedPrice = g.Price * 0.9
            });
            foreach (var product in resultProduct)
            {
                Console.WriteLine($"{product.name}, {product.price}, {product.DiscountedPrice}");
            }
        }
    }
}
