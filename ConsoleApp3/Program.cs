using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AmraLibrary;

namespace Amra
{
    internal class Program // Имя класса должно быть Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Тестирование функционала библиотеки ===\n");
            LibraryFunctions lib = new LibraryFunctions();
            Console.WriteLine($"1. Название библиотеки: {lib.GetLibraryName()}");
            Console.WriteLine($"2. Текущий главный библиотекарь: {lib.GetChiefLibrarian()}");
            Console.WriteLine("\n3. Список сотрудников:");
            foreach (var staff in lib.GetStaff())
            {
                Console.WriteLine($" - {staff}");
            }
            Console.WriteLine("\n4. Тест добавления сотрудника:");
            lib.AddStaff("Номин Б.Д."); // Добавляем нового
            lib.AddStaff("Петров П.С."); // Пытаемся добавить существующего
            Console.WriteLine("\n5. Тест смены главного библиотекаря:");
            // Меняем на сотрудника из списка
            lib.SetChiefLibrarian("Сидорова А.В.");
            Console.WriteLine($"   Текущий главный библиотекарь: {lib.GetChiefLibrarian()}");
            // Пытаемся поменять на того, кого нет в списке
            lib.SetChiefLibrarian("Неизвестный Человек");
            Console.WriteLine($"   Текущий главный библиотекарь (не изменился): {lib.GetChiefLibrarian()}");
            // 6. Тест метода GenerateBookCode()
            Console.WriteLine("\n6. Тест генерации кода книги:");
            string code1 = lib.GenerateBookCode("Художественная", 123);
            string code2 = lib.GenerateBookCode("История", 0); // Передаем 0, чтобы сгенерировался случайный номер
            Console.WriteLine($"   Сгенерированный код 1: {code1}");
            Console.WriteLine($"   Сгенерированный код 2: {code2}");
            Console.WriteLine("\n=== Тестирование завершено ===");
            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}
