using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data.Repos
{
    public class PantryItemsRepo(DataContext context)
    {
        private readonly DataContext context = context;
        public async Task<PantryItem> SavePantryItemToDb(PantryItem pantryItem){
            context.Add(pantryItem);
            await context.SaveChangesAsync();
            return pantryItem;
        }
        public async Task<PantryItem?> GetPantryItemById(int id, User user) => 
            await context.PantryItems
                .Where(x => x.UserId == user.Id)
                .FirstOrDefaultAsync(x => x.Id ==id);
        public async Task<List<PantryItem>?> GetByUsernameAsync(string userId) =>
            await context.PantryItems
                .Where(x => x.UserId == userId)
                .ToListAsync();

        public async Task<PantryItem?> UpdatePantryItem(int id, PantryItem pantryItem, User user){
            bool isIdMatch= id == pantryItem.Id;
            bool pantryItemExists= await PantryItemExistsInDb(id, user);

            if (!isIdMatch || !pantryItemExists) return null;
            context.Update(pantryItem);

            try{
                await context.SaveChangesAsync();
                return pantryItem;
            }
            catch (Exception) {
                return null;
            }
        }

        public async Task<bool> DeleteById(int id, User user) {
            PantryItem? pantryItemInDb = await GetPantryItemById(id, user);
            if (pantryItemInDb is null) return false;
            context.Remove(pantryItemInDb);
            try{
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception) {
                return false;
            }
        }
        public async Task<bool> PantryItemExistsInDb(int id, User user) => await context.PantryItems!
            .Where(x => x.UserId == user.Id)
            .AnyAsync(x => x.Id == id);
        public async Task<bool> PantryItemExistsInDb(string title, User user) => await context.PantryItems!
            .Where(x => x.UserId == user.Id)
            .AnyAsync(x=> x.Title == title);
    }
}