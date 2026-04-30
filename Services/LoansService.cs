using LibraryStore.Data;
using LibraryStore.Models;
using LibraryStore.Responses;
using Microsoft.EntityFrameworkCore;

namespace LibraryStore.Services;

public class LoansService
{
    private readonly MysqlDbContext _context;

    public LoansService(MysqlDbContext context)
    {
        _context = context;
    }

    // ==========================
    // LISTAR PRÉSTAMOS
    // ==========================
    public async Task<ServiceResponse<IEnumerable<Loan>>> GetAllLoans()
    {
        try
        {
            var loans = await _context.Loans
                .Include(l => l.User)
                .Include(l => l.LoanBooks)
                .ThenInclude(lb => lb.Book)
                .AsNoTracking()
                .ToListAsync();

            return ServiceResponse<IEnumerable<Loan>>
                .Success(loans, "Listado de préstamos");
        }
        catch (Exception ex)
        {
            return ServiceResponse<IEnumerable<Loan>>
                .Error("Error interno: " + ex.Message);
        }
    }

    // ==========================
    // CREAR PRÉSTAMO
    // ==========================
    public async Task<ServiceResponse<Loan>> CreateLoan(Loan loan)
    {
        try
        {
            // Validar usuario
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == loan.UserId);

            if (!userExists)
                return ServiceResponse<Loan>
                    .Error("El usuario no existe");

            // Validar libros
            if (loan.LoanBooks == null || !loan.LoanBooks.Any())
                return ServiceResponse<Loan>
                    .Error("Debe agregar al menos un libro");

            foreach (var item in loan.LoanBooks)
            {
                var book = await _context.Books.FindAsync(item.BookId);

                if (book == null)
                    return ServiceResponse<Loan>
                        .Error($"Libro ID {item.BookId} no existe");

                if (item.Quantity <= 0)
                    return ServiceResponse<Loan>
                        .Error("Cantidad inválida");

                if (book.Stock < item.Quantity)
                    return ServiceResponse<Loan>
                        .Error($"Stock insuficiente para {book.Title}");
            }

            // Crear cabecera préstamo
            var newLoan = new Loan
            {
                UserId = loan.UserId,
                DateStart = loan.DateStart,
                DateEnd = loan.DateEnd,
                Status = "Activo"
            };

            await _context.Loans.AddAsync(newLoan);
            await _context.SaveChangesAsync();

            // Crear detalle + descontar stock
            foreach (var item in loan.LoanBooks)
            {
                var book = await _context.Books.FindAsync(item.BookId);

                var loanBook = new LoanBook
                {
                    LoanId = newLoan.Id,
                    BookId = item.BookId,
                    Quantity = item.Quantity
                };

                book!.Stock -= item.Quantity;

                await _context.LoanBooks.AddAsync(loanBook);
            }

            await _context.SaveChangesAsync();

            return ServiceResponse<Loan>
                .Success(newLoan, "Préstamo creado correctamente");
        }
        catch (Exception ex)
        {
            return ServiceResponse<Loan>
                .Error("Error interno: " + ex.Message);
        }
    }

    // ==========================
    // DEVOLVER PRÉSTAMO
    // ==========================
    public async Task<ServiceResponse<Loan>> ReturnLoan(int id)
    {
        try
        {
            var loan = await _context.Loans
                .Include(l => l.LoanBooks)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
                return ServiceResponse<Loan>
                    .Error("El préstamo no existe");

            if (loan.Status == "Devuelto")
                return ServiceResponse<Loan>
                    .Error("El préstamo ya fue devuelto");

            foreach (var item in loan.LoanBooks)
            {
                var book = await _context.Books.FindAsync(item.BookId);

                if (book != null)
                    book.Stock += item.Quantity;
            }

            loan.Status = "Devuelto";

            await _context.SaveChangesAsync();

            return ServiceResponse<Loan>
                .Success(loan, "Préstamo devuelto correctamente");
        }
        catch (Exception ex)
        {
            return ServiceResponse<Loan>
                .Error("Error interno: " + ex.Message);
        }
    }

    // ==========================
    // ELIMINAR PRÉSTAMO
    // ==========================
    public async Task<ServiceResponse<Loan>> DeleteLoan(int id)
    {
        try
        {
            var loan = await _context.Loans
                .Include(l => l.LoanBooks)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
                return ServiceResponse<Loan>
                    .Error("El préstamo no existe");
            
            if (loan.Status == "Activo")
                return ServiceResponse<Loan>
                    .Error("El préstamo está activo, no se puede eliminar");

            // Si no fue devuelto, regresar stock antes
            if (loan.Status != "Devuelto")
            {
                foreach (var item in loan.LoanBooks)
                {
                    var book = await _context.Books.FindAsync(item.BookId);

                    if (book != null)
                        book.Stock += item.Quantity;
                }
            }

            _context.LoanBooks.RemoveRange(loan.LoanBooks);
            _context.Loans.Remove(loan);

            await _context.SaveChangesAsync();

            return ServiceResponse<Loan>
                .Success("Préstamo eliminado correctamente");
        }
        catch (Exception ex)
        {
            return ServiceResponse<Loan>
                .Error("Error interno: " + ex.Message);
        }
    }
}