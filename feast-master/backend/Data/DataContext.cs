using backend.Controllers;
using backend.Data.DTOs.Recipe;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class DataContext(DbContextOptions options) : IdentityDbContext<User>(options)
{
    public DbSet<Recipe> Recipes{ get; set; }
    public DbSet<Preference> Preferences{ get; set; }
    public DbSet<RecipePreference> RecipePreferences { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients {get; set;}
    public DbSet<FavoriteRecipe> FavoriteRecipes {get; set;}
    public DbSet<PantryItem> PantryItems {get; set;}
    public DbSet<Rating> Ratings {get; set;}	
    public DbSet<RecipeAuthor> RecipeAuthors {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Recipe>().Property( x => x.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<RecipePreference>().Property( x => x.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<Preference>().Property( x => x.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<PantryItem>().Property( x => x.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<Rating>().Property( x => x.Id).ValueGeneratedOnAdd();

        modelBuilder.Entity<Rating>()
        .HasIndex(r => new { r.UserId, r.RecipeId })
        .IsUnique();

        modelBuilder.Entity<Recipe>()
        .HasMany(e => e.Fans)
        .WithMany(e => e.FavoriteRecipes)
        .UsingEntity<FavoriteRecipe>();

        modelBuilder.Entity<Recipe>()
        .HasOne(r => r.Author)
        .WithMany(u => u.Recipes)
        .HasForeignKey(r => r.AuthorUsername)
        .HasPrincipalKey(u => u.UserName);

        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Preferences)
            .WithMany(p => p.Recipes)
            .UsingEntity<RecipePreference>();

        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole{Name = "User", NormalizedName = "USER"}
        );   
        
        modelBuilder.Entity<User>().HasData(
            new User{
                Id = "4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74",
                UserName = "feast",
                NormalizedUserName = "FEAST",
                Email = "rihanna@gmail.com",
                FirstName = "Tiim",
                LastName = "FEAST",
                PasswordHash = "AQAAAAIAAYagAAAAELA/hDQE4ow4eYOTbyxrEIm/+g/HbTkvpT//EIWwFi83lUNcDli7kHiWp7a/UZhOAQ==" //    tugevParool123#
            },
            new User{
                Id = "4b0d0528-8e4c-4a01-9c08-poiuytreqwas",                                
                UserName = "maasikamoos",
                NormalizedUserName = "MAASIKAMOOS",
                Email = "mari@gmail.com",
                FirstName = "Mari",
                LastName = "Maasikas",
                PasswordHash = "AQAAAAIAAYagAAAAELA/hDQE4ow4eYOTbyxrEIm/+g/HbTkvpT//EIWwFi83lUNcDli7kHiWp7a/UZhOAQ==" //    tugevParool123#
            }
        );

        modelBuilder.Entity<Recipe>().HasData(
            new Recipe {
                Id = 1,
                Title = "Lihapallid tomatikastmes",
                Slug = "lihapallid-tomatikastmes",
                InstructionsList = ["Keeda kaste"],
                Time = 50,
                AuthorUsername = "feast",
                IsPublic = true
            },
            new Recipe {
                Id = 2,
                Title = "Caesari salat",
                Slug = "caesari-salat",
                InstructionsList = [
                    "Võta kana",
                    "Pese köögiviljad",
                    "Riivi juustu",
                    "Lõigu koostisosad"
                    ],
                Time = 30,
                AuthorUsername = "feast",
                IsPublic = false
            },
            new Recipe {
                Id = 3,
                Title = "Mannavaht",
                Slug = "mannavaht",
                InstructionsList = [
                    "Keeda manna",
                    "Lisa piim"
                    ],
                Time = 20,
                AuthorUsername = "feast",
                IsPublic = true
            },
            new Recipe 
            {
                Id = 4,
                Title = "Eriti krõbeda krõbedikuga õunakook koos ise tehtud pistaatsiamaitselise jäätisega",
                Slug = "ounakook",
                InstructionsList =
                [
                    "Korja rohkelt õunu, eriti head on need, mis on augustis ilusa ilma ajal küpsenud.",
                    "Leia endale paar nuga ja hakka mõlema käega hakkima."
                ],
                Time = 120,
                AuthorUsername = "maasikamoos",
                IsPublic = false
            },
            new Recipe {
                Id = 5,
                Title = "Kana tikka masala",
                Slug = "kana-tikka-masala",
                InstructionsList = [
                    "Sega maitsesegu valmis",
                    "Prae kanafilee tükid",
                    ],
                Time = 50,
                AuthorUsername = "maasikamoos",
                IsPublic = true
            }
        );

    
        modelBuilder.Entity<Preference>().HasData(
            new Preference{
                Id = 1,
                Value = "vegan",
                Label = "vegan"
            },
            new Preference{
                Id = 2,
                Value = "vegetarian",
                Label = "taimetoit"
            },
            new Preference{
                Id = 3,
                Value = "noLactose",
                Label = "laktoosivaba"
            },
            new Preference{
                Id = 4,
                Value = "noGluten",
                Label = "gluteenivaba"
            },
            new Preference{
                Id = 5,
                Value = "noFish",
                Label = "ilma kalata"
            },
            new Preference{
                Id = 6,
                Value = "noSeafood",
                Label = "ilma mereandideta"
            },
            new Preference{
                Id = 7,
                Value = "noCitrus",
                Label = "ilma tsitruselisteta"
            },
            new Preference{
                Id = 8,
                Value = "noNuts",
                Label = "ilma pähkliteta"
            },
            new Preference{
                Id = 9,
                Value = "noDairy",
                Label = "ilma piimatoodeteta"
            },
            new Preference{
                Id = 10,
                Value = "noWheat",
                Label = "ilma nisuta"
            },
            new Preference{
                Id = 11,
                Value = "noSoy",
                Label = "ilma sojata"
            }
        );
    
        var recipePreferencesData = new (int RecipeId, int PreferenceId)[]{
            (1, 5),
            (1, 6),
            (1, 7),
            (1, 8),
            (1, 11),
            (2, 5),
            (2, 6),
            (2, 8),
            (2, 11),
            (3, 2),
            (3, 5),
            (3, 6),
            (3, 7),
            (3, 8),
            (3, 11),
            (4, 2),
            (4, 5),
            (4, 6),
            (4, 7),
            (4, 11),
            (5, 4),
            (5, 5),
            (5, 6),
            (5, 8),
            (5, 10),
            (5, 11),
        };
        var recipePreferences = new List<RecipePreference>();

        for (int i = 0; i < recipePreferencesData.Length; i++) {
            recipePreferences.Add(new RecipePreference
            {
                Id = i + 1,
                RecipeId = recipePreferencesData[i].RecipeId,
                PreferenceId = recipePreferencesData[i].PreferenceId
            });
        }

        modelBuilder.Entity<RecipePreference>().HasData(recipePreferences);

        modelBuilder.Entity<FavoriteRecipe>().HasData(
            new FavoriteRecipe { Id = 1, RecipeId = 1, UserId = "4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74" },
            new FavoriteRecipe { Id = 2, RecipeId = 2, UserId = "4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74" },
            new FavoriteRecipe { Id = 3, RecipeId = 1, UserId = "4b0d0528-8e4c-4a01-9c08-poiuytreqwas" }
        );

        modelBuilder.Entity<RecipeAuthor>().HasData(
            new RecipeAuthor { Id = 1, RecipeId = 1, Username = "mustikamoos" },
            new RecipeAuthor { Id = 2, RecipeId = 2, Username = "feast" },
            new RecipeAuthor { Id = 3, RecipeId = 3, Username = "feast" },
            new RecipeAuthor { Id = 4, RecipeId = 4, Username = "feast" },
            new RecipeAuthor { Id = 5, RecipeId = 5, Username = "feast" }
        );

        modelBuilder.Entity<Rating>().HasData(
            new Rating { Id = 1, RecipeId = 1, UserId = "4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74", Stars = 4},
            new Rating { Id = 2, RecipeId = 2, UserId = "4b0d0528-8e4c-4a01-9c08-poiuytreqwas", Stars = 5},
            new Rating { Id = 3, RecipeId = 1, UserId = "4b0d0528-8e4c-4a01-9c08-poiuytreqwas", Stars = 1}
        );

        modelBuilder.Entity<PantryItem>().HasData(
            new PantryItem{
                Id = 1,
                Title = "Karri",
                Quantity = 50, 
                Unit = Unit.g,
                UserId = "4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74"
            },
            new PantryItem{
                Id = 2,
                Title = "Piim",
                Quantity = 500, 
                Unit = Unit.ml,
                UserId = "4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74"
            },
            new PantryItem{
                Id = 3,
                Title = "Või",
                Quantity = 200, 
                Unit = Unit.g,
                UserId = "4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74"
            }
        );

        modelBuilder.Entity<RecipeIngredient>().HasData(
            new RecipeIngredient{
                Id = 1,
                Title = "Karri",
                Quantity = 50, 
                Unit = Unit.g,
                RecipeId = 1
            },
            new RecipeIngredient{
                Id = 2,
                Title = "Piim",
                Quantity = 500, 
                Unit = Unit.ml,
                RecipeId = 1
            },
            new RecipeIngredient{
                Id = 3,
                Title = "Või",
                Quantity = 200, 
                Unit = Unit.g,
                RecipeId = 4,
            },
                new RecipeIngredient{
                Id = 4,
                Title = "Karri",
                Quantity = 50, 
                Unit = Unit.g,
                RecipeId = 5
            },
            new RecipeIngredient{
                Id = 5,
                Title = "Piim",
                Quantity = 500, 
                Unit = Unit.ml,
                RecipeId = 5
            },
            new RecipeIngredient{
                Id = 6,
                Title = "Hakkliha",
                Quantity = 500, 
                Unit = Unit.g, 
                RecipeId = 1
            },
            new RecipeIngredient{
                Id = 7,
                Title = "Muna",
                Quantity = 1, 
                Unit = Unit.tk,
                RecipeId = 1
            },
            new RecipeIngredient{
                Id = 8,
                Title = "Tomatipasta",
                Quantity = 100, 
                Unit = Unit.g,
                RecipeId = 1
            }
        );

        
    }
}

