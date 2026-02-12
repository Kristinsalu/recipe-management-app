<template>
    <div class="flex justify-center items-center mt-10">
        <div class="p-4 text-fLightText  bg-fLightBrown shadow-lg w-1/3 flex justify-items-center rounded-lg">
                <UForm :state="state" class="space-y-6 w-full">
                    <div class="space-y-1 text-center">
                        <h1 class="text-3xl">Tere tulemast tagasi!</h1>
                        <div>Jätkamiseks logi sisse.</div>
                    </div>
                    <UFormGroup label="Kasutajanimi:" name="username"
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                        }"
                        :error="usernameError">
                        <UInput v-model="state.username" class="bg-white text-fDarkText rounded-lg"/>
                    </UFormGroup>
                    <UFormGroup label="Parool:" name="userPassword" 
                        :ui="{ 
                        label: { base: 'text-xl font-semibold text-white' }, 
                        error: 'text-amber-300 text-base font-semibold mt-1',
                        }">
                        <UInput v-model="state.password" class="bg-white text-fDarkText rounded-lg font-black tracking-widest" type="password" />
                        <div class="text-sm mt-1 text-right">
                            <span @click="forgotPw" class="hover:underline cursor-pointer text-fLightText">
                                Unustasid parooli?
                            </span>
                        </div>
                        <div v-if="showForgotPwPopup" class="fixed inset-0 flex items-center justify-center bg-black bg-opacity-50 z-50">
                            <div class="bg-fLightBrown p-6 rounded-lg shadow-lg w-1/3">
                                <h2 class="text-2xl font-semibold mb-4">Parooli lähtestamine</h2>
                                <p class="mb-4">Sisesta oma e-posti aadress, et saada parooli muutmise juhised:</p>
                                <div>
                                    <UInput @input="validateEmail" v-model="resetEmail" type="email" placeholder="E-post" 
                                        class="w-full text-black bg-white rounded-lg mb-4"/>
                                        <p v-if="error" class="text-amber-300 font-semibold text-sm">{{ error }}</p>
                                </div>
                                <div class="flex justify-end space-x-2">
                                    <UButton @click.prevent="sendResetEmail" :disabled="!resetEmail || error" class="px-4 py-2 rounded-lg">
                                        Saada
                                    </UButton>
                                    <UButton @click="closeForgotPwPopup" class="bg-red-500 px-4 py-2 rounded-lg">
                                        Tühista
                                    </UButton>
                                </div>
                            </div>
                        </div>
                    </UFormGroup>
                    <div class="flex items-center justify-between">
                        <UFormGroup name="login" class="flex items-center">
                            <UButton @click.prevent="login" class="text-lg font-semibold">Logi sisse</UButton>
                        </UFormGroup>
                        <div v-if="formError" class="text-amber-300 text-sm font-semibold ml-1">
                            {{ formError }}
                        </div>
                        <div class="text-right ml-auto">
                            Ei ole veel kasutajat loonud? 
                            <span 
                                @click="redirectToRegister" 
                                class="text-amber-300 hover:underline cursor-pointer">
                                Registreeri end siin!
                            </span>
                        </div>
                    </div>
                </UForm>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import type { FormError } from '#ui/types'
import type { AuthResponse } from '~/types/auth/authResponse';
import type { UserSession } from '~/types/auth/userSession';


const usernameError = ref<string>(''); 
const formError = ref<string | null>(null);
const error = ref<string | null>(null);
const isLoggedIn = ref(false);
const success = ref<string | null>(null);
const { getToken, setSession } = useAuthStore();
const showForgotPwPopup = ref(false);
const resetEmail = ref('');

const forgotPw = () => {
    showForgotPwPopup.value = true;
};

const closeForgotPwPopup = () => {
    showForgotPwPopup.value = false;
    resetEmail.value = '';
};

const sendResetEmail = () => {
    showForgotPwPopup.value = false;
    formError.value = "Saatsime Sulle parooli muutmiseks juhised!"
}

const validateEmail = () => {
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/; 
  error.value = resetEmail.value && !regex.test(resetEmail.value) ? 'Palun sisestage korrektne e-posti aadress.' : null;
};


onMounted(() => {
    isLoggedIn.value = getToken.value != null;
});

const state = reactive({
  password: undefined,
  username: undefined,
});

const login = async () => {
    if (!state.password || !state.username) {
        formError.value = 'Kõik väljad peavad olema täidetud!';
        return;
    }

    formError.value = null;
    try {
        const { data, error: apiError, execute } = useAPIClientSide<AuthResponse>('/accounts/login', {
            method: 'POST',
            body: JSON.stringify({
                username: state.username,
                password: state.password,
            }),
            
        });
        await execute();

        if (apiError.value) {
            navigateTo("/login")
            formError.value =  'Vale kasutajanimi või parool.';
            return;
        }
        if (data.value) {
            const response = data.value;
            const userSession : UserSession = {
                user: {
                    userName: response.userName,
                    firstName: response.firstName,
                    lastname: response.lastName,
                    email: response.email,
                    favoriteRecipes: response.favoriteRecipes
                },
                token: data.value.token
            };
            if (!await setSession(userSession)) throw new Error("Setting session failed.");
            isLoggedIn.value = true 
            error.value = null;
            setTimeout(() => { success.value = null; }, 5000);
            navigateTo("/recipes");
        } 
    } 
    catch (err: any) {
        formError.value = `Sisse logimine ebaõnnestus: ${err.message}`;
        success.value = null;
        setTimeout(() => {
            error.value = null;
        }, 5000);
    }
}

const redirectToRegister = () => {
    navigateTo("/register")
}
</script>
