<template>
    <div>
        <p v-if="isLoading" class="text-center">Laen lemmikretsepte...</p>
        <div v-else-if="favoriteRecipes && !error && !isLoading" >
            <p class="text-center">Kui muudad retsepti staatust lemmikuna, siis retsept ei kao nimekirjast enne uuesti lehe laadimist - juhuks kui soovid ümber mõelda.</p>
            <RecipeList :recipes="favoriteRecipes"/>
        </div>
        <p v-else-if="!isLoading && !favoriteRecipes">Sul ei ole ühtki lemmikretsepti salvestatud. Retsepti saad lemmikuks märkida klikates südameikoonile.</p>
        <p v-else-if="error" class="text-red-500">Esines viga lemmikretseptide laadimisel. Palun proovige hiljem uuesti</p>
    </div>
</template> 

<script setup lang="ts">
import { useAPIClientSide } from '~/composables/useAPIClientSide';
import type { Recipe } from '~/types/recipe';

const isLoading = ref(true);
const { data: favoriteRecipes, error, execute } = useAPIClientSide<Recipe[]>(`/favorite-recipes`);

onMounted(() => {
    execute();
});

onBeforeRouteUpdate(() => {
    execute();
});

watch(favoriteRecipes, (newData) => {
    if (newData) {
        isLoading.value = false;
    }
});
</script>  