<script setup lang="ts">
import { ref, onMounted } from 'vue';
import type { Transformer } from '@/model/Transformer';
import { getTransformers } from '@/api/transformers';
import type { PagedResult } from '@/model/PagedResult';

const result = ref<PagedResult<Transformer> | null>(null)
const loading = ref(false)
const error = ref<string | null>(null)

async function load() {
    loading.value = true
    error.value = null
    try {
        result.value = await getTransformers()
    } catch (e) {
        error.value = e instanceof Error ? e.message : String(e)
    } finally {
        loading.value = false
    }
}

onMounted(load)

</script>

<template>
    <p v-if="loading">Loading transformers…</p>
    <p v-else-if="error" role="alert">{{ error }}</p>
    <p v-else-if="result && result.items.length === 0">No transformers found.</p>

    <table v-else-if="result">
        <thead>
            <tr>
                <th>Name</th>
                <th>Region</th>
                <th>Health Status</th>
            </tr>
        </thead>
        <tbody>
            <tr v-for="transformer in result?.items" :key="transformer.assetId">
                <td>{{ transformer.name }}</td>
                <td>{{ transformer.region || 'N/A' }}</td>
                <td>{{ transformer.health }}</td>
            </tr>
        </tbody>
    </table>
    <p v-if="result">Showing {{ result.items.length }} of {{ result.totalCount }} transformers</p>
</template>

<style scoped>
table {
    border-collapse: collapse;
}

th,
td {
    padding: 0.4rem 0.8rem;
    border-bottom: 1px solid #ddd;
    text-align: left;
}
</style>