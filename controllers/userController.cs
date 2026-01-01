using Microsoft.AspNetCore.Mvc;

namespace metadata.Api.controllers;

[ApiController]
[Route("api/[controller]")]
public class userController: Controller
{
     // GET api/user
     [HttpGet("get")]
     public async Task GetUser()
     {
         var userService = new Service.userService();
         await userService.GetUser();
     }
     // POST api/user
     [HttpPost("post")]
     public async Task CreateUser ([FromBody] User user)
     {
         var userService = new Service.userService();
         await userService.Create();
     }
     
     //Put api/user
     [HttpPut("put/{id}")]
     public async Task UpdateUser (int id, [FromBody] User user)
        {
            var userService = new Service.userService();
            await userService.Update(id, user);
        }
    
     //Delete api/user
     [HttpDelete("delete/{id}")]
     public async Task DeleteUser (int id)
        {
            var userService = new Service.userService();
            await userService.Delete(id);
        }
     
     public class User
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }
        
        
        
    
}