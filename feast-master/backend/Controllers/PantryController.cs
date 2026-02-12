using backend.Data.Repos;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;
[ApiController][Route("api/pantry")]
public class PantryController(PantryItemsRepo repo, UserManager<User> um) : ControllerBase()
{
    private readonly PantryItemsRepo repo = repo;
    private readonly UserManager<User> userManager = um;

    [Authorize][HttpGet] public async Task<IActionResult> Get(){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound(); 
        var pantry = await repo.GetByUsernameAsync(user.Id);
        if(pantry is null) return NotFound();
        return Ok(pantry);
    }

    [Authorize][HttpPost]
    public async Task<IActionResult> Create([FromBody] PantryItemCreateDto dto ){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        if (await repo.PantryItemExistsInDb(dto.Title, user))return Conflict();
        var pantryItem = new PantryItem{
            Title = dto.Title,
            Quantity = dto.Quantity,
            Unit = dto.Unit,
            UserId = user.Id
        };
        var result= await repo.SavePantryItemToDb(pantryItem);
        return CreatedAtAction(nameof(Create), new {result.Id}, result);
    }

    [Authorize][HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PantryItem pantryItem){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        PantryItem? updatedItem = await repo.UpdatePantryItem(id, pantryItem, user);
        if (updatedItem == null) return NotFound(); 
        return Ok(updatedItem);
    }

    [HttpDelete("{id}")][Authorize]
    public async Task<IActionResult> Delete(int id) {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        var pantryItem = await repo.DeleteById(id, user);
        return pantryItem ? NoContent() : NotFound();
    }

}
