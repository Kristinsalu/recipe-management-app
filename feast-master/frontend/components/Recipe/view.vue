<template>
  <div v-if="recipe" @click="closeDropdown" class="bg-white text-fDarkText rounded-lg shadow-lg flex lg:flex-row flex-col p-4 space-x-4">
    <div class="lg:w-1/3 mb-4 lg:mb-0 flex-shrink-0">
      <RecipeImage :recipe="recipe" class="object-cover rounded-lg  w-full"/>
    </div>
    <div class="flex-grow flex flex-col ">
      <div class="flex">
        <div class="flex flex-grow">
          <h2 class="text-2xl font-bold">{{ recipe.title }} </h2>
        </div>        
        <div v-if="showDeleteModal" class="fixed inset-0 bg-gray-900 bg-opacity-75 flex items-center justify-center z-50">
          <div class="bg-fLightBrown rounded-lg shadow-lg p-6 w-1/3">
            <h2 class="mb-4 text-lg font-bold text-center text-white">Kas oled kindel, et soovid selle retsepti jäädavalt kustutada?</h2>
            <div class="flex justify-center">
              <UButton @click="cancelDelete" class="mr-2">Tühista</UButton>
              <UButton @click="confirmDelete(selectedItemId)" class="bg-red-500 text-white">Kustuta retsept</UButton>
            </div>
          </div>
        </div>
        <div class="ml-4 flex justify-end items-start">
          <RecipeLikes class="text-rose-400" :recipe="recipe"/>
          <div class="relative">
            <!-- Dropdown parent -->
            <button v-if="currentUser && recipe.authorUsername == currentUser.userName" @click.stop="toggleDropdown()">
              <UIcon class="w-8 h-8 text-stone-700" name="i-heroicons-ellipsis-vertical-16-solid"/>
            </button>
            <!-- Dropdown -->
            <ul v-if="openDropdown" class="absolute -translate-x-32 left-0 mt-1 bg-gray-100 text-gray-800 shadow-lg rounded-md py-2 w-44 transition-opacity duration-200 z-10">
              <li class="px-4 py-2 hover:bg-gray-200 rounded-md ">
                <NuxtLink :to="`/recipes/${recipe.id}/edit`" class="block w-full">Muuda</NuxtLink>
              </li>
              <li class="px-4 py-2 hover:bg-gray-200 rounded-md ">
                  <NuxtLink class="block w-full cursor-pointer" @click="confirmDeleteRequest(recipe.id)">Kustuta</NuxtLink>
              </li>
            </ul>
          </div>
        </div>
      
      </div>
      <div class="space-y-4">
        <RecipeRating class="mt-2" :recipe="recipe" />
        <RecipePreferences :preferences="recipe.preferences" size="md"/>        
        <div class="flex md:flex-row flex-col gap-4">
          <div class="md:w-[30%]">
            <h3 class="font-bold mt-2">Koostisosad:</h3>
            <ul v-if="calculatedIngredients" class="list-disc pl-5 mb-px">
              <li v-for="ingredient in calculatedIngredients" :key="ingredient.id">
                {{ ingredient.title }} - {{ ingredient.quantity }} {{ Unit[ingredient.unit] }}
              </li>
            </ul>
            <h3 class="font-bold mt-2">Portsjonite arv:</h3>
            <div class="flex space-x-2">
              <UInput type="number" :min="1" :step="1" class="w-16" v-model="inputValue"/>
              <UButton type="button" @click="calculateIngredients">
                <UIcon class="w-5 h-5" name="i-heroicons-users-16-solid" />
              </UButton>
            </div>
          </div>
          <div class="md:w-[70%]">
          <h3 class="font-bold  mt-2">Juhised:</h3>
          <ol class="list-decimal pl-5">
            <li v-for="(instruction, index) in recipe.instructionsList" :key="index">
              {{ instruction }}
            </li>
          </ol>
        </div>
        </div>
      </div>
      <div v-if="currentUser" class="mt-auto flex justify-end">
        <span class="inline-block align-bottom">Autor: {{ recipe.authorUsername }}</span>
        <div v-if="recipe.authorUsername == currentUser.userName" class="ml-2 text-stone-700"> 
            <UIcon v-if="!recipe.isPublic" class="w-5 h-5" name="i-heroicons-lock-closed-16-solid"/>
            <UIcon v-else class="w-5 h-5" name="i-heroicons-lock-open-16-solid"/>
        </div>
      </div>
    </div>
  </div>
  <p v-else>Retsept puudub</p>
</template>

<script setup lang="ts">
import { ref, unref, onMounted } from 'vue';
import type { Ingredient } from '~/types/ingredient';
import { Unit } from '~/types/pantryItem';
import { useAuthStore } from '~/stores/auth';
import { type Recipe } from '~/types/recipe';
import { useRouter } from 'vue-router';

const router = useRouter();
const error = ref<string | null>(null);
const props = defineProps<{ recipe: Recipe }>();
const inputValue = ref<number>(1)
const calculatedIngredients = ref<Ingredient[]>([]);
const currentUser =  useAuthStore().getUser;
const showDeleteModal = ref<boolean>(false);
const { data } = await useAPI<Recipe[]>(`/recipes/`);
const selectedItemId = ref<number | null>(null);

const calculateIngredients = () => {
  const recipe = unref(props.recipe);
  if (!recipe) return;
  if (!recipe.ingredients || recipe.ingredients.length == 0 ) return;
  calculatedIngredients.value = recipe.ingredients.map((ingredient) => {
    return {
      ...ingredient, 
      quantity: (ingredient.quantity * inputValue.value) % 1 === 0 
        ? (ingredient.quantity * inputValue.value).toString() 
        : (ingredient.quantity * inputValue.value).toFixed(2),
    };
  });
};

const confirmDeleteRequest = (id: number) => {
    selectedItemId.value = id;
    showDeleteModal.value = true;
  };

const confirmDelete = async (id: number | null) => {
    if (id !== null) {
      await deleteRecipe(id);
      showDeleteModal.value = false;
      selectedItemId.value = null;
    }

  };

const cancelDelete = () => {
  showDeleteModal.value = false;
  selectedItemId.value = null;
};

const deleteRecipe = async (id: number) => {
      const { data: response, error: apiError, execute } = useAPIClientSide(`/recipes/${id}`, {
        method: 'DELETE',
      });
      await execute();
      if (apiError.value) error.value = apiError.value;
      else {
        const index = data.value?.findIndex(recipe => recipe.id === id);
        if (index !== undefined && index !== -1) {
          data.value?.splice(index, 1);
          if(data.value) {
            data.value = data.value.filter(recipe => recipe.id !== id);
            data.value = [...data.value]
          }
        } 
      }
      router.push(`/recipes/`);
    };

onMounted(async () => {
    calculateIngredients();
});

const openDropdown = ref<boolean>(false);
const toggleDropdown = () => openDropdown.value = !openDropdown.value;
const closeDropdown = () => openDropdown.value = false;

watch(
  () => props.recipe,
  async (newRecipe) => {
    if (newRecipe) calculateIngredients();
  }
);

</script>
