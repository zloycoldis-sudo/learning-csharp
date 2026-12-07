using System;
using System.Collections.Generic;
using System.Threading;
namespace Working_with_a_list
{
    class Program
    {
        static void Main(string[] args)
        {
            do
            {
                List<string> ToDoList = new ();
                do
                {
                    Console.Clear();
                    Console.WriteLine($"Запишіть справу №{ToDoList.Count + 1} до списку(або Q для завершення введення): ");
                    string inputToDo = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(inputToDo))
                    {
                        ShowError($"Невірний ввід! Введіть справу №{ToDoList.Count + 1} до списку(або Q для завершення введення).");
                        continue;
                    }
                    if (inputToDo.ToUpper() == "Q") break;
                    ToDoList.Add(inputToDo);
                }
                while (true);
                Console.Clear();
                do
                {
                    Console.WriteLine("Список справ: ");
                    for (int i = 0; i < ToDoList.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}.\t {ToDoList[i]}");
                    }
                    Console.WriteLine($"Виберіть справу або її номер для видалення(або Q для завершення введення): ");
                    string inputToDoDel = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(inputToDoDel))
                    {
                        ShowError($"Невірний ввід! Введіть справу для видалення(або Q для завершення введення).");
                        continue;
                    }
                    if (inputToDoDel.ToUpper() == "Q") break;
                    if (ToDoList.Remove(inputToDoDel))
                    {
                        Console.WriteLine($"Справа \"{inputToDoDel}\" була видалена.");
                    }
                    else if (int.TryParse(inputToDoDel, out int indexToDoDel) && indexToDoDel > 0 && indexToDoDel <= ToDoList.Count)
                    {
                        string ToDoDel = ToDoList[indexToDoDel - 1];
                        ToDoList.RemoveAt(indexToDoDel - 1);
                        Console.WriteLine($"Справа \"{ToDoDel}\" була видалена.");
                    }
                    else
                    {
                        ShowError($"Невірний ввід! Введіть справу для видалення(або Q для завершення введення).");
                        continue;
                    }
                    Console.Clear();
                }
                while (true);
                Console.WriteLine("Актуальний список справ: ");
                for (int i = 0; i < ToDoList.Count; i++)
                {
                    Console.WriteLine($"{i + 1}.\t {ToDoList[i]}");
                }
                Console.WriteLine(new string('-', Console.WindowWidth)+ "\nНатисніть будь-яку клавішу для заповнення нового списку справ...\nНатисніть Esc для виходу...");
                if (Console.ReadKey(true).Key == ConsoleKey.Escape) 
                {
                    Console.Clear();
                    break;
                }
            }
            while (true);
        }
        static void ShowError(string messageError)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(messageError);
            Console.ResetColor();
            Thread.Sleep(2000);
            Console.Clear();
        }
    }
}