using LibraryStore.Data;
using LibraryStore.Models;
using LibraryStore.Responses;
using Microsoft.EntityFrameworkCore;

namespace LibraryStore.Services;

public class UsersService
{
    private readonly MysqlDbContext _context;

    public UsersService(MysqlDbContext context)
    {
        _context = context;
    }

    // Preguntar si ya existe el dni
    private async Task<bool> ExistsDni(string dni, int? excludeId = null)
    {
        return await _context.Users.AnyAsync(u =>
            u.Dni == dni && (!excludeId.HasValue || u.Id != excludeId));
    }

    // Preguntar si ya existe el email
    private async Task<bool> ExistsEmail(string email, int? excludeId = null)
    {
        return await _context.Users.AnyAsync(u =>
            u.Email == email && (!excludeId.HasValue || u.Id != excludeId));
    }

    // Obtener user por Id
    public async Task<ServiceResponse<User>> GetUserById(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return ServiceResponse<User>.Error("Usuario no existe");
        return ServiceResponse<User>.Success(user);
    }

    // Listar usuarios
    public async Task<ServiceResponse<IEnumerable<User>>> GetAllUsers()
    {
        var users = await _context.Users.AsNoTracking().ToListAsync();
        return ServiceResponse<IEnumerable<User>>.Success(users);
    }

    //Crear usuario
    public async Task<ServiceResponse<User>> CreateUser(User userCreate)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userCreate.Name) || string.IsNullOrWhiteSpace(userCreate.Lastname) ||
                string.IsNullOrWhiteSpace(userCreate.Dni) || string.IsNullOrWhiteSpace(userCreate.Email) ||
                string.IsNullOrWhiteSpace(userCreate.Phone))
                return ServiceResponse<User>.Error("Todos los campos son obligatorios");

            bool dniExist = await ExistsDni(userCreate.Dni);
            if (dniExist)
                return ServiceResponse<User>.Error("Usuario con ese documento ya existe");

            bool emailExist = await ExistsEmail(userCreate.Email);
            if (emailExist)
                return ServiceResponse<User>.Error("Usuario con ese email ya existe");

            userCreate.Name = userCreate.Name.Trim();
            userCreate.Lastname = userCreate.Lastname?.Trim();
            userCreate.Dni = userCreate.Dni.Trim();
            userCreate.Phone = userCreate.Phone.Trim();
            userCreate.Email = userCreate.Email.Trim();

            await _context.Users.AddAsync(userCreate);
            var result = await _context.SaveChangesAsync();

            if (result > 0)
                return ServiceResponse<User>.Success(userCreate, "Usuario creado con exito");

            return ServiceResponse<User>.Error("Problemas internos");
        }
        catch (Exception e)
        {
            return ServiceResponse<User>.Error("Problemas internos: " + e.Message);
        }
    }

    // Actualizar usuario
    public async Task<ServiceResponse<User>> UpdateUser(int id, User userUpdate)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(userUpdate.Name) || string.IsNullOrWhiteSpace(userUpdate.Lastname) ||
                string.IsNullOrWhiteSpace(userUpdate.Dni) || string.IsNullOrWhiteSpace(userUpdate.Email) ||
                string.IsNullOrWhiteSpace(userUpdate.Phone))
                return ServiceResponse<User>.Error("Todos los campos son obligatorios");

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return ServiceResponse<User>.Error("Usuario no existe");

            bool dniExist = await ExistsDni(userUpdate.Dni, id);
            if (dniExist)
                return ServiceResponse<User>.Error("Ese documento ya existe");

            bool emailExist = await ExistsEmail(userUpdate.Email, id);
            if (emailExist)
                return ServiceResponse<User>.Error("Ese email ya existe");

            user.Name = userUpdate.Name.Trim();
            user.Lastname = userUpdate.Lastname.Trim();
            user.Dni = userUpdate.Dni.Trim();
            user.Phone = userUpdate.Phone.Trim();
            user.Email = userUpdate.Email.Trim();
            await _context.SaveChangesAsync();
            return ServiceResponse<User>.Success(user, "Usuario modificado con exito");
        }
        catch (Exception e)
        {
            return ServiceResponse<User>.Error("Problemas internos: " + e.Message);
        }
    }

    // Eliminar usuario
    public async Task<ServiceResponse<User>> DeleteUser(int id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return ServiceResponse<User>.Error("Usuario no existe");

            var hasLoans = await _context.Loans.AnyAsync(l => l.UserId == user.Id);
            if (hasLoans)
                return ServiceResponse<User>.Error("No se puede eliminar, tiene préstamos a su nombre");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return ServiceResponse<User>.Success("Usuario eliminado con exito");
        }
        catch (Exception e)
        {
            return ServiceResponse<User>.Error("Problemas internos: " + e.Message);
        }
    }
}