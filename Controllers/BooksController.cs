using LibraryStore.Models;
using LibraryStore.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryStore.Controllers;

public class BooksController:Controller
{
    private readonly BooksService _bookService;

    public BooksController(BooksService bookService)
    {
        _bookService = bookService;
    }
    
    // Pintar la tabla
    public async Task<IActionResult> Index()
    {
        var response = await _bookService.GetAllBooks();
        return View(response);
    }

    //Crear form Libros
    public async Task<ActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(Book book)
    {
        var response = await _bookService.CreateBook(book);
        if(!response.Status)
        {
            TempData["Status"] = response.Status;
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }
        TempData["Status"] = response.Status;
        TempData["Success"] = response.Message;
        return RedirectToAction("Index");
    }
    
    //Obtener libro para actualizar
    [HttpGet]
    public async Task<ActionResult> Edit(int id)
    {
        var response = await _bookService.GetBookById(id);
        if (!response.Status)
        {
            TempData["Status"] = response.Status;
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Status"] = response.Status;
        return View(response.Data);
    }
    
    // Actualizar libro
    [HttpPost]
    public async Task<ActionResult> Edit(Book book)
    {
        var response = await _bookService.UpdateBook(book.Id, book);
        if (!response.Status)
        {
            TempData["Status"] = response.Status;
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Status"] = response.Status;
        TempData["Success"] = response.Message;
        return RedirectToAction("Index");
        
    }

    //Eliminar libro
    [HttpPost]
    public async Task<ActionResult> Delete(int id)
    {
        var response = await _bookService.DeleteBook(id);
        if (!response.Status)
        {
            TempData["Status"] = response.Status;
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Status"] = response.Status;
        TempData["Success"] = response.Message;
        return RedirectToAction("Index");
    }
}