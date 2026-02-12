using backend.Data.DTOs.User;
using backend.Data.Mappers;
using backend.Models;
using backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;
[ApiController][Route("api/accounts")]
public class AccountsController(UserManager<User> um, ITokenService ts, SignInManager<User> sm,  IImageService ims) : ControllerBase
{
    private readonly UserManager<User> userManager = um;
    private readonly SignInManager<User> signInManager = sm ;
    private readonly ITokenService tokenService = ts;
    private readonly IImageService imageService = ims;

    [HttpPost("change-email")][Authorize]
    public async Task<IActionResult> InitiateEmailChange([FromBody] EmailChangeDto dto){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized("Kasutaja puudub.");
        var token = await userManager.GenerateChangeEmailTokenAsync(user, dto.NewEmail!);
        return Ok(new { ConfirmationToken = token });
    }

    [HttpPost("confirm-email")][Authorize]
    public async Task<IActionResult> ConfirmEmailChange([FromBody] ConfirmEmailChangeDto dto){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();
        var result = await userManager.ChangeEmailAsync(user, dto.NewEmail!, dto.ConfirmationToken!);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok("Email has been changed successfully.");
    } 

    [HttpPost("change-password")][Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.GetUserAsync(User); 
        if (user is null) return Unauthorized();
        var result = await userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword!, changePasswordDto.NewPassword!);
        if (!result.Succeeded)  return BadRequest(result.Errors);            
        return Ok("Password changed successfully.");
    }
    [HttpPost("register")] public async Task<IActionResult> Register([FromBody] RegisterDto dto){
        try{
            if(!ModelState.IsValid) return BadRequest(ModelState);
            var appUser = new User{
                UserName = dto.UserName,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
            };
            var createdUser = await userManager.CreateAsync(appUser, dto.Password!);
            if(createdUser.Succeeded){
                var roleResult = await userManager.AddToRoleAsync(appUser, "User");
                if(roleResult.Succeeded) return Ok(
                    new NewUserDto{ 
                        UserName = appUser.UserName,
                        FirstName = appUser.FirstName, 
                        LastName = appUser.LastName, 
                        Email = appUser.Email, 
                        Token = tokenService.CreateToken(appUser)
                    }
                );
                return StatusCode(500, roleResult.Errors);
            }
            return BadRequest(createdUser.Errors); 
        }   
        catch(Exception e){
            return StatusCode(500, e.Message);
        } 
    } 

    [HttpPost("login")] public async Task<IActionResult> Login(LoginDto dto){
        if(!ModelState.IsValid) return BadRequest(ModelState);
        var user = await userManager.Users.Include(x => x.FavoriteRecipes).FirstOrDefaultAsync(x => x.UserName == dto.UserName);
        if(user == null) return Unauthorized("Sellise e-posti aadressiga kasutaja puudub.");
        var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password!, false);
        if(!result.Succeeded) return Unauthorized("Vale parool.");
        var favoriteRecipes = user.FavoriteRecipes?.Select(r => r.ToRecipeReadDto()).ToList() ?? [];
        return Ok( new NewUserDto{ 
            UserName = user.UserName,
            FirstName = user.FirstName, 
            LastName = user.LastName, 
            Email = user.Email, 
            Token = tokenService.CreateToken(user),
            FavoriteRecipes = favoriteRecipes
        });
    }

    [HttpPost("update-profile-image")] [Authorize] [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateProfilePicture(IFormFile file){
        if (file == null || file.Length == 0) return BadRequest("File was not sent or was null.");
        
        var user = await userManager.GetUserAsync(User);
        if(user is null) return Unauthorized();
        if(user.UserName is null) return NotFound("User must have an username.");
        
        var uploadsFolder =  Environment.GetEnvironmentVariable("IMAGES_FOLDER");
        if(uploadsFolder is null) return StatusCode(500, "Environment is missing variable IMAGES_FOLDER.");
        
        var directory = Path.Combine(uploadsFolder, "profile-pictures");
        string result = await imageService.SaveAsWebpAsync(directory, file, user.UserName);
        if (result != "Success") return StatusCode(500, result);
        return Ok();
    }

    [HttpGet("profile-picture")][Authorize] public async Task<IActionResult> GetProfilePicture(){
        var user = await userManager.GetUserAsync(User);
        if(user is null) return Unauthorized();
        if(user.UserName is null) return NotFound("Kasutajal peab olema kasutajanimi.");

        var folder = Environment.GetEnvironmentVariable("IMAGES_FOLDER");
        if(folder is null) return StatusCode(500, "Environment is missing variable IMAGES_FOLDER.");
        if (!Directory.Exists(folder) ) return StatusCode(500, $"Folder {folder} missing.");
        var filePath = Path.Combine(folder, "profile-pictures", user.UserName + ".webp");

        if (!System.IO.File.Exists(filePath)) {
            var fallback = Path.Combine(folder, "image-not-found.webp");
            if (System.IO.File.Exists(fallback)) return File(System.IO.File.ReadAllBytes(fallback), "image/webp");
            return NotFound("Image not found.");
        }

        var imageBytes = System.IO.File.ReadAllBytes(filePath);
        return File(imageBytes, "image/webp");
    }

    [HttpGet("check-username/{username}")]
    public async Task<IActionResult> CheckUsername(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            return BadRequest("Kasutajanimi on kohustuslik.");
        }

        var userExists = await userManager.Users.AnyAsync(u => u.UserName == username);

        if (userExists)
        {
            return Ok(new { isUnique = false });
        }

        return Ok(new { isUnique = true }); 
    }
}
