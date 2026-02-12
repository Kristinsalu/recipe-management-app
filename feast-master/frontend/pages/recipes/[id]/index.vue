<template>
    <RecipeView v-if="recipe" :recipe="recipe"/>
</template>

<script setup lang="ts">
import type { Recipe } from '~/types/recipe';

const route = useRoute(); 
const recipeId = Number(route.params.id);
const { data: recipe } = await useAPI<Recipe>(() => `recipes/${recipeId}`);
</script>
