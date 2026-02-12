<template>
    <div>
        <div class="flex justify-center">
            <SearchForm @search="handleSearch"/>
        </div>
        <div v-if="recipesList && recipesList?.length > 0">
            <RecipeList :recipes="recipesList"/>
            <button @click="resetList()" v-if="showButton"
                class="fixed right-4 bottom-4 size-12 p-2 bg-fLightBrown text-white rounded-full shadow-lg hover:bg-fDarkBrown 
                transition-colors flex items-center justify-center">
                <UIcon name="i-heroicons-chevron-up" class="w-5 h-5"/>
            </button>
        </div>
        <p v-else-if="status == 'success' && recipesList?.length === 0" >Selliseid retsepte ei leidnud...</p>
        <p v-else>Süsteemi viga - ole mureta, me tegeleme sellega. </p>
    </div>
</template>

<script setup lang="ts">
import type { Recipe } from '~/types/recipe';
import type { RecipeSearchParams } from '~/types/recipeSearchParams';
import { useInfiniteScroll } from '@vueuse/core'
import { ref } from 'vue'

const recipesList = ref<Recipe[]>([]);
const isFetching = ref(false);
const hasMoreData = ref(true);
const currentPage = ref(0);

// SEARCH
const searchParams = ref<RecipeSearchParams>({
    ingredients: [],
    preferences: [],
    sortBy: 'matches',
    isAsc: false,
    usePantry: false,
    page: 1
});

const queryObj = ref<Record<string, string>>({
    sortBy: searchParams.value.sortBy,
    isAsc: searchParams.value.isAsc.toString(),
    usePantry: "false",
    page: searchParams.value.page?.toString(),
});

const { data: recipes, status = ref('pending'), refresh } = await useAPI<Recipe[]>(() => '/recipes', {query: queryObj});

const handleSearch = async (params: RecipeSearchParams) => {
    searchParams.value = params;
    
    queryObj.value = {};
    if (searchParams.value.ingredients && searchParams.value.ingredients.length > 0) queryObj.value.ingredients = searchParams?.value?.ingredients?.join(',') || '';
    if (searchParams.value.preferences && searchParams.value.preferences.length > 0) queryObj.value.preferences = searchParams?.value?.preferences?.join(',') || '';
    queryObj.value.sortBy = searchParams.value.sortBy;
    queryObj.value.isAsc = searchParams.value.isAsc.toString();
    queryObj.value.usePantry = searchParams.value.usePantry.toString();
    queryObj.value.page = '1';
    
    currentPage.value = 1;
    recipesList.value = [];
    await refresh(); 
    recipesList.value = recipes.value || []; 
};

// PAGINATION
const { reset } = useInfiniteScroll(
    window,
    async () => {
        fetchMoreData()
    },
    { distance: 2 }
);

const fetchMoreData = async () => {
    if (isFetching.value || !hasMoreData.value) return;

    isFetching.value = true;

    try {
        currentPage.value += 1;
        queryObj.value.page = currentPage.value.toString();

        await refresh();

        if (recipes.value && recipes.value.length > 0) recipesList.value = [...recipesList.value, ...recipes.value];
        else  hasMoreData.value = false;
        
    } catch (error) {
        console.error('Error fetching more recipes:', error);
        hasMoreData.value = false; 
    } finally {
        isFetching.value = false; 
    }
};

const scrollY = ref(0);
const showButton = computed(() => scrollY.value > 100);

function onScroll() {
    scrollY.value = window.scrollY;
}

function resetList() {
    window.scrollTo({ top: 0, behavior: 'smooth' }); 
    reset();
};

onMounted(() => {
    window.addEventListener('scroll', onScroll);
    recipesList.value = recipes.value || [];
    currentPage.value += 1;
});

onUnmounted(() => {
    window.removeEventListener('scroll', onScroll);
});

</script>