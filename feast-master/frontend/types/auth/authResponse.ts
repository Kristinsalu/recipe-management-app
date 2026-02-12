import type { Recipe } from "../recipe"

export type AuthResponse = {
    userName: string,
    firstName: string,
    lastName: string,
    email: string,
    token: string,
    favoriteRecipes: Recipe[]
}