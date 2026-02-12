<template>
    <UForm :schema="schema" :state="state" @submit="onSubmit"
        class="w-full lg:w-[80%] 2xl:w-[60%] p-4 text-fLightText bg-fLightBrown shadow-lg rounded-lg">
        <h2 class="h2">Otsi retsepte</h2>
        <p>Eralda koostisosad otsingukirjes komadega. Nt: "banaan, kohupiim"</p>
        <UFormGroup 
            name="ingredient" 
            :ui="{ error: 'text-yellow-200 font-semibold',}"
            class="text-fLightText mb-1">
            <UInput color="white" variant="none" placeholder="Otsi koostisosa..."
                class="mt-1 bg-white text-fDarkText font-semibold rounded-lg" v-model="state.ingredients" />
        </UFormGroup>
        <div class="flex md:flex-row flex-col md:space-x-4">
            <SearchPreferencesSelect label="Filtreeri eelistuste järgi" v-model:selected="state.selectedPreferences" :options="preferences" class="w-64"/>
            <div class="flex grow h-8">
                <UCheckbox v-if="useAuthStore().getUser.value"
                v-model="state.usePantry" :name="state.usePantry.toString()" label="Arvesta sahvris olevaid toiduaineid" :value="state.usePantry"
                :ui="{label: 'text-fLightText', wrapper: 'items-center'}" />
            </div>
            <div class="flex space-x-2 justify-end items-stretch">
                <button  @click="state.isAsc = !state.isAsc" class="size-8 rounded-lg text-white hover:bg-fDarkBrown flex items-center justify-center">
                    <UIcon :name="state.isAsc ? 'i-heroicons-bars-arrow-up-20-solid' : 'i-heroicons-bars-arrow-down-20-solid'" class="w-5 h-5"/>
                </button>
                <USelect v-model="state.sortBy" :options="sortings" option-attribute="label"/>
                <UButton class="font-semibold" type="submit">
                    Otsi
                </UButton>
            </div>
        </div>    
    </UForm>
</template>

<script setup lang="ts">
import { z } from 'zod'
import type { Preference } from '~/types/preference';
import type { RecipeSearchParams } from '~/types/recipeSearchParams';

const emit = defineEmits(['update:searchParams', 'search']);

// Sorting
const sortings = [
    {
        label: 'Kattuvaid koostisosi',
        value: 'matches'
    }, {
        label: 'Hinnang',
        value: 'rating'
    }, {
        label: 'Ajakulu',
        value: 'time'
    }, {
        label: 'Pealkiri',
        value: 'title'
    }, {
        label: 'Koostisosade arv',
        value: 'ingrNr'
    } 
]; 

// Form data
const preferencesStore = usePreferencesStore();
const { preferences } = storeToRefs(preferencesStore);


// Form validation & submitting
const schema = z.object({
    ingredients: z.string().optional(),
    selectedPreferences: z.number().array()
});

const state = reactive({
    ingredients: '',
    selectedPreferences: [] as Preference['id'][],
    sortBy: 'matches',
    isAsc: false,
    usePantry: false,
    showAddRecipe: false
});

const onSubmit = () => {
    const ingredients = state.ingredients ? state.ingredients.split(',').map(i => i.trim()).filter(Boolean) : [];

    const searchParams: RecipeSearchParams = {
        ingredients: ingredients.length > 0 ? ingredients : [],
        preferences: state.selectedPreferences.length > 0 ? state.selectedPreferences : [],
        sortBy: state.sortBy,
        isAsc: state.isAsc,
        usePantry: state.usePantry,
        page: 1
    };
    emit('search', searchParams);
};
</script>