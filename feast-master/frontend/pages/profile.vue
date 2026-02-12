<template>
  <h1 class="text-center text-3xl">Sinu profiil</h1>
  <div class="flex lg:flex-row flex-col items-start p-4 mt-10 space-y-4 lg:space-y-0 lg:space-x-4">
    <div class="grid justify-items-center w-full lg:w-4/12">
      <ProfileImage class="size-56 rounded-full object-cover"/>
      <h2 class="mt-2" >{{ user?.firstName }} {{ user?.lastname }}</h2> 
    </div>
    <div class ="flex flex-col space-y-4 w-full lg:w-4/12">
      <ProfileEmail/>
      <ProfilePassword/>
      <ProfileImageChange/>
    </div>
  </div>
</template>

<script setup lang="ts">

const user = reactive(useAuthStore().getUser);

definePageMeta({
  middleware: 'auth',
});
</script>