<template>
    <div>
        <div class="flex md:flex-row flex-col md:space-x-4">
            <p class="text-stone-700">❤ {{ recipe.likesCount }}</p>
            <p class="hidden md:block">|</p> 
            <div class="flex space-x-2">
                <span v-if="user" class="cursor-pointer hover:underline hover:decoration-yellow-500">
                    <span v-for="n in 5" :key="n" class="text-yellow-500" @click="enterRating">
                    {{ n <= (averageRating?.averageRating ?? recipe.rating) ? '★' : '☆' }}
                    </span>
                </span>
                <span v-else>
                    <span v-for="n in 5" :key="n" class="text-yellow-500">
                    {{ n <= (averageRating?.averageRating ?? recipe.rating) ? '★' : '☆' }}
                    </span>
                </span>
                <p v-if="recipe?.ratingsCount">({{ recipe.ratingsCount }})</p>
            </div>
            <p v-if="userRating" class="hidden md:block">|</p>
            <p v-if="userRating" class="text-green-900 font-semibold">
                Sinu hinnang: {{ userRating.stars }} ★
                <span @click="showPopup = true" class="cursor-pointer hover:underline">🗑️</span>
            </p>
            <p class="hidden md:block" >|</p>
            <p>⏲ {{ recipe.time }} min</p> 
        </div>

        <!-- Delete modal -->
        <div v-if="showPopup" class="fixed inset-0 bg-gray-900 bg-opacity-75 flex items-center justify-center z-50">
            <div class="bg-fLightBrown rounded-lg shadow-lg p-6 w-1/3">
                <h2 class="mb-4 text-lg font-bold text-center">Kas oled kindel, et soovid hinnangu kustutada?</h2>
                <div class="flex justify-center mb-4">
                    <UButton @click="deleteRating" class="bg-red-500 text-white px-4 py-2 mr-2 rounded hover:bg-red-600">Jah</UButton>
                    <UButton @click="showPopup = false" class="mr-2">Ei</UButton>
                </div>    
            </div>
        </div>

        <!-- Post / edit modal -->
        <div v-if="letEnterRating && user" class="fixed inset-0 bg-gray-900 bg-opacity-75 flex items-center justify-center z-50">
            <div class="bg-fLightBrown rounded-lg shadow-lg p-6 w-1/3">
                <h2 class="mb-4 text-lg font-bold text-center">Jäta hinnang</h2>
                <div class="flex justify-center mb-4">
                    <span
                    v-for="n in 5"
                    :key="n"
                    :class="{ 'text-yellow-500': n <= rating, 'text-gray-400': n > rating }"
                    @click="setRating(n)"
                    >
                    ★
                    </span>
                </div>
                <div class="flex justify-center">
                    <UButton @click="cancelChange" class="mr-2">Tühista</UButton>
                    <UButton @click="saveRating" class="bg-green-500 text-white">Salvesta</UButton>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref, unref, onMounted } from 'vue';
import type { AverageRating } from '~/types/ratings/averageRating';
import type { Rating } from '~/types/ratings/rating';
import type { Recipe } from '~/types/recipe';
const props = defineProps<{ recipe: Recipe }>();
const letEnterRating = ref<boolean>(false);
const rating = ref<number>(0);
const savedRating = ref<number | null>(null);
const user = useAuthStore().getUser;
const showPopup = ref<boolean>(false);


const { data: averageRating, refresh: refreshAverageRating} = await useAPI<AverageRating>(() => `/ratings/recipe/${props.recipe.id}/average-rating`);
const { data: userRating, execute: getUserRating, error: userRatingError} = useAPIClientSide<Rating>(`/ratings/recipe/${props.recipe.id}`); 

const enterRating = () => { letEnterRating.value = true; }
const setRating = (newRating: number) => { 
    rating.value = newRating;
};

const saveRating = async () => {
    savedRating.value = rating.value;
    console.log('Saved Rating:', rating.value);  
    letEnterRating.value = false;

    if (userRating?.value?.stars) {
        console.log("Teen PUT päringu");
        const { error: putError, execute: editRating } = useAPIClientSide(`/ratings/recipe/${props.recipe.id}`, {
            method: 'PUT',
            body: { 
                NewRating: savedRating.value 
            }
        });
        await editRating();
        if (putError.value) console.error("Error updating rating:", putError);
    } 
    else {
        console.log("Teen POST päringu");
        const { error: postError, execute: postRating } = useAPIClientSide('/ratings', {
            method: 'POST',
            body: {
                RecipeId: props.recipe.id,
                Stars: savedRating.value
            }
        });
        await postRating();
        if (postError.value) console.error("Error saving rating:", postError);
    }
    await refreshAverageRating();
    if (averageRating?.value) {
        props.recipe.ratingsCount = averageRating.value.count
    }
    
    if (user?.value) {
        getUserRating();
    } 
};

const deleteRating = async() => {
    if (userRating?.value?.stars){
        console.log("Teen DELETE päringu");
        const { error: deleteError, execute: delRating } = useAPIClientSide(`/ratings/recipe/${props.recipe.id}`, {
            method: 'DELETE'
        });
        await delRating();
        if (deleteError.value) console.error("Error deleting rating.", deleteError);
        userRating.value = null;
        showPopup.value = false

        await refreshAverageRating();
        if (averageRating?.value) {
                props.recipe.ratingsCount = averageRating.value.count
            }
    }
};

const cancelChange = () => {
    letEnterRating.value = false;
};

onMounted(() => {
    if(user?.value) {
        getUserRating();
    }
});

onBeforeRouteUpdate((to, from) => {
    if(user?.value) {
        getUserRating();
    }
    refreshAverageRating();
});
</script>