<template>
    <h1 class="text-center text-3xl">Minu retseptid</h1>
    <ProfilePersonalRecipes/>
</template>

<script setup lang="ts">
definePageMeta({
    middleware: 'auth',
});
</script>