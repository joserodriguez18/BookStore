using LibraryStore.Data;
using LibraryStore.Models;
using LibraryStore.Responses;
using Microsoft.EntityFrameworkCore;

namespace LibraryStore.Services;

public class BooksService
{
    private readonly MysqlDbContext _context;

    public BooksService(MysqlDbContext context)
    {
        _context = context;
    }

    // Preguntar si ya existe el isbn
    private async Task<bool> ExistsIsbn(string isbn, int? excludeId = null)
    {
        return await _context.Books.AnyAsync(u =>
            u.Isbn == isbn && (!excludeId.HasValue || u.Id != excludeId));
    }

    // Obtener todos los libros
    public async Task<ServiceResponse<IEnumerable<Book>>> GetAllBooks()
    {
        var books = await _context.Books.AsNoTracking().ToListAsync();
        return ServiceResponse<IEnumerable<Book>>.Success(books);
    }
    
    // Obtener book por Id
    public async Task<ServiceResponse<Book>> GetBookById(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return ServiceResponse<Book>.Error("No existe el libro");
        return ServiceResponse<Book>.Success(book);
    }

    //Crear libro
    public async Task<ServiceResponse<Book>> CreateBook(Book bookCreate)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(bookCreate.Isbn) || string.IsNullOrWhiteSpace(bookCreate.Title) ||
                string.IsNullOrWhiteSpace(bookCreate.Author))
                return ServiceResponse<Book>.Error("Todos los campos son obligatorios");

            if (bookCreate.Stock < 0)
                return ServiceResponse<Book>.Error("El stock debe ser mayor a 0");

            bool isbnExist = await ExistsIsbn(bookCreate.Isbn);
            if (isbnExist)
                return ServiceResponse<Book>.Error("Libro con ese ISBN ya existe");

            bookCreate.Isbn = bookCreate.Isbn.Trim();
            bookCreate.Title = bookCreate.Title.Trim();
            bookCreate.Author = bookCreate.Author.Trim();
            bookCreate.Stock = bookCreate.Stock;

            await _context.Books.AddAsync(bookCreate);
            var result = await _context.SaveChangesAsync();

            if (result > 0)
                return ServiceResponse<Book>.Success(bookCreate, "Libro creado con exito");

            return ServiceResponse<Book>.Error("Problemas internos");
        }
        catch (Exception e)
        {
            return ServiceResponse<Book>.Error("Problemas internos: " + e.Message);
        }
    }

    // Actualizar libro
    public async Task<ServiceResponse<Book>> UpdateBook(int id, Book bookUpdate)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(bookUpdate.Isbn) || string.IsNullOrWhiteSpace(bookUpdate.Title) ||
                string.IsNullOrWhiteSpace(bookUpdate.Author))
                return ServiceResponse<Book>.Error("Todos los campos son obligatorios");

            if (bookUpdate.Stock < 0)
                return ServiceResponse<Book>.Error("El stock debe ser mayor a 0");

            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return ServiceResponse<Book>.Error("Libro no existe");

            bool isbnExist = await ExistsIsbn(bookUpdate.Isbn, id);
            if (isbnExist)
                return ServiceResponse<Book>.Error("Ese ISBN ya existe");

            book.Isbn = bookUpdate.Isbn.Trim();
            book.Title = bookUpdate.Title.Trim();
            book.Author = bookUpdate.Author.Trim();
            book.Stock = bookUpdate.Stock;

            await _context.SaveChangesAsync();
            return ServiceResponse<Book>.Success(book, "Libro modificado con exito");
        }
        catch (Exception e)
        {
            return ServiceResponse<Book>.Error("Problemas internos: " + e.Message);
        }
    }

    // Eliminar libro
    public async Task<ServiceResponse<Book>> DeleteBook(int id)
    {
        try
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return ServiceResponse<Book>.Error("Libro no existe");

            var hasLoanBooks = await _context.LoanBooks.AnyAsync(l => l.BookId == book.Id);
            if (hasLoanBooks)
                return ServiceResponse<Book>.Error("No se puede eliminar, tiene préstamos relacionados");

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return ServiceResponse<Book>.Success("Libro eliminado con exito");
        }
        catch (Exception e)
        {
            return ServiceResponse<Book>.Error("Problemas internos: " + e.Message);
        }
    }
}