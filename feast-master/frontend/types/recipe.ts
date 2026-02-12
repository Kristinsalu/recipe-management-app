import type { Ingredient } from "./ingredient"
import type { Preference } from "./preference"

export type Recipe = {
    id: number
    title: string
    slug: string
    instructionsList: string[]
    ingredients: Ingredient[]
    preferences: Preference[]
    ratingsCount: number
    likesCount: number
    rating: number
    time: number
    authorUsername: string
    isPublic: boolean
}