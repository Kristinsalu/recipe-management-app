<template>
    <h1 class="text-center text-3xl">Muuda retsepti</h1>
    <RecipeEdit :recipeId="recipeId" />
</template>

<script setup lang="ts">
import type { Recipe } from '~/types/recipe';

const route = useRoute(); 
const recipeId = Number(route.params.id);
// const { data: recipe } = await useAPIClientSide<Recipe>(() => `recipes/${recipeId}/edit`);
</script>