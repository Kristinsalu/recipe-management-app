<template>
    <div v-if="user" class="flex space-x-4">
        <button @click="toggleLike">
            <!-- No like -->
            <svg v-if="!isLiked"
                xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 24 24">
                <path fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M21 8.25c0-2.485-2.099-4.5-4.687-4.5c-1.936 0-3.598 1.126-4.313 2.733c-.715-1.607-2.377-2.733-4.312-2.733C5.098 3.75 3 5.765 3 8.25c0 7.22 9 12 9 12s9-4.78 9-12"/>
            </svg>

            <!-- Liked -->
            <svg v-if="isLiked"
                xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 24 24">
                <path fill="currentColor" d="m11.645 20.91l-.007-.003l-.022-.012l-.082-.045q-.108-.06-.301-.173a25.2 25.2 0 0 1-4.244-3.17C4.688 15.36 2.25 12.174 2.25 8.25C2.25 5.322 4.714 3 7.688 3A5.5 5.5 0 0 1 12 5.052A5.5 5.5 0 0 1 16.313 3c2.973 0 5.437 2.322 5.437 5.25c0 3.925-2.438 7.111-4.739 9.256a25 25 0 0 1-4.244 3.17a15 15 0 0 1-.383.219l-.022.012l-.007.004l-.003.001a.75.75 0 0 1-.704 0z"/>
            </svg>     
        </button>
    </div>
</template>

<script setup lang="ts">
import type { Recipe } from '~/types/recipe';

const props = defineProps<{ recipe: Recipe }>();
const user = reactive(useAuthStore().getUser);

const { data: initialIsLiked, error:initialIsLikedError, execute:getInitialIsLiked } = useAPIClientSide<Boolean>(`/favorite-recipes/${props.recipe.id}/is-liked`)

const loadInitialLikeStatus = async () => {
    await getInitialIsLiked();
    if (!initialIsLikedError.value) {
        isLiked.value = initialIsLiked.value;
    }
};

const isLiked = ref<Boolean | null>();

const toggleLike = async () => {
    await execute();

    if (!error.value) {
        isLiked.value = !isLiked.value;
    } 
    else {
        console.log("Toggling like failed. Error: ", error.value)
    }
}

const { error, execute } = useAPIClientSide(`/favorite-recipes/${props.recipe.id}/toggle-like`, {method: 'POST'})

onMounted(() => {
    if(user.value) loadInitialLikeStatus();
});

onBeforeRouteUpdate(() => {
    if(user.value) loadInitialLikeStatus();
});
</script>