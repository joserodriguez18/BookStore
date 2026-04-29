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
    
    // Para el mensaje de error del catch
    private ServiceResponse<T> Error<T>(string msg)
    {
        return new ServiceResponse<T>()
        {
            Success = false,
            Message = msg
        };
    }

    // Preguntar si ya existe el dni
    private async Task<bool> ExistsDni(string dni)
    {
        return await _context.Users.AnyAsync(o => o.Dni == dni);
    }
    
    // Preguntar si ya existe el email
    private async Task<bool> ExistsEmail(string email)
    {
        return await _context.Users.AnyAsync(o => o.Email == email);
    }
    
    // Listar usuarios
    public async Task<ServiceResponse<IEnumerable<User>>> GetAllUsers()
    {
        var users = await _context.Users.AsNoTracking().ToListAsync();
        return new ServiceResponse<IEnumerable<User>>()
        {
            Success = true,
            Data = users,
        };
    }

    //Crear usuario
    public async Task<ServiceResponse<User>> CreateUser(User userCreate)
    {
        try
        {
            bool dniExist = await ExistsDni(userCreate.Dni);
            if (dniExist)
                return Error<User>("Usuario con ese documento ya existe");
            
            bool emailExist = await ExistsEmail(userCreate.Email);
            if (emailExist)
                return Error<User>("Usuario con ese email ya existe");
            await _context.Users.AddAsync(userCreate);
            var result = await _context.SaveChangesAsync();
            if (result > 0)
            {
                return new ServiceResponse<User>()
                {
                    Success = true,
                    Data = userCreate,
                    Message = "Usuario creado con exito"
                };
            }
            return Error<User>("Problemas internos");
        }
        catch (Exception e)
        {
            return Error<User>("Problemas internos" + e.Message);
        }
    }

    // Eliminar usuario
    public async Task<ServiceResponse<User>> DeleteUser(int id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return new ServiceResponse<User>()
                {
                    Success = false,
                    Message = "Usuario no existe"
                };

            var hasLoans = await _context.Loans.AnyAsync(l => l.UserId == user.Id);
            if (hasLoans)
                return new ServiceResponse<User>()
                {
                    Success = false,
                    Message = "No se puede eliminar, tiene préstamos a su nombre"
                };
            
            _context.Users.Remove(user);
            await _context.SaveChangesAsync(); 
            return new ServiceResponse<User>()
            {
                Success = true,
                Message = "Usuario eliminado con exito"
            };
        }
        catch (Exception e)
        {
            return Error<User>("Problemas internos" + e.Message);
        }
    }
    
    // Actualizar usuario
    public async Task<ServiceResponse<User>> UpdateUser(int id, User userUpdate)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return new ServiceResponse<User>()
                {
                    Success = false,
                    Message = "Usuario no existe"
                };
            
            bool dniExist = await _context.Users.AnyAsync(us => us.Dni == userUpdate.Dni && us.Id != id);
            if (dniExist)
                return new ServiceResponse<User>()
                {
                    Success = false,
                    Message = "Ese documento ya existe"
                };
            
            bool emailExist = await _context.Users.AnyAsync(us => us.Email == userUpdate.Email && us.Id != id);
            if (emailExist)
                return new ServiceResponse<User>()
                {
                    Success = false,
                    Message = "Ese email ya existe"
                };
            
            user.Name = userUpdate.Name;
            user.Lastname = userUpdate.Lastname;
            user.Dni = userUpdate.Dni;
            user.Phone = userUpdate.Phone;
            user.Email = userUpdate.Email;
            await _context.SaveChangesAsync();
                return new ServiceResponse<User>()
                {
                    Success = true,
                    Data = user,
                    Message = "Usuario modificado con exito"
                };
        }
        catch (Exception e)
        {
            return Error<User>("Problemas internos" + e.Message);
        }
    }
}