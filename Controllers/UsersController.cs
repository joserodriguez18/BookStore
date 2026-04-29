using LibraryStore.Models;
using LibraryStore.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryStore.Controllers;

public class UsersController : Controller
{
    private readonly UsersService _usersService;

    public UsersController(UsersService usersService)
    {
        _usersService = usersService;
    }

    //LLenar tabla
    public async Task<ActionResult> Index()
    {
        var users = await _usersService.GetAllUsers();
        return View(users);
    }

    //Crear form usuario
    public async Task<ActionResult> Create()
    {
        return View();
    }

    //Crear usuario
    [HttpPost]
    public async Task<ActionResult> Create(User user)
    {
        var response = await _usersService.CreateUser(user);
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

    //Obtener usuario para actualizar
    [HttpGet]
    public async Task<ActionResult> Edit(int id)
    {
        var response = await _usersService.GetUserById(id);
        if (!response.Status)
        {
            TempData["Status"] = response.Status;
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Status"] = response.Status;
        return View(response.Data);
    }

    // Modificar usuarios
    [HttpPost]
    public async Task<ActionResult> Edit(User user)
    {
        var response = await _usersService.UpdateUser(user.Id, user);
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

    // Eleiminar usuario
    [HttpPost]
    public async Task<ActionResult> Delete(int id)
    {
        var response = await _usersService.DeleteUser(id);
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