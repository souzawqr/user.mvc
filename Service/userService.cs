using metadata.Api.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace metadata.Api.Service;
using metadata.Api.infrastructure;

public class userService
{ 
    private readonly dbcontext _context;
    public userService(dbcontext context)
    { 
        _context = context;
    }
    
    public async Task<IActionResult> Create() //Command
    {
        var newUser = new User();
        try
        { 
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return new OkResult();
        }
        catch (Exception e)
        {
                Console.WriteLine(e);
                throw;
        }
    }
    public async Task<IActionResult> GetUser() //Query
    {
        try
        { 
            var users = await _context.Users.ToListAsync();
            return new OkObjectResult(users);
        }
        catch (Exception e)
        {
                Console.WriteLine(e);
                throw;
        }
      
    }
    
    
    public userService()
    {
    }
    public userService(int id, string password, string name, string email)
    {
    }

    
    
}