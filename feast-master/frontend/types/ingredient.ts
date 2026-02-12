import type { Unit } from "./pantryItem"

export type Ingredient = {
    recipeId: number,
    id: number,
    title: string,
    quantity: number
    unit: Unit
}