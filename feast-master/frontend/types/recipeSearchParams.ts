export type RecipeSearchParams = {
    ingredients?: string[];
    preferences?: number[]; 
    sortBy: string;
    isAsc: boolean;
    usePantry: boolean;
    page: number
};