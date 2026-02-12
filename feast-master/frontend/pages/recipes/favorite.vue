<template>
    <h1 class="text-center text-3xl">Lemmikretseptid</h1>
    <ProfileFavoriteRecipes/>
</template>

<script setup lang="ts">
definePageMeta({
    middleware: 'auth',
});
</script>