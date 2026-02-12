using backend.Data.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using backend.Data.DTOs.Rating;

namespace backend.Controllers;
[ApiController] [Route("api/ratings")]
public class RatingsController (RatingsRepo repo, RecipesRepo recipesRepo, UserManager<User> um) : ControllerBase()
{
    private readonly RatingsRepo repo = repo;
    private readonly RecipesRepo recipesRepo = recipesRepo;
    private readonly UserManager<User> userManager = um;

    [Authorize] [HttpPost] public async Task<IActionResult> SaveRating([FromBody] CreateRatingDTO dto) {
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound("Kasutaja peab olema sisse logitud");
        if(!await recipesRepo.RecipeExists(dto.RecipeId)) return NotFound();
        var ratingExists = await repo.GetAsync(user.Id, dto.RecipeId);
        if (ratingExists != null) return BadRequest("Kasutaja on seda retsepti hinnanud");
        var result = await repo.CreateAsync(dto.RecipeId, dto.Stars, user.Id);
        return Ok(result);
    }

    [Authorize][HttpGet("recipe/{id:int}")] public async Task<ActionResult> GetUserRatingByRecipeId([FromRoute] int id){
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        var rating = await repo.GetAsync(user.Id, id);
        if (rating is null) return NotFound("Rating not found.");
        return Ok(rating);
    }

    [Authorize][HttpGet("user")] public async Task<ActionResult> GetRatingsByUserId(){
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        var ratings = await repo.GetAllAsync(user.Id);
        if (ratings is null) return NotFound("Rating not found.");
        return Ok(ratings);
    }
    [Authorize] [HttpPut("recipe/{recipeId:int}")] public async Task<ActionResult> EditRating([FromRoute] int recipeId, [FromBody] RatingEditDto dto){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();
        var newRating = await repo.UpdateRating(user.Id, recipeId, dto.NewRating);
        if (newRating is null) return NotFound();
        return Ok(newRating);
    }

    [HttpGet("recipe/{id}/average-rating")] public async Task<ActionResult> GetAverageRating([FromRoute] int id){
        var recipe = await recipesRepo.GetByIdAsync(id);
        if (recipe is null) return NotFound();
        var result = new RatingDetailsDto{
            Count = recipe.RatingsCount,
            AverageRating = recipe.AverageRating,
        }; 
        return Ok(result);
    }

    [Authorize][HttpDelete("recipe/{recipeId:int}")] public async Task<ActionResult> DeleteRating([FromRoute] int recipeId){
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound("Kasutaja peab olema sisse logitud");
        var recipe = await recipesRepo.GetByIdAsync(recipeId);
        if (recipe is null) return NotFound();
        var rating = await repo.GetAsync(user.Id, recipeId);
        if (rating == null) return BadRequest("Kasutaja ei ole seda retsepti hinnanud");
        var result = await repo.DeleteAsync(rating.Id);
        return Ok(result);
    }
}