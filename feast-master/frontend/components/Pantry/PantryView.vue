<template>
  <div>      
    <div class="flex flex-col lg:flex-row gap-4 justify-center">
      <div class="bg-fLightBrown rounded-lg shadow-lg lg:w-96 flex p-4 space-x-4 h-fit">
        <UTable v-if="data" class="w-full" :columns="columns" :rows="data" 
        :ui="{ td: {color: 'fLightText', size: 'text-lg'}, th: {font: 'font-bold',size: 'text-lg', color:'fLightText'}}">
            <template #quantity-data="{row}">
                <p>{{row.quantity}} {{Unit[row.unit]}}</p>
            </template>
            <template #actions-data="{row}">
              <PantryEditIcon @click="startEdit(row)" />
              <PantryDeleteIcon :rowId="row.id" @click="confirmDeleteRequest(row.id)" />
            </template>
        </UTable>
      </div>
      <!-- Add form -->
      <UForm :validate="validate" :state="state" class="bg-fLightBrown rounded-lg shadow-lg lg:w-96 flex p-4 space-x-4 h-fit ">
        <div class="flex gap-2 w-full">
          <div class="flex-grow">
            <h1 class="mb-4">Lisa uus:</h1>
            <UFormGroup label="Toiduaine:" name="title"
                :ui="{ label: { base: 'text-lg text-white mt-2' }, error: 'text-amber-300 font-semibold' }">
                <UInput class="bg-white text-fDarkText rounded-lg" v-model="state.title"/>
            </UFormGroup>
            <UFormGroup label="Kogus:" name="quantity"
                :ui="{ label: { base: 'text-lg text-white mt-2' }, error: 'text-amber-300 font-semibold' }">
                <UInput class="bg-white text-fDarkText rounded-lg" v-model="state.quantity"/>
            </UFormGroup>
            <UFormGroup label="Ühik:" name="unit"
                :ui="{ label: { base: 'text-lg text-white mt-2' }, error: 'text-amber-300 font-semibold' }">
                <USelect v-model="state.unit" :options="unitOptions"/>
            </UFormGroup>
            <div class="flex items-end mt-4"> 
                <UButton @click="submitPantryItem" class="mr-2">Salvesta</UButton>
                <p v-if="error" class="text-amber-300 font-semibold -translate-y-1">Esines viga, vabandust!</p>
            </div>
          </div>
        </div>
      </UForm>
    </div>
    
    <!-- Edit form -->
    <UForm :validate="validate" :state="state">
      <div v-if="editingItemId !== null" >
        <div  v-if="showEditModal" class="fixed inset-0 bg-gray-900 bg-opacity-75 flex items-center justify-center z-50">
          <div class="bg-fLightBrown rounded-lg shadow-lg p-6 md:w-1/3">
            <h1 class="mb-4 text-lg font-bold">Muuda koostisosa:</h1>
            <UFormGroup label="Toiduaine:" name="tempTitle"
                :ui="{ label: { base: 'bg- white text-lg text-white' }, error: 'text-amber-300 font-semibold' }">
                <UInput class="bg-white text-fDarkText rounded-lg" v-model="state.tempEditData.title" placeholder="Muuda toiduainet" />
            </UFormGroup>
            <UFormGroup label="Kogus:" name="tempQuantity"
                :ui="{ label: { base: 'text-lg text-white mt-2' }, error: 'text-amber-300 font-semibold' }">
              <UInput class="bg-white text-fDarkText rounded-lg" v-model="state.tempEditData.quantity" placeholder="Muuda kogust" />
            </UFormGroup>
            <UFormGroup label="Ühik:" name="tempUnit"
                :ui="{ label: { base: 'text-lg text-white mt-2' }}">
              <USelect v-model="state.tempEditData.unit" :options="unitOptions" />
            </UFormGroup>
            <div class="flex items-end mt-4">
              <UButton @click="saveEdit" class="mr-2">Salvesta</UButton>
              <UButton @click="cancelEdit" class="mr-2">Tühista</UButton>
            </div>
            
          </div>
        </div>
      </div>
    </UForm>
    <!-- Delete form -->
    <div v-if="showDeleteConfirm" class="fixed inset-0 bg-gray-900 bg-opacity-75 flex items-center justify-center z-50">
      <div class="bg-fLightBrown rounded-lg shadow-lg p-6 md:w-1/3 m-2">
        <h2 class="mb-4 text-lg font-bold text-center">Kas oled kindel, et soovid selle kirje kustutada?</h2>
        <div class="flex justify-center">
          <UButton @click="cancelDelete" class="mr-2">Tühista</UButton>
          <UButton @click="confirmDelete(selectedItemId)" class="bg-red-500 text-white">Kustuta</UButton>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { Unit, type PantryItem } from '~/types/pantryItem';
  import { ref } from 'vue';
  import type { FormError } from '#ui/types'

  const error = ref<string | null>(null);
  const editingItemId = ref<number | null>(null);
  const tempEditData = ref<{ title: string; quantity: number; unit: Unit ; userId:string} | null>(null);
  const { data } = await useAPI<PantryItem[]>(`/pantry/`);
  const showEditModal = ref<boolean>(false); 
  const showDeleteConfirm = ref<boolean>(false);
  const selectedItemId = ref<number | null>(null);

  const state = reactive({
      tempEditData: {
      title: '',
      quantity: '',
      unit: '',
    },
    quantity: '',
    unit: '',
    title: '',
});
  
const validate = (state: any): FormError[] => {
  const errors = []
  if (!state.tempEditData.title) errors.push({ path: 'tempTitle', message: 'Kohustuslik' });
  if (!state.tempEditData.quantity) errors.push({ path: 'tempQuantity', message: "Kohustuslik" });
  if (!/^\d+$/.test(state.tempEditData.quantity)) errors.push({ path: 'tempQuantity', message: "Palun sisestage arvuline väärtus" });
  if (!state.title) errors.push({ path: 'title', message: 'Kohustuslik' });
  if (!state.quantity) errors.push({ path: 'quantity', message: 'Kohustuslik' });
  if (!/^\d+$/.test(state.quantity)) errors.push({ path: 'quantity', message: "Palun sisestage arvuline väärtus" });
  if (!state.unit) errors.push({ path: 'unit', message: 'Kohustuslik' });

  return errors
}

  //DELETE
  const confirmDeleteRequest = (id: number) => {
    selectedItemId.value = id;
    showDeleteConfirm.value = true;
  };

  const confirmDelete = async (id: number | null) => {
    if (id !== null) {
      await deletePantryItem(id);
      showDeleteConfirm.value = false;
      selectedItemId.value = null;
    }
  };

  const cancelDelete = () => {
    showDeleteConfirm.value = false;
    selectedItemId.value = null;
  } ;

  const deletePantryItem = async (id: number) => {
    if (!error.value) {
      const { data: response, error: apiError, execute } = useAPIClientSide(`/pantry/${id}`, {
        method: 'DELETE',
      });
      await execute();
      if (apiError.value) error.value = apiError.value;
      else {
        const index = data.value?.findIndex(pantryItem => pantryItem.id === id);
        if (index !== undefined && index !== -1) {
          data.value?.splice(index, 1);
          if (data.value) {
            data.value = data.value.filter(pantryItem => pantryItem.id !== id);
            data.value = [...data.value]
          }
        } 
      } 
    }
  };      

  //POST
  const submitPantryItem = async () => {
    if (!state.title || !state.quantity || !state.unit) {
      error.value = 'Kõik väljad peavad olema täidetud!';
      return;
    } 
    
    error.value = null;

    const { data: responseData, error: apiError, execute } = useAPIClientSide(`/pantry`, {
      method: 'POST',
      body:JSON.stringify({
        title: state.title, 
        quantity: Number(state.quantity), 
        unit: Number(state.unit), 
      }),
    });
    await execute();

    if (apiError.value) {
      error.value = apiError.value;
    }  else if (responseData.value) {
      data.value!.push(responseData.value);
      state.title = '';
      state.quantity = '';
      state.unit = '';
      error.value = null;
    }
  };

  
  //EDIT
  const startEdit = (item: PantryItem) => {
  editingItemId.value = item.id;
  state.tempEditData.title = item.title;
  state.tempEditData.quantity = item.quantity;
  state.tempEditData.unit = item.unit;
  showEditModal.value = true;
};

    const saveEdit = async() => {
    if (!state.tempEditData.title || !state.tempEditData.quantity || !state.tempEditData.unit) {
      error.value = 'Kõik väljad peavad olema täidetud!';
      return;
    } 
    if (editingItemId.value  && !error.value) {
      const { title, quantity, unit } = state.tempEditData;
      const { data:responseData, error: apiError, execute } = useAPIClientSide(`/pantry/${editingItemId.value}`, {
        method: 'PUT',
        body: JSON.stringify({ id: editingItemId.value, title: title, quantity: Number(quantity), unit: Number(unit), userId:"4b0d0528-8e4c-4a01-9c08-0ccf1fd3fd74" }),
      });

      await execute();

      if (apiError.value) error.value = apiError.value;
      else if (responseData.value) {
        const index = data.value!.findIndex(item => item.id === editingItemId.value);
        if (index !== -1) {
        data.value!.splice(index, 1, {
          ...data.value![index],
          title,
          quantity: String(quantity),
          unit,
        });
      }
      editingItemId.value = null;
      showEditModal.value = false;
    }}
    };

  const cancelEdit = () => {
    editingItemId.value = null; 
    tempEditData.value = null;
    showEditModal.value = false;
  };

  //unit
  const unitOptions = Object.keys(Unit).filter(key => isNaN(Number(key))).map(key => ({
    label: key, 
    value: Unit[key as keyof typeof Unit] 
  }));
    
  const columns = [
    { key: "title", label: "Toiduaine" },
    { key: "quantity", label: "Kogus" },
    { key: "actions", label: "" },
  ];
</script>