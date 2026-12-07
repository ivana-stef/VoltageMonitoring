<script setup lang="ts">
import { ref, reactive, watch, onMounted } from 'vue';
import type { HealthStatus, Transformer } from '@/model/Transformer';
import { getTransformers, getRegions } from '@/api/transformers';
import type { PagedResult } from '@/model/PagedResult';
import type { SortBy, SortDirection, TransformerFilters } from '@/model/TransformerQuery';
import { MAX_SELECTED_TRANSFORMERS } from '@/model/ReadingsQuery';

const healthOptions: HealthStatus[] = ['Excellent', 'Good', 'Fair', 'Poor', 'Critical']

const selected = defineModel<number[]>('selected', { default: () => [] })

function isSelected(assetId: number) {
    return selected.value.includes(assetId)
}

function canSelectMore() {
    return selected.value.length < MAX_SELECTED_TRANSFORMERS
}

function toggleSelected(assetId: number) {
    selected.value = isSelected(assetId)
        ? selected.value.filter(id => id !== assetId)
        : [...selected.value, assetId]
}

const page = ref(1)
const pageSize = ref(25)
const sortBy = ref<SortBy>('name')
const sortDir = ref<SortDirection>('asc')

const draft = reactive<TransformerFilters>({})
const applied = ref<TransformerFilters>({})

const regions = ref<string[]>([])
const result = ref<PagedResult<Transformer> | null>(null)
const loading = ref(false)
const error = ref<string | null>(null)

let controller: AbortController | null = null

async function load() {
    controller?.abort()
    controller = new AbortController()
    const { signal } = controller

    loading.value = true
    error.value = null
    try {
        result.value = await getTransformers(
            {
                page: page.value,
                pageSize: pageSize.value,
                sortBy: sortBy.value,
                sortDir: sortDir.value,
                ...applied.value,
            },
            signal,
        )
    } catch (e) {
        if (signal.aborted) return
        error.value = e instanceof Error ? e.message : String(e)
    } finally {
        if (!signal.aborted) loading.value = false
    }
}

function applySearch() {
    applied.value = {
        search: draft.search?.trim() || undefined,
        region: draft.region,
        health: draft.health,
    }
    page.value = 1
}

function resetFilters() {
    draft.search = undefined
    draft.region = undefined
    draft.health = undefined
    applySearch()
}

function onSortChange({ prop, order }: { prop: string; order: 'ascending' | 'descending' | null }) {
    sortBy.value = prop as SortBy
    sortDir.value = order === 'descending' ? 'desc' : 'asc'
    page.value = 1
}

onMounted(async () => {
    try {
        regions.value = await getRegions()
    } catch {
        regions.value = []
    }
})

watch([page, pageSize, sortBy, sortDir, applied], load, { immediate: true })
</script>

<template>
    <form class="filters" @submit.prevent="applySearch">
        <el-input v-model="draft.search" placeholder="Search by name" clearable style="width: 220px" />

        <el-select v-model="draft.region" placeholder="All regions" clearable style="width: 200px">
            <el-option v-for="r in regions" :key="r" :label="r" :value="r" />
        </el-select>

        <el-select v-model="draft.health" placeholder="All health values" clearable style="width: 200px">
            <el-option v-for="h in healthOptions" :key="h" :label="h" :value="h" />
        </el-select>

        <el-button type="primary" native-type="submit">Search</el-button>
        <el-button @click="resetFilters">Reset</el-button>

        <span class="selection-count">
            {{ selected.length }} / {{ MAX_SELECTED_TRANSFORMERS }} selected for the chart
        </span>
    </form>

    <el-alert v-if="error" type="error" :title="error" show-icon :closable="false" />

    <el-table v-loading="loading" :data="result?.items ?? []" row-key="assetId" empty-text="No transformers found."
        border stripe max-height="450" :default-sort="{ prop: 'name', order: 'ascending' }" @sort-change="onSortChange">
        <el-table-column width="48" align="center">
            <template #default="{ row }">
                <el-checkbox :model-value="isSelected(row.assetId)"
                    :disabled="!isSelected(row.assetId) && !canSelectMore()"
                    :aria-label="`Show ${row.name} on the chart`" @change="toggleSelected(row.assetId)" />
            </template>
        </el-table-column>
        <el-table-column prop="name" label="Name" min-width="220" show-overflow-tooltip sortable="custom"
            :sort-orders="['ascending', 'descending']" />
        <el-table-column prop="region" label="Region" width="160" sortable="custom"
            :sort-orders="['ascending', 'descending']">
            <template #default="{ row }">{{ row.region ?? '—' }}</template>
        </el-table-column>
        <el-table-column prop="health" label="Health" width="130" sortable="custom"
            :sort-orders="['ascending', 'descending']" />
    </el-table>

    <el-pagination v-model:current-page="page" v-model:page-size="pageSize" :page-sizes="[10, 25, 50, 100]"
        :total="result?.totalCount ?? 0" layout="total, sizes, prev, pager, next" background />
</template>

<style scoped>
.filters {
    display: flex;
    flex-wrap: wrap;
    gap: 0.75rem;
    margin-bottom: 1rem;
}

.el-alert {
    margin-bottom: 1rem;
}

.selection-count {
    margin-left: auto;
    align-self: center;
    color: var(--el-text-color-secondary);
}

.el-pagination {
    margin-top: 1rem;
    justify-content: flex-end;
}
</style>
