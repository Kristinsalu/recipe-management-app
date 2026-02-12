<template>
    <div>
        <div v-if="personalRecipes && !error" >
            <RecipeList :recipes="personalRecipes"/>
        </div>
        <p v-else-if="!isLoading && !personalRecipes">Sul ei ole ühtki retsepti lisatud. Retsepti saad lisada valides rippmenüüst "Lisa uus retsept".</p>
        <p v-else-if="error" class="text-red-500">Esines viga sinu retseptide laadimisel. Palun proovige hiljem uuesti</p>
    </div>
</template> 

<script setup lang="ts">
import { useAPI } from '~/composables/useAPI';
import type { Recipe } from '~/types/recipe';

const isLoading = ref(true);
const { data: personalRecipes, error, execute } = useAPI<Recipe[]>('/authors', {
});

onMounted(() => {
    execute();
});

onBeforeRouteUpdate(() => {
    execute();
});

watch(personalRecipes, (newData) => {
    if (newData) {
        isLoading.value = false;
    }
});
</script>