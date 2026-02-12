using backend.Data.DTOs.Recipe;
using backend.Data.Mappers;
using backend.Data.Repos;
using backend.Helper;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SixLabors.ImageSharp;
using backend.Services.Interfaces;

namespace backend.Controllers;
[ApiController][Route("api/recipes")]
public class RecipesController(RecipesRepo repo, UserManager<User> um, IImageService ims) : ControllerBase()
{
    private readonly RecipesRepo repo = repo;
    private readonly UserManager<User> userManager = um;
    private readonly IImageService imageService = ims;

    [HttpGet]   
    public async Task<IActionResult> GetAll([FromQuery]QueryObject query){
        // näidis:  http://localhost:5285/recipes?ingredients=apelsin%2Ckoor%2Credis&preferences=noGluten%2CnoCitrus%2CnoWheat&sortBy=title&isAsc=true 
        var user = await userManager.GetUserAsync(User);
        var recipes = await repo.Get(query, user);
        var dto = recipes.Select(x => x.ToRecipeReadDto()).ToList();
        return Ok(dto);
    } 

    [HttpGet("{id:int}")] public async Task<IActionResult> Get([FromRoute]int id){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var recipe = await repo.GetByIdAsync(id);
        if(recipe is null) return NotFound();
        return Ok(recipe.ToRecipeReadDto());
    } 
    [HttpGet("{id:int}/update-initial")] public async Task<IActionResult> GetInitialDataForUpdate([FromRoute] int id){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var recipe = await repo.GetByIdAsync(id);
        if(recipe is null) return NotFound();
        return Ok(recipe.ToRecipeAddDto());
    } 

    [HttpGet("recipe-image/{id:int}")] public async Task<IActionResult> GetRecipeImage(int id) {
        var imagesFolder = Environment.GetEnvironmentVariable("IMAGES_FOLDER");
        if(imagesFolder is null) return StatusCode(500, "Environment is missing variable IMAGES_FOLDER.");
        var uploadsFolder = Path.Combine(imagesFolder, "recipe-pictures");

        var recipe = await repo.GetByIdAsync(id);
        if (recipe == null)
            return NotFound($"Retsepti ID-ga {id} ei leitud.");

        var fileName = recipe.Slug + ".webp";
        var filePath = Path.Combine(uploadsFolder, fileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound($"Retsepti pilti ei leitud: {filePath}");

        // Tagasta pilt vastusena
        var fileStream = System.IO.File.OpenRead(filePath);
        return File(fileStream, "image/webp");
    }

    [HttpPost("upload-recipe-image/{id:int}")][Authorize][Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadRecipeImage(IFormFile file, [FromRoute] int id){
        if (file == null || file.Length == 0)
            return BadRequest("File was not sent or was null.");

        var recipe = await repo.GetByIdAsync(id);
        if (recipe is null) return NotFound($"Recipe with id {id} doesn't exist.");

        var imagesFolder = Environment.GetEnvironmentVariable("IMAGES_FOLDER");
        if(imagesFolder is null) return StatusCode(500, "Environment is missing variable IMAGES_FOLDER.");
        var uploadsFolder = Path.Combine(imagesFolder, "recipe-pictures");
        
        string result = await imageService.SaveAsWebpAsync(uploadsFolder, file, recipe.Slug);
        if (result != "Success") return StatusCode(500, result);
        return Ok();  
    }  
    [HttpPost][Authorize] public async Task<IActionResult> AddRecipe([FromBody] RecipeAddDto dto) {
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if(user is null || user.UserName is null) return NotFound();
        var recipeExists = await repo.RecipeExistsString(dto.Title);
        if(recipeExists) return Conflict();
        var newRecipe = await repo.Create(dto, user.UserName);
        if(newRecipe is null) return BadRequest();
        return Ok(newRecipe.ToRecipeReadDto());
    }
    [HttpPut("{id:int}")][Authorize] public async Task<IActionResult> UpdateRecipe(int id, [FromBody] RecipeAddDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (!await repo.RecipeExists(id)) return NotFound($"Recipe with ID {id} not found.");
        var updated = await repo.UpdateAsync(id, dto);
        if (!updated) return BadRequest("Recipe could not be updated.");
        return Ok($"Recipe with ID {id} successfully updated.");
    }
    //pildi kustutamiseks eraldi meetod ja ühendada see retsepti kustutamisega
    [HttpDelete("{id:int}")][Authorize] public async Task<IActionResult> DeleteRecipe(int id) {
        var recipe = await repo.DeleteAsync(id);
        return recipe != null ? NoContent() : NotFound();
    }
}

