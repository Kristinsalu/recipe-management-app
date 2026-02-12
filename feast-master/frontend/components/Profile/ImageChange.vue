<template>
    <div>
        <div class="bg-fLightBrown rounded-lg shadow-lg p-4">
            <h2 class="mb-2">Muuda profiilipilti</h2>
            <div class="grid grid-cols-[1fr_auto] items-center gap-2 w-full">
                <UInput type="file" accept="image/*" size="md" @change="setImage"  icon="i-heroicons-folder" />
                <UButton @click="uploadProfileImage">Kasuta pilti</UButton>
            </div>
        </div>
        <div v-if="showResultMessage" class="fixed inset-0 bg-gray-900 bg-opacity-75 flex items-center justify-center z-50">
            <div class="bg-fLightBrown rounded-lg shadow-lg p-6 w-1/5">
                <p class="mb-4">{{ resultMessage }}</p>
                <div class="flex justify-end">
                    <UButton @click="showResultMessage = !showResultMessage">OK</UButton>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts" >
import { ref } from 'vue';
import { useAPIClientSide } from '~/composables/useAPIClientSide';

const selectedFile = ref<File>(); 
const showResultMessage = ref<boolean>(false);
const resultMessage = ref<String>('');

const setImage = (files: FileList | null) => {
    if (files && files.length > 0) {
        selectedFile.value = files[0]; 
    } else {
        console.log('No file selected');
    }
};

const uploadProfileImage = async () => {
    if (selectedFile.value) {
        const formData = new FormData();
        formData.append('file', selectedFile.value);

        try {
            const {error: apiError, data, execute} = useAPIClientSide(
                'accounts/update-profile-image', {   
                    method: 'POST',
                    body: formData,
                }
            );
            await execute();
            if (apiError.value){
                resultMessage.value = "Esines viga. Palun proovige hiljem uuesti."
                showResultMessage.value = true;
                throw new Error(apiError.value);
            } 
            resultMessage.value = "Pildi muutmine õnnestus. Uue pildi ilmumine vana asemele võib võtta natuke aega."
            showResultMessage.value = true;
        } 
        catch (error) {
            console.error('Error uploading the image:', error);
        }

        setTimeout(() => {
            showResultMessage.value = false;
        }, 10000);
    }
};
</script>
