import type { PantryItem } from "./pantryItem"
import type { Recipe } from "./recipe"
export type User = {
    userName: string,
    firstName: string,
    lastname: string,
    pantry?: PantryItem[],
    email: string,
    favoriteRecipes?: Recipe[]
}