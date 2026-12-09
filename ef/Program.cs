using System;
using System.Linq;
using ConsoleApp6;

using var db = new BooksContext();

while (true)
{
    Console.WriteLine("""
        1. Показать все книги
        2. Добавить книгу
        3. Изменить книгу
        4. Удалить книгу
        0. Выход
        """);
    Console.Write("Выбор: ");
    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1": ShowAll(db); break;
            case "2": AddBook(db); break;
            case "3": UpdateBook(db); break;
            case "4": DeleteBook(db); break;
            case "0": return;
            default: Console.WriteLine("Нет такого пункта."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка БД: {ex.Message}");
    }
}

static void ShowAll(BooksContext db)
{
    var books = db.Books.OrderBy(b => b.Title).ToList();
    if (books.Count == 0) { Console.WriteLine("Список пуст."); return; }

    Console.WriteLine($"Всего книг: {books.Count}");
    Console.WriteLine(new string('=', 40));

    foreach (var b in books)
    {
        Console.WriteLine($"Id:        {b.Id}");
        Console.WriteLine($"Название:  {b.Title}");
        Console.WriteLine($"Авторы:    {b.Authors}");
        Console.WriteLine($"ISBN:      {b.Isbn}");
        Console.WriteLine($"Год:       {b.Year}");
        Console.WriteLine($"Цена:      {b.Price:F2}");
        Console.WriteLine($"Добавлена: {b.AddedAt:dd.MM.yyyy}");
        Console.WriteLine($"Доступна:  {(b.IsAvailable ? "да" : "нет")}");
        Console.WriteLine(new string('-', 40));
    }
}

static void AddBook(BooksContext db)
{
    var title = ReadNonEmpty("Название: ");
    var authors = ReadNonEmpty("Авторы: ");
    var isbn = ReadNonEmpty("ISBN: ");

    if (db.Books.Any(b => b.Isbn == isbn))
    {
        Console.WriteLine("Книга с таким ISBN уже есть.");
        return;
    }

    int year = ReadInt("Год издания: ", 0, DateTime.Now.Year);
    decimal price = ReadDecimal("Цена: ", 0);
    bool available = ReadBool("Доступна (y/n): ");

    db.Books.Add(new Book
    {
        Title = title,
        Authors = authors,
        Isbn = isbn,
        Year = year,
        Price = price,
        AddedAt = DateTime.Now,
        IsAvailable = available
    });
    db.SaveChanges();
    Console.WriteLine("Книга добавлена.");
}

static void UpdateBook(BooksContext db)
{
    int id = ReadInt("Id книги: ", 1, int.MaxValue);
    var book = db.Books.FirstOrDefault(b => b.Id == id);
    if (book is null) { Console.WriteLine("Книги с таким Id нет."); return; }

    Console.Write($"Название [{book.Title}]: ");
    var t = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(t)) book.Title = t.Trim();

    Console.Write($"Авторы [{book.Authors}]: ");
    var a = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(a)) book.Authors = a.Trim();

    book.IsAvailable = ReadBool("Доступна (y/n): ");

    db.SaveChanges();
    Console.WriteLine("Изменения сохранены.");
}

static void DeleteBook(BooksContext db)
{
    int id = ReadInt("Id книги: ", 1, int.MaxValue);
    var book = db.Books.FirstOrDefault(b => b.Id == id);
    if (book is null) { Console.WriteLine("Книги с таким Id нет."); return; }

    Console.Write($"Удалить «{book.Title}»? (y/n): ");
    if (Console.ReadLine()?.Trim().ToLower() != "y") { Console.WriteLine("Отменено."); return; }

    db.Books.Remove(book);
    db.SaveChanges();
    Console.WriteLine("Удалено.");
}

static string ReadNonEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(s)) return s;
        Console.WriteLine("Поле не может быть пустым.");
    }
}

static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v;
        Console.WriteLine($"Введите целое от {min} до {max}.");
    }
}

static decimal ReadDecimal(string prompt, decimal min)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), out decimal v) && v >= min) return v;
        Console.WriteLine("Введите число.");
    }
}

static bool ReadBool(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine()?.Trim().ToLower();
        if (s is "y" or "yes" or "д" or "да") return true;
        if (s is "n" or "no" or "н" or "нет") return false;
        Console.WriteLine("Ответьте y или n.");
    }
}

