using backend.Data.Mappers;
using backend.Data.Repos;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;
[ApiController] [Route("api/favorite-recipes")]
public class FavoriteRecipesController(FavoriteRecipesRepo repo, RecipesRepo recipesRepo, UserManager<User> um)  : ControllerBase
{
    private readonly FavoriteRecipesRepo repo = repo;
    private readonly RecipesRepo recipesRepo = recipesRepo;
    private readonly UserManager<User> userManager = um;

    [Authorize] [HttpPost("{id:int}/toggle-like")] public async Task<IActionResult> ToggleRecipeLike([FromRoute] int id) {
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        var recipe = await recipesRepo.GetByIdAsync(id);
        if (recipe is null) return NotFound();

        var favoriteRecipe= await repo.GetAsync(user.Id, recipe.Id);
        if(favoriteRecipe is null) await repo.CreateAsync(user.Id, recipe.Id);
        else await repo.DeleteAsync(favoriteRecipe.Id);

        return Ok();
    }

    [Authorize] [HttpGet] public async Task<ActionResult> GetAll(){
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        var favoriteRecipes = await repo.GetAllAsync(user.Id);
        if(favoriteRecipes is null) return NotFound();
        return Ok(favoriteRecipes.Select(x => x.ToRecipeReadDto()).ToList());
    }

    [Authorize] [HttpGet("{id:int}/is-liked")] public async Task<ActionResult> GetByRecipeId([FromRoute] int id){
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        var favoriteRecipe = await repo.GetAsync(user.Id, id);
        if(favoriteRecipe is null) return Ok(false);
        return Ok(true);
    }
}