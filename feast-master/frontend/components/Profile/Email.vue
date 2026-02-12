<template>
  <div class="flex flex-col flex-grow gap-4 p-4 text-fLightText bg-fLightBrown shadow-lg rounded-lg">
    <h2 class="mb-2">Muuda emaili:</h2>
    <div class="grid grid-cols-[1fr_auto] items-center gap-2 w-full">
      <UInput  type="email"  v-model="email" @input="validateEmail"/>
      <UButton @click="submitEmail">Muuda</UButton>
    </div>
    <p v-if="error" class="text-amber-300 font-semibold mt">{{ error }}</p>
    <div v-if="confirmToken" class="bg-white text-slate-900 mt p-2 overflow-x-auto">
      <p class="text-blue-500" >Päring õnnestus. Nüüd peaks kasutajale tulema meil, kust ta vajutab nuppu, ja uue päringuga, mis sisaldab seda tokenit, muudatus kinnitataks.</p>
      <p  class="whitespace-nowrap">{{ confirmToken }}</p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';

const email = ref<string>(''); 
const error = ref<string | null>(null);
const confirmToken = ref<string>();

const validateEmail = () => {
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/; 
  error.value = email.value && !regex.test(email.value) ? 'Palun sisestage korrektne e-posti aadress.' : null;
};

const submitEmail = async () => {
  if (!error.value) {
    const { data, error: apiError, execute } = useAPIClientSide('/accounts/change-email', {
      method: 'POST',
      body: JSON.stringify({ newEmail: email.value })
    });

    await execute();
    confirmToken.value = data?.value?.confirmationToken;

    if (apiError) error.value = apiError.value;
    else email.value = ''; 
  }
};
</script>


