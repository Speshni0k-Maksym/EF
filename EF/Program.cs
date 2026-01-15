namespace EF
{
    using EF.Models;
    using System;
    using System.Linq;

    class Program
    {
        static void Main()
        {
            using (var context = new LibraryContext())
            {
                context.Database.EnsureCreated();

                bool exit = false;
                while (!exit)
                {
                    Console.WriteLine("\nМеню:");
                    Console.WriteLine("1. Додати книгу");
                    Console.WriteLine("2. Показати всі книги");
                    Console.WriteLine("3. Знайти книгу за автором");
                    Console.WriteLine("4. Оновити дані книги");
                    Console.WriteLine("5. Видалити книгу");
                    Console.WriteLine("0. Вийти");
                    Console.Write("Виберіть опцію: ");

                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddBook(context);
                            break;
                        case "2":
                            ShowAllBooks(context);
                            break;
                        case "3":
                            FindBooksByAuthor(context);
                            break;
                        case "4":
                            UpdateBook(context);
                            break;
                        case "5":
                            DeleteBook(context);
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Невірний вибір");
                            break;
                    }
                }
            }
        }

        static void AddBook(LibraryContext context)
        {
            Console.Write("Назва: ");
            var title = Console.ReadLine();
            Console.Write("Автор: ");
            var author = Console.ReadLine();
            Console.Write("Рік: ");
            var year = int.Parse(Console.ReadLine());
            Console.Write("ISBN: ");
            var isbn = Console.ReadLine();

            var book = new Book
            {
                Title = title,
                Author = author,
                Year = year,
                ISBN = isbn
            };

            context.Books.Add(book);
            context.SaveChanges();
            Console.WriteLine("Книгу додано");
        }

        static void ShowAllBooks(LibraryContext context)
        {
            var books = context.Books.ToList();
            if (!books.Any())
            {
                Console.WriteLine("Книг немає");
                return;
            }

            foreach (var book in books)
            {
                Console.WriteLine($"ID: {book.Id}, Назва: {book.Title}, Автор: {book.Author}, Рік: {book.Year}, ISBN: {book.ISBN}");
            }
        }

        static void FindBooksByAuthor(LibraryContext context)
        {
            Console.Write("Введіть автора: ");
            var author = Console.ReadLine();

            var books = context.Books.Where(b => b.Author.Contains(author)).ToList();
            if (!books.Any())
            {
                Console.WriteLine("Книг не знайдено");
                return;
            }

            foreach (var book in books)
            {
                Console.WriteLine($"ID: {book.Id}, Назва: {book.Title}, Автор: {book.Author}, Рік: {book.Year}, ISBN: {book.ISBN}");
            }
        }

        static void UpdateBook(LibraryContext context)
        {
            Console.Write("Введіть ID книги для оновлення: ");
            var id = int.Parse(Console.ReadLine());

            var book = context.Books.Find(id);
            if (book == null)
            {
                Console.WriteLine("Книгу не знайдено");
                return;
            }

            Console.Write("Нова назва: ");
            book.Title = Console.ReadLine();
            Console.Write("Новий автор: ");
            book.Author = Console.ReadLine();
            Console.Write("Новий рік: ");
            book.Year = int.Parse(Console.ReadLine());
            Console.Write("Новий ISBN: ");
            book.ISBN = Console.ReadLine();

            context.SaveChanges();
            Console.WriteLine("Книгу оновлено");
        }

        static void DeleteBook(LibraryContext context)
        {
            Console.Write("Введіть ID книги для видалення: ");
            var id = int.Parse(Console.ReadLine());

            var book = context.Books.Find(id);
            if (book == null)
            {
                Console.WriteLine("Книгу не знайдено");
                return;
            }

            context.Books.Remove(book);
            context.SaveChanges();
            Console.WriteLine("Книгу видалено");
        }
    }
}
