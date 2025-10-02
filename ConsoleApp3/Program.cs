using System;
using System.Collections.Generic;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Copies { get; set; }

    public Book(string title, string author, int copies)
    {
        Title = title;
        Author = author;
        Copies = copies;
    }

    public override string ToString()
    {
        return $"{Title} ({Author}), экземпляров: {Copies}";
    }
}

class Reader
{
    public string Name { get; set; }
    public List<string> BorrowedBooks { get; set; } = new List<string>();

    public Reader(string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return $"{Name} (взято книг: {BorrowedBooks.Count})";
    }
}

class Library
{
    private List<Book> books = new List<Book>();
    private List<Reader> readers = new List<Reader>();

    public void AddBook(string title, string author, int copies)
    {
        books.Add(new Book(title, author, copies));
        Console.WriteLine("Книга добавлена!");
    }

    public void RemoveBook(string title)
    {
        books.RemoveAll(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine("Книга удалена!");
    }

    public void RegisterReader(string name)
    {
        readers.Add(new Reader(name));
        Console.WriteLine("Читатель зарегистрирован!");
    }

    public void RemoveReader(string name)
    {
        readers.RemoveAll(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine("Читатель удалён!");
    }

    public void GiveBook(string title, string readerName)
    {
        foreach (var b in books)
        {
            if (b.Title.Equals(title, StringComparison.OrdinalIgnoreCase) && b.Copies > 0)
            {
                foreach (var r in readers)
                {
                    if (r.Name.Equals(readerName, StringComparison.OrdinalIgnoreCase))
                    {
                        b.Copies--;
                        r.BorrowedBooks.Add(title);
                        Console.WriteLine($"Книга \"{title}\" выдана читателю {r.Name}");
                        return;
                    }
                }
                Console.WriteLine("Читатель не найден!");
                return;
            }
        }
        Console.WriteLine("Книга недоступна!");
    }

    public void ReturnBook(string title, string readerName)
    {
        foreach (var r in readers)
        {
            if (r.Name.Equals(readerName, StringComparison.OrdinalIgnoreCase))
            {
                if (r.BorrowedBooks.Remove(title))
                {
                    foreach (var b in books)
                    {
                        if (b.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                        {
                            b.Copies++;
                            Console.WriteLine($"Книга \"{title}\" возвращена от {r.Name}");
                            return;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("У читателя нет такой книги!");
                }
                return;
            }
        }
        Console.WriteLine("Читатель не найден!");
    }

    public void ShowBooks()
    {
        if (books.Count == 0) Console.WriteLine("Книг нет.");
        else foreach (var b in books) Console.WriteLine(b);
    }

    public void ShowReaders()
    {
        if (readers.Count == 0) Console.WriteLine("Читателей нет.");
        else foreach (var r in readers) Console.WriteLine(r);
    }
}

class Program
{
    static void Main()
    {
        Library library = new Library();

        while (true)
        {
            Console.WriteLine("\n1. Добавить книгу");
            Console.WriteLine("2. Удалить книгу");
            Console.WriteLine("3. Зарегистрировать читателя");
            Console.WriteLine("4. Удалить читателя");
            Console.WriteLine("5. Выдать книгу");
            Console.WriteLine("6. Вернуть книгу");
            Console.WriteLine("7. Показать книги");
            Console.WriteLine("8. Показать читателей");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Неверный ввод!");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Название: ");
                    string title = Console.ReadLine();
                    Console.Write("Автор: ");
                    string author = Console.ReadLine();
                    Console.Write("Кол-во: ");
                    int copies = int.Parse(Console.ReadLine());
                    library.AddBook(title, author, copies);
                    break;

                case 2:
                    Console.Write("Название книги: ");
                    string titleRemove = Console.ReadLine();
                    library.RemoveBook(titleRemove);
                    break;

                case 3:
                    Console.Write("Имя читателя: ");
                    string readerName = Console.ReadLine();
                    library.RegisterReader(readerName);
                    break;

                case 4:
                    Console.Write("Имя читателя: ");
                    string readerRemove = Console.ReadLine();
                    library.RemoveReader(readerRemove);
                    break;

                case 5:
                    Console.Write("Название книги: ");
                    string bookTitle = Console.ReadLine();
                    Console.Write("Имя читателя: ");
                    string readerToGive = Console.ReadLine();
                    library.GiveBook(bookTitle, readerToGive);
                    break;

                case 6:
                    Console.Write("Название книги: ");
                    string bookReturn = Console.ReadLine();
                    Console.Write("Имя читателя: ");
                    string readerReturn = Console.ReadLine();
                    library.ReturnBook(bookReturn, readerReturn);
                    break;

                case 7:
                    library.ShowBooks();
                    break;

                case 8:
                    library.ShowReaders();
                    break;

                case 0:
                    Console.WriteLine("Выход...");
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }
}
