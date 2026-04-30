using LibraryStore.Models;
using LibraryStore.Services;
using LibraryStore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryStore.Controllers;

public class LoansController:Controller
{
    private readonly LoansService _loanService;
    private readonly UsersService _userService;
    private readonly BooksService _bookService;

    public LoansController(LoansService loanService, UsersService userService, BooksService bookService)
    {
        _loanService = loanService;
        _userService = userService;
        _bookService = bookService;
    }
    
    
    private async Task LoadData()
    {
        var users = await _userService.GetAllUsers();
        var books = await _bookService.GetAllBooks();

        ViewBag.Users = users.Data.Select(u => new SelectListItem
        {
            Value = u.Id.ToString(),
            Text = u.Name + " " + u.Lastname
        }).ToList();

        ViewBag.Books = books.Data.Select(b => new SelectListItem
        {
            Value = b.Id.ToString(),
            Text = b.Title + " - Stock: " + b.Stock
        }).ToList();
    }
    
    
    // Pintar la tabla
    public async Task<IActionResult> Index()
    {
        var loans = await _loanService.GetAllLoans();
        return View(loans);
    }
    
    //Crear form prestamos
    [HttpGet]
    public async Task<ActionResult> Create()
    {
        var users = await _userService.GetAllUsers();
        var books = await _bookService.GetAllBooks();

        ViewBag.Users = new SelectList(users.Data, "Id", "Name");
        ViewBag.Books = new SelectList(books.Data, "Id", "Title");

        return View();
    }
    
    //Crear prestamo
    [HttpPost]
    public async Task<ActionResult> Create(CreateLoanViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadData();
            return View(model);
        }
        
        if(model.DateEnd < model.DateStart)
        {
            ModelState.AddModelError("", "La fecha final no puede ser menor a la inicial");
            await LoadData();
            return View(model);
        }
        
        var loan = new Loan
        {
            UserId = model.UserId,
            DateStart = DateOnly.FromDateTime(model.DateStart),
            DateEnd = DateOnly.FromDateTime(model.DateEnd),
            Status = "Activo",
            LoanBooks = new List<LoanBook>
            {
                new LoanBook
                {
                    BookId = model.BookId,
                    Quantity = model.Quantity
                }
            }
        };
        var response = await _loanService.CreateLoan(loan);
        if (!response.Status)
        {
            ModelState.AddModelError("", response.Message);

            await LoadData();
            return View(model);
        }

        TempData["Status"] = response.Status;
        TempData["Success"] = response.Message;
        return RedirectToAction("Index");
    }
    
    // Devolver 
    [HttpPost]
    public async Task<ActionResult> Return(int id)
    {
        var response = await _loanService.ReturnLoan(id);

        TempData[response.Status ? "Success" : "Error"] = response.Message;

        return RedirectToAction("Index");
    }
    
    // Delete
    [HttpPost]
    public async Task<ActionResult> Delete(int id)
    {
        var response = await _loanService.DeleteLoan(id);

        TempData[response.Status ? "Success" : "Error"] = response.Message;

        return RedirectToAction("Index");
    }
}