using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static List<string> titles = new List<string>();
    static List<string> descriptions = new List<string>();
    static List<bool> done = new List<bool>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;
        LoadSampleData();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== To-Do списък ===");
            Console.WriteLine("1. Покажи всички");
            Console.WriteLine("2. Създай задача");
            Console.WriteLine("3. Редактирай задача");
            Console.WriteLine("4. Изтрий задача");
            Console.WriteLine("5. Маркирай като изпълнена");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowAll(); break;
                case "2": AddTask(); break;
                case "3": EditTask(); break;
                case "4": DeleteTask(); break;
                case "5": MarkDone(); break;
                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    static void LoadSampleData()
    {
        titles.Add("Домашно по математика"); descriptions.Add("Задачи от стр. 45"); done.Add(false);
        titles.Add("Купи хляб"); descriptions.Add("И мляко"); done.Add(true);
        titles.Add("Проект"); descriptions.Add("To-Do приложение"); done.Add(false);
        titles.Add("Тренировка"); descriptions.Add("Фитнес в 18:00"); done.Add(false);
        titles.Add("Прочети книга"); descriptions.Add("Глави 3 и 4"); done.Add(true);
    }

    static void ShowAll()
    {
        if (titles.Count == 0)
        {
            Console.WriteLine("Няма задачи.");
            return;
        }
        for (int i = 0; i < titles.Count; i++)
        {
            string status = "[ ]";
            if (done[i]) status = "[x]";
            Console.WriteLine($"{i + 1}. {status} {titles[i]} - {descriptions[i]}");
        }
    }

    static void AddTask()
    {
        Console.Write("Заглавие: ");
        string title = Console.ReadLine();
        if (title == "")
        {
            Console.WriteLine("Заглавието не може да е празно.");
            return;
        }
        Console.Write("Описание: ");
        titles.Add(title);
        descriptions.Add(Console.ReadLine());
        done.Add(false);
        Console.WriteLine("Задачата е създадена.");
    }

    static void EditTask()
    {
        ShowAll();
        Console.Write("Номер за редактиране: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > titles.Count)
        {
            Console.WriteLine("Няма такъв номер.");
            return;
        }
        Console.Write("Ново заглавие: ");
        string title = Console.ReadLine();
        if (title == "")
        {
            Console.WriteLine("Заглавието не може да е празно.");
            return;
        }
        Console.Write("Ново описание: ");
        titles[n - 1] = title;
        descriptions[n - 1] = Console.ReadLine();
        Console.WriteLine("Задачата е редактирана.");
    }

    static void DeleteTask()
    {
        ShowAll();
        Console.Write("Номер за изтриване: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > titles.Count)
        {
            Console.WriteLine("Няма такъв номер.");
            return;
        }
        titles.RemoveAt(n - 1);
        descriptions.RemoveAt(n - 1);
        done.RemoveAt(n - 1);
        Console.WriteLine("Задачата е изтрита.");
    }

    static void MarkDone()
    {
        ShowAll();
        Console.Write("Номер на изпълнената задача: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > titles.Count)
        {
            Console.WriteLine("Няма такъв номер.");
            return;
        }
        done[n - 1] = true;
        Console.WriteLine("Задачата е маркирана като изпълнена.");
    }
}
