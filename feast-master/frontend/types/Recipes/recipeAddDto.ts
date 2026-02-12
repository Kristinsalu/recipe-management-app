import type { Ingredient } from "../ingredient"
import type { Preference } from "../preference"

export type RecipeAddDto = {
    title: string
    instructionsList: string[]
    ingredients: Ingredient[]
    preferences: number[]
    time: number
    isPublic: boolean
}