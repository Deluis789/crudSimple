using CrudSimple.data;
using CrudSimple.repository;
using Microsoft.AspNetCore.Mvc;

namespace CrudSimple.Controller;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(UserRepository.Users);
    }
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = UserRepository.Users.FirstOrDefault(u => u.Id == id);

        if (user == null)
            return NotFound("Usuario no encontrado");

        return Ok(user);
    }
    [HttpPost]
    public IActionResult Post(User newUser)
    {
        newUser.Id = UserRepository.Users.Max(u => u.Id) + 1;
        UserRepository.Users.Add(newUser);
        return Ok(newUser);
    }

    // 🔹 UPDATE
    [HttpPut("{id}")]
    public IActionResult Update(int id, User updatedUser)
    {
        var user = UserRepository.Users.FirstOrDefault(u => u.Id == id);

        if (user == null)
            return NotFound("Usuario no existe");

        user.Name = updatedUser.Name;
        user.Email = updatedUser.Email;

        return Ok(user);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = UserRepository.Users.FirstOrDefault(u => u.Id == id);

        if (user == null)
            return NotFound("Usuario no existe");

        UserRepository.Users.Remove(user);

        return Ok("Eliminado correctamente");
    }
}
