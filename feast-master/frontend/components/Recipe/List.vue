<template>
    <div ref="el" class="grid xl:grid-cols-2 2xl:grid-cols-3 gap-4 mt-4">
        <SearchRecipe v-for="recipe in recipes" :key="recipe.id" :recipe="recipe"/>
    </div>
</template>

<script setup lang="ts">
import type { Recipe } from '~/types/recipe';
const props = defineProps<{ recipes: Recipe[] }>();
</script>