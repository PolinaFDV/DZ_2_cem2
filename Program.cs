using DZ_2;
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    const int S = 5;

    static void Main()
    {
        Shelf shelfA = new Shelf(S);
        Shelf shelfB = new Shelf(S);

        Journal<PlacedEvent> placedJournal = new Journal<PlacedEvent>();
        Journal<TakenEvent> takenJournal = new Journal<TakenEvent>();
        Journal<MovedEvent> movedJournal = new Journal<MovedEvent>();
        Journal<FailedAttemptEvent> failedJournal = new Journal<FailedAttemptEvent>();

        LoadPlaced(placedJournal, shelfA, shelfB);
        LoadTaken(takenJournal);
        LoadMoved(movedJournal);
        LoadFailed(failedJournal);

        while (true)
        {
            PrintShelves(shelfA, shelfB);

            Console.WriteLine("1 - Положить товар");
            Console.WriteLine("2 - Забрать товар");
            Console.WriteLine("3 - Перенести товар");
            Console.WriteLine("4 - Показать журналы");
            Console.WriteLine("5 - Выход");

            string choice = Console.ReadLine();

            if (choice == "1")
                DoPlace(shelfA, shelfB, placedJournal, failedJournal);
            else if (choice == "2")
                DoTake(shelfA, shelfB, takenJournal, failedJournal);
            else if (choice == "3")
                DoMove(shelfA, shelfB, movedJournal, failedJournal);
            else if (choice == "4")
                ShowAll(placedJournal, takenJournal, movedJournal, failedJournal);
            else if (choice == "5")
            {
                placedJournal.SaveToFile("placed.log");
                takenJournal.SaveToFile("taken.log");
                movedJournal.SaveToFile("moved.log");
                failedJournal.SaveToFile("failed.log");
                break;
            }
            else
            {
                Console.WriteLine("Неверный пункт меню");
            }
        }
    }

    static void DoPlace(Shelf A, Shelf B, Journal<PlacedEvent> pj, Journal<FailedAttemptEvent> fj)
    {
        Shelf shelf = new Shelf(S);
        Console.Write("Полка (A/B): ");
        string shelfName = Console.ReadLine();

        if (shelfName == "A") shelf = A;
        else if (shelfName == "B") shelf = B;
        else
        {
            Console.WriteLine("Ошибка, такой полки нет");
            fj.Add(new FailedAttemptEvent("Положить", shelfName, 0 , "неверная полка"));
            return;
        }

        Console.Write("Слот: ");
        int slot = int.Parse(Console.ReadLine()) - 1;

        Console.Write("Товар: ");
        string item = Console.ReadLine();

        if (!shelf.IsValid(slot))
        {
            Console.WriteLine("Неверный слот");
            fj.Add(new FailedAttemptEvent("Положить", shelfName, slot + 1, "неверный слот"));
            return;
        }

        if (!shelf.IsEmpty(slot))
        {
            Console.WriteLine("Слот занят");
            fj.Add(new FailedAttemptEvent("Положить", shelfName, slot + 1, "слот занят"));
            return;
        }

        shelf.Place(slot, item);
        pj.Add(new PlacedEvent(shelfName, slot + 1, item));
        Console.WriteLine("Успешно");
    }

    static void DoTake(Shelf A, Shelf B, Journal<TakenEvent> tj, Journal<FailedAttemptEvent> fj)
    {
        Shelf shelf = new Shelf(S);
        Console.Write("Полка (A/B): ");
        string shelfName = Console.ReadLine();

        if (shelfName == "A") shelf = A;
        else if (shelfName == "B") shelf = B;
        else
        {
            Console.WriteLine("Ошибка, такой полки нет");
            fj.Add(new FailedAttemptEvent("Положить", shelfName, 0, "неверная полка"));
            return;
        }

        Console.Write("Слот: ");
        int slot = int.Parse(Console.ReadLine()) - 1;

        if (!shelf.IsValid(slot))
        {
            Console.WriteLine("Неверный слот");
            fj.Add(new FailedAttemptEvent("Забрать", shelfName, slot + 1, "неверный слот"));
            return;
        }

        if (shelf.IsEmpty(slot))
        {
            Console.WriteLine("Слот пуст");
            fj.Add(new FailedAttemptEvent("Забрать", shelfName, slot + 1, "слот пуст"));
            return;
        }

        string item = shelf.Take(slot);
        tj.Add(new TakenEvent(shelfName, slot + 1, item));
        Console.WriteLine("Забрано: " + item);
    }

    static void DoMove(Shelf A, Shelf B, Journal<MovedEvent> mj, Journal<FailedAttemptEvent> fj)
    {
        Shelf shelf_from = new Shelf(S);
        Shelf shelf_to = new Shelf(S);
        Console.Write("Откуда (A/B): ");
        string s1 = Console.ReadLine();

        Console.Write("Слот: ");
        int slot1 = int.Parse(Console.ReadLine()) - 1;

        Console.Write("Куда (A/B): ");
        string s2 = Console.ReadLine();

        Console.Write("Слот: ");
        int slot2 = int.Parse(Console.ReadLine()) - 1;

        if (s1 == "A") shelf_from = A;
        else if (s1 == "B") shelf_from = B;
        else
        {
            Console.WriteLine("Ошибка, такой полки нет");
            fj.Add(new FailedAttemptEvent("Положить", s1, 0, "неверная полка"));
            return;
        }

        if (s2 == "A") shelf_to = A;
        else if (s2 == "B") shelf_to = B;
        else
        {
            Console.WriteLine("Ошибка, такой полки нет");
            fj.Add(new FailedAttemptEvent("Положить", s2, 0, "неверная полка"));
            return;
        }

        if (!shelf_from.IsValid(slot1) || !shelf_to.IsValid(slot2))
        {
            Console.WriteLine("Неверный слот");
            fj.Add(new FailedAttemptEvent("Перенести", s1, slot1 + 1, "неверный слот"));
            return;
        }

        if (shelf_from.IsEmpty(slot1))
        {
            Console.WriteLine("Источник пуст");
            fj.Add(new FailedAttemptEvent("Перенести", s1, slot1 + 1, "слот пуст"));
            return;
        }

        if (!shelf_to.IsEmpty(slot2))
        {
            Console.WriteLine("Назначение занято");
            fj.Add(new FailedAttemptEvent("Перенести", s2, slot2 + 1, "слот занят"));
            return;
        }

        string item = shelf_from.Take(slot1);
        shelf_to.Place(slot2, item);

        mj.Add(new MovedEvent(s1, slot1 + 1, s2, slot2 + 1, item));
        Console.WriteLine("Перенесено");
    }

    static void PrintShelves(Shelf A, Shelf B)
    {
        Console.WriteLine("Полка A: " + A.ToString());
        Console.WriteLine("Полка B: " + B.ToString());
    }

    static void ShowAll(Journal<PlacedEvent> p, Journal<TakenEvent> t,
        Journal<MovedEvent> m, Journal<FailedAttemptEvent> f)
    {
        Console.WriteLine("--- Размещения ---");
        foreach (var e in p.GetAll()) Console.WriteLine(e.ToScreenLine());

        Console.WriteLine("--- Изъятия ---");
        foreach (var e in t.GetAll()) Console.WriteLine(e.ToScreenLine());

        Console.WriteLine("--- Переносы ---");
        foreach (var e in m.GetAll()) Console.WriteLine(e.ToScreenLine());

        Console.WriteLine("--- Ошибки ---");
        foreach (var e in f.GetAll()) Console.WriteLine(e.ToScreenLine());
    }

    static void LoadPlaced(Journal<PlacedEvent> fj, Shelf A, Shelf B)
    {
        if (!File.Exists("placed.log")) return;
        Shelf s = new Shelf(S);

        foreach (var line in File.ReadAllLines("placed.log"))
        {
            PlacedEvent e = PlacedEvent.FromLogLine(line);
            fj.Add(e);

            if (e.Shelf == "A") s = A;
            else if (e.Shelf == "B") s = B;
            else
            {
                Console.WriteLine("Ошибка, такой полки нет");
                return;
            }
            s.Place(e.Slot - 1, e.Item);
        }
    }

    static void LoadTaken(Journal<TakenEvent> j)
    {
        if (!File.Exists("taken.log")) return;

        foreach (var line in File.ReadAllLines("taken.log"))
            j.Add(TakenEvent.FromLogLine(line));
    }

    static void LoadMoved(Journal<MovedEvent> j)
    {
        if (!File.Exists("moved.log")) return;

        foreach (var line in File.ReadAllLines("moved.log"))
            j.Add(MovedEvent.FromLogLine(line));
    }

    static void LoadFailed(Journal<FailedAttemptEvent> j)
    {
        if (!File.Exists("failed.log")) return;

        foreach (var line in File.ReadAllLines("failed.log"))
            j.Add(FailedAttemptEvent.FromLogLine(line));
    }
}