using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkTask
{
    internal class EasyTask
    {
        public static void Run()
        {
            // 1 задача Используя LINQ, выбери только чётные числа.
            int[] numbers = { 1, 2, 3, 4, 5, 6 };
            var number = numbers.Where(n => n % 2 == 0);
            foreach (var num in number)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine("--");
            // 2 задача Найди все слова, длина которых больше 5 символов.
            List<string> words = new List<string> { "apple", "banana", "cherry", "kiwi" };
            var word = words.Where(n => n.Length > 5);
            foreach (var Word in word)
            {
                Console.WriteLine(Word);
            }
            Console.WriteLine("--");
            // 3 задача Отсортируй имена в алфавитном порядке.
            List<string> names = new List<string> { "Tom", "Alice", "Bob", "Diana" };
            var name = names.OrderBy(n => n).ToList();
            foreach (var Names in name)
            {
                Console.WriteLine(Names);
            }
            Console.WriteLine("--");
            // 4 задача Получи новый массив, где каждый элемент возведён в квадрат.
            int[] nums = { 1, 2, 3, 4 };
            IEnumerable<int> squaredNumbers = nums.Select(n => n * n);
            foreach (var num in squaredNumbers)
            {
                Console.WriteLine(num);
            }
            Console.WriteLine("--");
        }
    }
}
