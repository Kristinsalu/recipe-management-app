<template>
    <div v-if="recipe" class="bg-white text-fDarkText rounded-lg shadow-lg flex sm:flex-row flex-col p-3">
        <div class="sm:w-1/3 mb-2 sm:mb-0 flex-shrink-0 ">
            <RecipeImage :recipe="recipe" class="object-cover rounded-lg aspect-[1/1] w-full" />
        </div>
        <div class="ml-4 flex flex-col grow relative">
            <div class="flex">
                <div class="flex grow">
                    <h2 class="text-base sm:text-lg md:text-xl font-bold mb-2">
                        <NuxtLink :to="`/recipes/${recipe.id}`" class="text-green-800 hover:underline">
                            {{ recipe.title }}
                        </NuxtLink>
                    </h2>
                </div>
                <div class="flex justify-end items-start">
                    <RecipeLikes class="text-rose-400" :recipe="recipe"/>
                </div>
            </div>
            <div class="flex space-x-1.5 md:space-x-4 mb-2">
                <p class="text-stone-700">❤ {{ recipe.likesCount }}</p>
                <p>|</p> 
                <div class="flex space-x-2">
                    <span>
                        <span v-for="n in 5" :key="n" class="text-yellow-500">
                            {{ n <= recipe?.rating ? '★' : '☆' }}
                        </span>
                    </span>
                    <p v-if="recipe?.ratingsCount">({{ recipe.ratingsCount }})</p>
                </div>
                <p>|</p>
                <p>⏲ {{ recipe.time }} min</p>
            </div>
            <RecipePreferences v-if="recipe.preferences.length > 0" :preferences="recipe.preferences" size="xs" :max="3"/>
            <ul v-if="recipe.ingredients" class="list-disc pl-5 mb-px mt-2">
                <li v-for="ingredient in recipe.ingredients.slice(0, 3)" :key="ingredient.id">
                {{ ingredient.title }} - {{ ingredient.quantity }} {{ Unit[ingredient.unit] }}
                </li>
            </ul>
            <div v-if="user" class="flex mt-auto justify-end">
                <span class="inline-block align-bottom">Autor: {{ recipe.authorUsername }}</span>
                <div v-if="recipe.authorUsername == user.userName" class="ml-2 text-stone-700"> 
                    <UIcon v-if="!recipe.isPublic" class="w-5 h-5" name="i-heroicons-lock-closed-16-solid"/>
                    <UIcon v-else class="w-5 h-5" name="i-heroicons-lock-open-16-solid"/>
                </div>
            </div>
        </div>
    </div>
    <p v-else>Laen retsepti</p>
</template>

<script setup lang="ts">
import { Unit } from '~/types/pantryItem';
import type { Recipe } from '~/types/recipe';
const props = defineProps<{recipe: Recipe}>();
const user = useAuthStore().getUser;
</script>