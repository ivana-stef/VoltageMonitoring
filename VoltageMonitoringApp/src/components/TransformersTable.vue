<script setup lang="ts">
import { ref, watch, onMounted } from 'vue';
import type { HealthStatus, Transformer } from '@/model/Transformer';
import { getTransformers, getRegions } from '@/api/transformers';
import type { PagedResult } from '@/model/PagedResult';
import type { SortBy, SortDirection } from '@/model/TransformerQuery';


const page = ref(1)
const pageSize = ref(25)

const sortBy = ref<SortBy>('name')
const sortDir = ref<SortDirection>('asc')

const result = ref<PagedResult<Transformer> | null>(null)
const loading = ref(false)
const error = ref<string | null>(null)

const region = ref<string | undefined>(undefined)
const health = ref<HealthStatus | undefined>(undefined)
const regions = ref<string[]>([])

const healthOptions: HealthStatus[] = ['Excellent', 'Good', 'Fair', 'Poor', 'Critical']

let controller: AbortController | null = null

function onFilterChange() {
    page.value = 1
}

onMounted(async () => {
    try {
        regions.value = await getRegions()
    } catch {
        regions.value = []
    }
})

function onSortChange({ prop, order }: { prop: string; order: 'ascending' | 'descending' | null }) {
    sortBy.value = prop as SortBy
    sortDir.value = order === 'descending' ? 'desc' : 'asc'
    page.value = 1
}

async function load() {
    controller?.abort()
    controller = new AbortController()
    const { signal } = controller

    loading.value = true
    error.value = null
    try {
        result.value = await getTransformers({ page: page.value, pageSize: pageSize.value, sortBy: sortBy.value, sortDir: sortDir.value, region: region.value, health: health.value }, signal)
    } catch (e) {
        if (signal.aborted) return
        error.value = e instanceof Error ? e.message : String(e)
    } finally {
        if (!signal.aborted) loading.value = false
    }
}

watch([page, pageSize], load, { immediate: true })

</script>

<template>
    <el-alert v-if="error" type="error" :title="error" show-icon :closable="false" />
    <div class="filters">
        <el-select v-model="region" placeholder="All regions" clearable style="width: 200px" @change="onFilterChange">
            <el-option v-for="r in regions" :key="r" :label="r" :value="r" />
        </el-select>

        <el-select v-model="health" placeholder="All health values" clearable style="width: 200px"
            @change="onFilterChange">
            <el-option v-for="h in healthOptions" :key="h" :label="h" :value="h">
            </el-option>
        </el-select>
    </div>
    <el-table v-loading="loading" :data="result?.items ?? []" row-key="assetId" empty-text="No transformers found."
        border stripe :default-sort="{ prop: 'name', order: 'ascending' }" @sort-change="onSortChange">
        <el-table-column prop="name" label="Name" min-width="220" sortable="custom"
            :sort-orders="['ascending', 'descending']" />
        <el-table-column prop="region" label="Region" width="160" sortable="custom"
            :sort-orders="['ascending', 'descending']">
            <template #default="{ row }">{{ row.region ?? '—' }}</template>
        </el-table-column>
        <el-table-column prop="health" label="Health" width="130" sortable="custom"
            :sort-orders="['ascending', 'descending']">
            <template #default="{ row }">{{ row.health ?? '—' }}</template>
        </el-table-column>
    </el-table>

    <el-pagination v-model:current-page="page" v-model:page-size="pageSize" :page-sizes="[10, 25, 50, 100]"
        :total="result?.totalCount ?? 0" layout="total, sizes, prev, pager, next" background />
</template>

<style scoped>
.el-pagination {
    margin-top: 1rem;
    justify-content: flex-end;
}

.filters {
    display: flex;
    gap: 0.75rem;
    margin-bottom: 1rem;
}
</style>