using BookStore;
using BookStore.Entities;
using Microsoft.EntityFrameworkCore;

using var db = new BookStoreContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();
Console.WriteLine("Database created.");

var author = new Author
{
    FirstName = "Robert",
    LastName = "Martin",
    Email = "robert.martin@example.com",
    Biography = "Software engineer and author of books about clean code.",
    DateOfBirth = new DateTime(1952, 12, 5)
};

var category = new Category
{
    Name = "Programming",
    Description = "Books about software development",
    IsActive = true
};

db.Books.Add(new Book
{
    Title = "Clean Code",
    ISBN = "9780132350884",
    Price = 45.50m,
    NumberOfPages = 464,
    PublishedYear = 2008,
    InStock = true,
    Author = author,
    Category = category
});

db.SaveChanges();

Console.WriteLine("\nBooks in the database:");
foreach (var book in db.Books.Include(b => b.Author).Include(b => b.Category))
{
    Console.WriteLine($"{book.Title} | ISBN {book.ISBN} | {book.Price} | {book.NumberOfPages} pages | {book.PublishedYear} | In stock: {book.InStock}");
    Console.WriteLine($"Author: {book.Author.FullName} | Category: {book.Category.Name}");
}

Console.WriteLine("\nColumns created by the annotations:");
foreach (var entity in db.Model.GetEntityTypes())
{
    Console.WriteLine($"Table {entity.GetTableName()}");
    foreach (var property in entity.GetProperties())
    {
        Console.WriteLine($"  {property.GetColumnName()} | {property.GetColumnType()} | MaxLength: {property.GetMaxLength()?.ToString() ?? "-"} | Nullable: {property.IsNullable}");
    }
}
