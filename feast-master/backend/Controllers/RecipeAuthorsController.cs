using backend.Data.Repos;
using backend.Models;
using backend.Data.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;
[ApiController][Route("api/authors")]
public class RecipeAuthorsController(RecipeAuthorsRepo repo, UserManager<User> um) : ControllerBase{
    private readonly RecipeAuthorsRepo repo = repo;
    private readonly UserManager<User> um = um;

    [Authorize][HttpGet]
    public async Task<IActionResult> GetAuthorRecipes() {
        var user = await um.GetUserAsync(User);
        if(user is null || user.UserName is null) return NotFound();
        var recipes = await repo.GetAllAsync(user.UserName);
        if (recipes == null) return NotFound();
        var dto = recipes.Select(x => x.ToRecipeReadDto()).ToList();
        return Ok(dto);
    }
}
