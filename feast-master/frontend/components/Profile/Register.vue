<template>
    <div class="flex justify-center items-center mt-10">
        <div class="p-4 text-fLightText bg-fLightBrown shadow-lg w-1/3 flex justify-items-center rounded-lg">
            <UForm :validate="validate" :state="state" class="space-y-6 w-full">
                    <div class="space-y-1 text-center">
                        <h1>Registreeru kasutajaks</h1>
                    </div>
                    <UFormGroup label="Kasutajanimi:" name="userUserName" 
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-yellow-200 font-semibold',
                        }">
                        <UInput v-model="state.username" class="bg-white text-fDarkText rounded-lg" type="text"/>
                    </UFormGroup> 
                    <UFormGroup label="Eesnimi:" name="userFirstName" 
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-yellow-200 font-semibold',
                        }">
                        <UInput  v-model="state.firstname" class="bg-white text-fDarkText rounded-lg" type="text" />
                    </UFormGroup>
                    <UFormGroup label="Perekonnanimi:" name="userLastName" 
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-yellow-200 font-semibold',
                        }">
                        <UInput v-model="state.lastname" class="bg-white text-fDarkText rounded-lg" type="text" />
                    </UFormGroup>
                    <UFormGroup label="Email:" name="userEmail" 
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-yellow-200 font-semibold',
                        }">
                        <UInput  v-model="state.email" class="bg-white text-fDarkText rounded-lg" type="email"/>
                    </UFormGroup>
                    <UFormGroup label="Parool:" name="userPassword" 
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-yellow-200 font-semibold',
                        }">
                        <UInput v-model="state.password"  class="bg-white text-fDarkText rounded-lg font-black tracking-widest" type="password"  />
                    </UFormGroup>
                    <UFormGroup label="Korda parooli:" name="userConfirmPassword" 
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-yellow-200 font-semibold',
                        }">
                        <UInput  v-model="state.confirmpassword" class="bg-white text-fDarkText rounded-lg font-black tracking-widest" type="password"/>
                    </UFormGroup>
                    <div class="flex items-center justify-between">
                    <UFormGroup name="register">
                        <UButton @click="register" class="text-lg font-semibold">Loo kasutaja</UButton>
                    </UFormGroup>
                    <div class="text-right mt-3 col-span-2">
                            Kasutaja olemas? 
                            <span 
                                @click="loginPage"
                                class="text-amber-300 hover:underline cursor-pointer">
                                Logi sisse
                            </span>
                        </div>
                    </div>
                </UForm>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { useAPIClientSide } from '~/composables/useAPIClientSide';
import type { FormError, FormSubmitEvent} from '#ui/types'
import type { PasswordRequirementsErrors } from '~/types/auth/passwordRequirementsErrors';
import { useAPI } from '@/composables/useAPI';
import type { UsernameUnique } from '~/types/auth/usernameUnique';

const selectedFile = ref<File>(); 
const result = ref<string | null>(null);
const apiError = ref<string>();
const errors = ref<FormError[]>([]);
const state = reactive({
    username:undefined,
    firstname:undefined,
    lastname:undefined,
    email:undefined,
    password: undefined,
    confirmpassword:undefined,
    imagefile:selectedFile
});



const loginPage=()=>{
    navigateTo("/login")
}
const requirementErrors: Record<PasswordRequirementsErrors, string> = {
    PasswordTooShort: "Parool peab olema vähemalt 10 tähemärki pikk.",
    PasswordRequiresDigit: "Parool peab sisaldama vähemalt ühte numbrit (0-9).",
    PasswordRequiresNonAlphanumeric: "Parool peab sisaldama vähemalt ühte erisümbolit.",
    PasswordRequiresLower: "Parool peab sisaldama vähemalt ühte väiketähte (a-z).",
    PasswordRequiresUpper: "Parool peab sisaldama vähemalt ühte suurtähte (A-Z).",
};


const validate = (state: any) :FormError[]=> {
    const errors = []
    if (!state?.password) errors.push({ path: 'userPassword', message: 'Kohustuslik' });
    if (!state?.confirmpassword) errors.push({ path: 'userConfirmPassword', message: 'Kohustuslik' });
    if (state?.password !== state.confirmpassword) errors.push({ path: 'userConfirmPassword', message: 'Parool valesti sisestatud.' });

    if (state?.password?.length < 10) errors.push({ path: 'userPassword', message: requirementErrors.PasswordTooShort });
    if (! /\d/.test(state?.password) ) errors.push({ path: 'userPassword', message: requirementErrors.PasswordRequiresDigit });
    if (!/[^a-zA-Z0-9]/.test(state?.password) ) errors.push({ path: 'userPassword', message: requirementErrors.PasswordRequiresNonAlphanumeric });
    if (!/[A-Z]/.test(state?.password) ) errors.push({ path: 'userPassword', message: requirementErrors.PasswordRequiresUpper });
    if (!/[a-z]/.test(state?.password) ) errors.push({ path: 'userPassword', message: requirementErrors.PasswordRequiresLower });
    if(!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(state?.email)) errors.push({path:'userEmail', message: 'Palun sisestage korrektne e-posti aadress.'});
    if (!state.firstname) errors.push({ path: 'userFirstName', message: 'Eesnimi on kohustuslik.' });
    if (!state.lastname) errors.push({ path: 'userLastName', message: 'Perekonnanimi on kohustuslik.' });
    if (!state.username) errors.push({ path: 'userUserName', message: 'Kasutajanimi on kohustuslik.' });
    const { data: data} = useAPI<UsernameUnique>(`/accounts/check-username/${state.username}`); 
    if (state.username && data.value?.isUnique===false) errors.push({ path: 'userUserName', message: 'Kasutajanimi juba eksisteerib.' });

    return errors
}

const register = async()=> {
    if(state.firstname && state.lastname  && state.username && state.password &&state.confirmpassword){
        const{data, error, execute}=useAPIClientSide('/accounts/register', {
            method:'POST',
            body: JSON.stringify({
                UserName: state.username,
                FirstName:state.firstname,
                LastName:state.lastname,
                Email:state.email,
                Password:state.password
            }),
        });
        await execute();
        if (error?.value) apiError.value = error.value;
        navigateTo("/login");
        
    }
}

</script>
