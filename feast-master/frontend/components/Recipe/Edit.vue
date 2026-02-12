<template>
    <UForm :validate="validate" :state="state">
        <div class="flex items-center justify-center p-5">
            <div class="bg-fLightBrown rounded-lg shadow-lg p-3 lg:w-2/3 space-y-3"> 
                <UFormGroup label="Retsepti pealkiri" name="recipeTitle"
                    :ui="{ 
                        label: { base: 'text-lg font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                    }">
                    <UInput color="white" class="bg-white text-fDarkText rounded-lg" v-model="state.title" />
                </UFormGroup>
                <UFormGroup label="Valmistamise aeg minutites" name="recipeTime"
                    :ui="{ 
                        label: { base: 'text-lg font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                    }">
                    <UInput color="white" class="bg-white text-fDarkText rounded-lg" v-model="state.time" />
                </UFormGroup>
                <UFormGroup label="Lisa koostisosad" name="recipeIngredients"
                    :ui="{ 
                        label: { base: 'text-lg font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                    }">
                    <table :validate="validate" class="w-full">
                        <tr v-for="(ingredient, index) in state.ingredients" :key="index" class="flex gap-1 sm:gap-2 items-center">
                            <td class="grow">
                                <UInput v-model="ingredient.title" :name="`ingredients[${index}].title`" placeholder="Toiduaine" :ui="{error:'text-amber-300 font-semibold' }" 
                                :error="getFieldError(`ingredients[${index}].title`)" />
                            </td>
                            <td class="w-20">
                                <UInput type= number v-model="ingredient.quantity" @input="validateQuantity" :name="`ingredients[${index}].quantity`" placeholder="Kogus"  
                                    :ui="{error: 'text-amber-300 font-semibold'}"/>
                            </td>
                            <td>
                                <USelect v-model="ingredient.unit" :options="unitOptions" :name="`ingredients[${index}].unit`" placeholder="Vali ühik" 
                                    :ui="{error: 'text-amber-300 font-semibold'}"/>
                            </td>
                            <td class="flex justify-end" v-if="state.ingredients.length > 1">
                                <UButton class="bg-red-500" @click="removeIngredient(index)">
                                    <UIcon class="w-5 h-5" name="i-heroicons-trash-solid"/>
                                </UButton>
                            </td>
                        </tr>
                    </table>
                    <div v-if="ingredientError" class="text-amber-300 font-semibold text-sm mt-2">
                        {{ ingredientError }}
                    </div>
                    <div class="flex justify-end mt-2">
                        <UButton @click="addIngredient">Lisa veel mõni koostisosa</UButton>
                    </div>
                </UFormGroup>
                <UFormGroup label="Lisa retseptile juhised, alustades iga uue juhisega uuelt realt" name="recipeInstructions"
                    :ui="{ 
                        label: { base: 'text-lg font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                    }">
                    <UTextarea color="white" class="bg-white text-fDarkText rounded-lg" v-model="instructionsText" />
                </UFormGroup>
                <UFormGroup label="Vali retsepti jaoks sobilikud eelistused" name="recipePreferences"
                    :ui="{ 
                        label: { base: 'text-lg font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                    }">
                    <SearchPreferencesSelect label="Vali sobivad eelistused" v-model:selected="state.preferences" :options="preferences" class="md:w-1/2"/>
                </UFormGroup>
                <!-- <UFormGroup label="Lisa retseptile pilt" name="recipeImage"
                    :ui="{ 
                        label: { base: 'text-lg font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                    }">
                    <UInput type="file" id="file-input" accept="image/*" class="md:w-1/2 text-center cursor-pointer text-sm text-white" size="md" icon="i-heroicons-folder" @change="setImage"  />
                </UFormGroup> -->
                <UFormGroup label="Kas soovid, et retsept oleks avalik või privaatne?" name="recipeIsPublic"
                    :ui="{ 
                        label: { base: 'text-lg font-semibold text-white' }, 
                        error: 'text-amber-300 font-semibold',
                    }">
                    <div class="flex space-x-2">
                        <UToggle
                            v-model="state.isPublic"
                            on-icon="i-heroicons-lock-open-16-solid"
                            off-icon="i-heroicons-lock-closed-16-solid"
                            size="lg"
                        />
                        <p>{{ state.isPublic ? "Avalik" : "Privaatne" }}</p>
                    </div>                    
                </UFormGroup>
                <UButton @click="saveRecipe">Salvesta</UButton> 
                <UButton @click="cancelModal" class="bg-red-500 mx-2">Tühista</UButton>                
            </div>
        </div>  
    </UForm>
    <!-- Cancel modal -->
    <div v-if="showCancelConfirm" class="fixed inset-0 bg-gray-900 bg-opacity-75 flex items-center justify-center z-50 ">
        <div class="bg-fLightBrown rounded-lg shadow-lg p-6 m-2 xl:w-1/3">
            <h2 class="mb-4 text-lg font-bold text-center">Kas oled kindel, et soovid retsepti lisamise tühistada?</h2>
            <div class="flex flex-col md:flex-row justify-center space-y-2 md:space-y-0 md:space-x-2">
                <UButton @click="cancelRecipeAdding" class="justify-center bg-red-500">Tühjenda vorm</UButton>
                <UButton @click="router.push('/recipes')" class="justify-center bg-red-500">Naase retseptide loetellu</UButton>
                <UButton @click="cancelRecipeDelete" class="justify-center" >Soovin jätkata</UButton>
            </div>
        </div>
    </div>
</template>
<script setup lang="ts">
import type { FormError } from '#ui/types'
import { Unit } from '~/types/pantryItem';
import type { Recipe } from '~/types/recipe';
import { useRouter } from 'vue-router';
import type { RecipeAddDto } from '~/types/Recipes/recipeAddDto';

const router = useRouter();
const preferencesStore = usePreferencesStore();
const preferences = computed(() => preferencesStore.preferences);
const ingredientError = ref<string | null>(null);
const error = ref<string | null>(null);
const selectedFile = ref<File>(); 
const showCancelConfirm = ref<boolean>(false);

const props = defineProps({
    recipeId: {
        type: Number,
    }
});
const { data : initialData} = await useAPI<RecipeAddDto>(`/recipes/${props.recipeId}/update-initial`);

const state = reactive({
    title: initialData.value?.title,
    time: initialData.value?.time,
    ingredients:initialData.value?.ingredients || [{ title: '', quantity: '', unit: '' }],
    instructions:initialData.value?.instructionsList || [],
    preferences: initialData.value?.preferences || [], 
    imageFile:selectedFile,
    isPublic: initialData.value?.isPublic
});

const instructionsText = computed({
    get: () => state.instructions.join('\n'), // Liidab massiivi stringiks (üks juhis rea kohta)
    set: (value: string) => {
    state.instructions = value.split('\n').filter((line) => line.trim() !== ''); // Jagab stringi massiiviks
    },
});


const validate = (state: any): FormError[] => {
    const errors = [];
    if (!state?.title) errors.push({ path: 'recipeTitle', message: 'Kohustuslik' });
    if (state?.title.length > 100) errors.push({ path: 'recipeTitle', message: "Pealkiri tohib olla kuni 100 tähemärki."});
    if (!state?.time) errors.push({ path: 'recipeTime', message: 'Kohustuslik' });
    if (!/^\d+$/.test(state.time)) errors.push({ path: 'recipeTime', message: "Ajaväärtus peab olema numbriline." });
    if (!state.instructions) errors.push({ path: 'recipeInstructions', message: 'Kohustuslik' });

    state.ingredients.forEach((ingredient: any, index: number) => {
        if (!ingredient.title) errors.push({ path: `ingredients[${index}].title`, message: 'Kohustuslik' });
        if (!ingredient.quantity) errors.push({ path: `ingredients[${index}].quantity`, message: 'Kohustuslik' });
        if (!/^\d+$/.test(ingredient.quantity)) errors.push({ path: `ingredients[${index}].quantity`, message: "Kogus peab olema number." });
        if (!ingredient.unit) errors.push({ path: `ingredients[${index}].unit`, message: 'Kohustuslik' });
    });

    if(!typeof state.isPublic === "boolean") errors.push({ path: 'recipeIsPublic', message: 'Palun valige väärtus!'});

    return errors
}

const addIngredient = () => {
    const errors = validate(state)
    const ingredientErrors = errors.filter(error => error.path.startsWith('ingredients'));
    if(ingredientErrors.length > 0) {
        ingredientError.value= "Palun täida kõik lahtrid enne uue koostisosa lisamist või paranda kogus numbriks."; //ei mõtle välja, kuidas lisada eraldi veateade kogusele
        return;
    } 
    ingredientError.value = null;
    state.ingredients.push({title: '', quantity:'', unit: ''});
}

const setImage = (files: FileList | null) => {
    if (files && files.length > 0) {
        selectedFile.value = files[0]; 
    } else {
        console.log('No file selected');
    }
};

const uploadRecipeImage = async (recipeId: number) => {
    if (state.imageFile) {
        const formData = new FormData();
        formData.append('file', state.imageFile);
        try {
            const {error: apiError, data, execute} = useAPIClientSide(
                `/recipes/upload-recipe-image/${recipeId}`, {   
                    method: 'POST',
                    body: formData,
                }
            );
            await execute();
            if (apiError.value){
                alert("Esines viga. Palun proovige hiljem uuesti.");
                throw new Error(apiError.value);
            } 
        } 
        catch (error) {
            console.error('Error uploading the image:', error);
        }
    }
};

const saveRecipe = async () => {
    if (!state.title || !state.time || !state.ingredients.length) {
        alert('Kõik väljad peavad olema täidetud!');
        return;
    }

    error.value = null;
    const { data: responseData, error: apiError, execute } = useAPIClientSide<Recipe>(`/recipes/${props.recipeId}`,  {
        method: 'PUT',
        body: JSON.stringify({ 
            title: state.title, 
            instructionsList : state.instructions,
            ingredients: state.ingredients
            .filter(ingredient => ingredient.title && ingredient.quantity && ingredient.unit)
            .map(ingredient => ({
                ...ingredient,
                quantity: Number(ingredient.quantity),
                unit:Number(ingredient.unit)
            })), 
            preferences: state.preferences,
            time: Number(state.time),
            isPublic: Boolean(state.isPublic),
        })
    });
    await execute();
    if (apiError.value) {
        error.value = apiError.value || JSON.stringify(apiError.value);
        switch (true) {
            case error.value.includes('409'):
                alert('Sellise pealkirjaga retsept juba eksisteerib, palun valige muu pealkiri!');
                return;
            case error.value.includes('400'):
                alert('Palun kontrollige vormis sisalduvate andmete korrektsust. Kui olete veendunud, et vigu pole, võtke ühendust kasutajatoega.');
                return;
            default:
                alert(error.value);
                return;
        }
    }

    if (responseData.value && state.imageFile) {
        await uploadRecipeImage(responseData.value.id);
    }
    router.push(`/recipes/${props.recipeId}`);
}

const cancelModal = () => {
    showCancelConfirm.value = true;
};

const cancelRecipeAdding = () => {
    state.title = undefined;
    state.time = undefined;
    state.ingredients = [{ title: '', quantity: '', unit: '' }];
    state.instructions = [];
    state.preferences = [];
    const fileInput = document.getElementById('file-input') as HTMLInputElement | null;
    if (fileInput) {
        fileInput.value = ''; 
    }
    showCancelConfirm.value = false;
};

const cancelRecipeDelete = () => {
    showCancelConfirm.value = false;
}

const validationErrors = computed(() => validate(state));
const getFieldError = (fieldPath: string): string | null => {
    const error = validationErrors.value.find(e => e.path === fieldPath);
    return error ? error.message : null;
};

const removeIngredient = (index: number) => {
    if (state.ingredients.length > 1) {
        state.ingredients.splice(index, 1);
    }
};

const validateQuantity = (event: Event) => {
    const inputValue = (event.target as HTMLInputElement).value;
    const numValue = Number(inputValue);
    if (isNaN(numValue) || numValue <= 0) error.value = 'Palun sisestage arvuline väärtus.';
    else error.value = null;
};

const unitOptions = Object.keys(Unit).filter(key => isNaN(Number(key))).map(key => ({
    label: key, 
    value: Unit[key as keyof typeof Unit] 
}));
</script>