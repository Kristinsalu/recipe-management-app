<template>
    <div class="flex flex-col flex-grow gap-4 p-4 text-fLightText bg-fLightBrown shadow-lg rounded-lg">
      <h2 class="mb-2">Määra uus parool:</h2>
      <UForm :validate="validate" :state="state" @submit="onSubmit" class="space-y-6 w-full" >
        <UFormGroup label="Vana parool:" name="oldPw" 
          :ui="{ 
            label: { base: 'font-semibold text-white' }, 
            error: 'text-yellow-200 font-semibold',
          }">
          <UInput v-model="state.oldPassword" class="bg-white text-fDarkText rounded-lg font-black tracking-widest" type="password" />
        </UFormGroup>

        <UFormGroup label="Uus parool:" name="newPw"
          :ui="{ 
              label: { base: 'font-semibold text-white' }, 
              error: 'text-yellow-200 font-semibold',
        }">
          <UInput v-model="state.newPassword" class="bg-white text-fDarkText rounded-lg font-black tracking-widest" type="password" />
        </UFormGroup>

        <UFormGroup label="Korrake uut parooli:" name="confirmPw"
          :ui="{ 
              label: { base: 'font-semibold text-white' }, 
              error: 'text-yellow-200 font-semibold',
        }">
          <UInput v-model="state.confirmPassword" class="bg-white text-fDarkText rounded-lg font-black tracking-widest" type="password" />
        </UFormGroup>

        <div class="flex justify-end"> 
          <UButton  type="submit">Salvesta</UButton>
        </div>
      </UForm>
      <p v-if="result && !apiError" class="text-white">
        Parool on muudetud.
      </p>
      <p v-if="apiError && !result" class="text-white">
        Esines viga. Palun veenduge vana parooli korrektsuses ja proovige uuesti.
      </p>
    </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import type { FormError, FormSubmitEvent } from '#ui/types'
import type { PasswordRequirementsErrors } from '~/types/auth/passwordRequirementsErrors';

const state = reactive({
  oldPassword: undefined,
  newPassword: undefined,
  confirmPassword: undefined
});

const result = ref<string | null>(null);
const apiError = ref<string>();

const requirementErrors: Record<PasswordRequirementsErrors, string> = {
  PasswordTooShort: "Parool peab olema vähemalt 10 tähemärki pikk.",
  PasswordRequiresDigit: "Parool peab sisaldama vähemalt ühte numbrit (0-9).",
  PasswordRequiresNonAlphanumeric: "Parool peab sisaldama vähemalt ühte erisümbolit.",
  PasswordRequiresLower: "Parool peab sisaldama vähemalt ühte väiketähte (a-z).",
  PasswordRequiresUpper: "Parool peab sisaldama vähemalt ühte suurtähte (A-Z).",
};

const validate = (state: any): FormError[] => {
  const errors = []
  if (!state?.oldPassword) errors.push({ path: 'oldPw', message: 'Kohustuslik' });
  if (!state?.newPassword) errors.push({ path: 'newPw', message: 'Kohustuslik' });
  if (!state?.confirmPassword) errors.push({ path: 'confirmPw', message: 'Kohustuslik' });
  if (state?.newPassword !== state.confirmPassword) errors.push({ path: 'confirmPw', message: 'Ei vasta uuele paroolile.' });

  if (state?.newPassword?.length < 10) errors.push({ path: 'newPw', message: requirementErrors.PasswordTooShort });
  if (! /\d/.test(state?.newPassword) ) errors.push({ path: 'newPw', message: requirementErrors.PasswordRequiresDigit });
  if (!/[^a-zA-Z0-9]/.test(state?.newPassword) ) errors.push({ path: 'newPw', message: requirementErrors.PasswordRequiresNonAlphanumeric });
  if (!/[A-Z]/.test(state?.newPassword) ) errors.push({ path: 'newPw', message: requirementErrors.PasswordRequiresUpper });
  if (!/[a-z]/.test(state?.newPassword) ) errors.push({ path: 'newPw', message: requirementErrors.PasswordRequiresLower });

  return errors
}

async function onSubmit(event: FormSubmitEvent<any>) {
  apiError.value = "";
  result.value = null;
  if (state.oldPassword && state.newPassword && state.confirmPassword) {
    const { data, error, execute } = useAPIClientSide<string>('/accounts/change-password', {
      method: 'POST',
      body: {
        currentPassword: state.oldPassword,
        newPassword: state.newPassword
      }
    });
    await execute();
    result.value = data.value;
    if (error?.value) apiError.value = error.value;
  }
}
</script>