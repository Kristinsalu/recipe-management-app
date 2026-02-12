<template>
    <div class="flex flex-wrap gap-1">
        <UBadge 
            v-for="p in limitedPreferences" 
            :key="p.label" 
            :size="validSize" 
            color="primary" 
            variant="subtle"
            :label="p.label"
        />
        <p v-if="max">...</p>
    </div>
</template>

<script setup lang="ts">
import type { Preference } from '~/types';
import { computed } from 'vue';

const props = defineProps<{ 
    preferences: Preference[]
    size?: string // sm, md, lg, xs
    max?: number 
}>();

const validSize = computed(() => {
    return ["xs", "sm", "md", "lg"].includes(props.size) ? props.size : "sm";
});

const limitedPreferences = computed(() => {
    return props.max ? props.preferences.slice(0, props.max) : props.preferences;
});
</script>
