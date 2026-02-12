<template>
    <USelectMenu v-model="localSelected" :options="options" multiple :placeholder="label" :class="class"/>
</template>

<script setup lang="ts">
import type { Preference } from '~/types/preference';

const props = defineProps<{ 
    label: string, 
    class?: string,
    selected: Preference['id'][],
    options: Preference[]
}>();

const emit = defineEmits(['update:selected']);

const localSelected = computed({
    get: () => props.selected.map(id =>
            props.options.find(option => option.id === id) 
        ).filter(Boolean) as Preference[],
    set: (value: Preference[]) => {
        const selectedIds = value.map(item => item.id); 
        emit('update:selected', selectedIds);
    },
});
</script>

