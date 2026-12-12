
using Books.Api.Models;
using System.Text.Json;

namespace Books.Api.Services
{
    public class BookService : IBookService
    {
        private readonly string _filePath;
        private List<Book> _books;

        // Constructor
        public BookService()
        {
            string directory = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Data"
            );

            _filePath = Path.Combine(directory, "Books.json");

            CheckFile();

            _books = GetFromFile();
        }

        // Faylni tekshirish
        private void CheckFile()
        {
            string? directory = Path.GetDirectoryName(_filePath);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            if (!File.Exists(_filePath))
            {
                File.WriteAllText(_filePath, "[]");
            }
        }

        // Fayldan ma'lumot olish
        private List<Book> GetFromFile()
        {
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Book>();
            }

            return JsonSerializer.Deserialize<List<Book>>(json)
                   ?? new List<Book>();
        }

        // Faylga saqlash
        private void Save()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(_books, options);

            File.WriteAllText(_filePath, json);
        }

        // Kitob qo'shish
        public Guid Add(Book book)
        {
            book.BookId = Guid.NewGuid();

            book.CreatedAt = DateTime.Now;
            book.UpdatedAt = DateTime.Now;

            _books.Add(book);

            Save();

            return book.BookId;
        }

        // Barcha kitoblarni olish
        public List<Book> GetAll()
        {
            return _books;
        }

        // ID orqali kitob olish
        public Book? GetById(Guid id)
        {
            return _books.FirstOrDefault(x => x.BookId == id);
        }

        // Kitobni yangilash
        public void Update(Guid id, Book book)
        {
            var existingBook = _books.FirstOrDefault(
                x => x.BookId == id
            );

            if (existingBook == null)
            {
                return;
            }

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Year = book.Year;
            existingBook.Price = book.Price;

            existingBook.UpdatedAt = DateTime.Now;

            Save();
        }

        // Kitobni o'chirish
        public void Delete(Guid id)
        {
            var book = _books.FirstOrDefault(
                x => x.BookId == id
            );

            if (book == null)
            {
                return;
            }

            _books.Remove(book);

            Save();
        }
    }
}

