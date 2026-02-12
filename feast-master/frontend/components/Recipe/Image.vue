<template>
    <img
        v-if="imageUrl"
        :src="imageUrl"
        :alt="recipe?.title"
        :class="class"
        @error="handleImageError"
    />
    <img
        v-else
        :src="fallbackImageUrl"
        alt="Image not found"
        :class="class"
    />
</template>

<script setup lang="ts">
import type { Recipe } from '~/types/recipe';

const props = defineProps<{ recipe: Recipe, class: string }>();
const fallbackImageUrl = useImage('image-not-found'); // TODO: api kontroller mis väljastab fallback image
const imageUrl = ref<string>('');

const handleImageError = () => {
    imageUrl.value = fallbackImageUrl;
};

const fetchRecipeImage = async (id: number) => {
try {
    const { data, error:imageApiError } = await useAPI<MediaSource>(`recipes/recipe-image/${id}`);
    if (!imageApiError.value) {
        let blobUrl = '';
        if (data.value) blobUrl = URL.createObjectURL(data.value);
        if (!blobUrl) imageUrl.value = fallbackImageUrl;
        imageUrl.value = blobUrl;
    } 
    else {
        imageUrl.value = fallbackImageUrl;
    }
} catch (error) {
    console.error('Error fetching recipe image:', error);
}
};

onMounted(async () => {
    await fetchRecipeImage(props.recipe.id); 
});
</script> 
