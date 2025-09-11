using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqProject
{
    internal class MediumTask
    {
        public static void Run()
        {
            // 5 задача Сгруппируй города по первой букве.
            List<string> cities = new List<string> { "Moscow", "Madrid", "Berlin", "Boston", "Munich" };
            var resultCitis = cities.GroupBy(city => city[0]).ToList();
            foreach (var group in resultCitis)
            {
                Console.WriteLine(group.Key);
                foreach (var city in group)
                    Console.WriteLine(city);
            }
            Console.WriteLine("--");
            // 6 задача Найди максимальное, минимальное и среднее значение с помощью LINQ.
            int[] Numbers = { 3, 7, 2, 9, 4 };
            var resultNumbers = (Max: Numbers.Max(n => n), Min: Numbers.Min(n => n), Average: Numbers.Average(n => n));
            Console.WriteLine(resultNumbers.Min);
            Console.WriteLine(resultNumbers.Average);
            Console.WriteLine(resultNumbers.Max);
            Console.WriteLine("--");
            // 7 задача Объедини их так, чтобы получить список студентов с их оценками.
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "Tom" },
                new Student { Id = 2, Name = "Anna" },
                new Student { Id = 3, Name = "John" }
            };

            var grades = new List<Grade>
            {
                new Grade { StudentId = 1, GradeValue = "A" },
                new Grade { StudentId = 2, GradeValue = "B" },
                new Grade { StudentId = 3, GradeValue = "C" }
            };

            var employes = students.Join(grades, student => student.Id, grade => grade.StudentId, (student, grade) => new
            {
                StudentName = student.Name,
                GraidName = grade.GradeValue
            });
            foreach (var student in employes)
            {
                Console.WriteLine($"  {student.StudentName} -  {student.GraidName}");
            }
            Console.WriteLine("--");
            // 8 задача Получи коллекцию только уникальных чисел.
            int[] numbers = { 1, 2, 2, 3, 4, 4, 5 };
            IEnumerable<int> resultOfNumbers = numbers.Distinct();
            foreach (var uniqueNum in resultOfNumbers)
            {
                Console.WriteLine(uniqueNum);
            }
            Console.WriteLine("--");
        }
    }

    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    internal class Grade
    {
        public int StudentId { get; set; }
        public string GradeValue { get; set; }
    }
}
