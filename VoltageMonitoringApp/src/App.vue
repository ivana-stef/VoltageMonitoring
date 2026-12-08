<script setup lang="ts">
import { ref, watch } from 'vue'
import TransformersTable from '@/components/TransformersTable.vue'
import VoltageChart from '@/components/VoltageChart.vue'
import type { BucketSize } from '@/model/ReadingsQuery'
import type { TransformerFilters } from '@/model/TransformerQuery'
import { readUrlState, writeUrlState } from './urlState'

function lastDays(count: number): [Date, Date] {
  const today = new Date()
  return [new Date(today.getFullYear(), today.getMonth(), today.getDate() - (count - 1)), today]
}

const initial = readUrlState({ filters: {}, ids: [], days: lastDays(7), bucket: 'Hour' })

const filters = ref<TransformerFilters>(initial.filters)
const selectedIds = ref<number[]>(initial.ids)
const days = ref<[Date, Date]>(initial.days)
const bucket = ref<BucketSize>(initial.bucket)

watch(
  [filters, selectedIds, days, bucket],
  () => writeUrlState({ filters: filters.value, ids: selectedIds.value, days: days.value, bucket: bucket.value }),
  { immediate: true },
)

</script>

<template>
  <main class="page">
    <header>
      <h1>Voltage monitoring</h1>
    </header>

    <el-card shadow="never" class="section">
      <template #header>Transformers</template>
      <TransformersTable v-model:selected="selectedIds" v-model:filters="filters" />
    </el-card>

    <el-card shadow="never" class="section">
      <template #header>Voltage</template>
      <VoltageChart :asset-ids="selectedIds" v-model:days="days" v-model:bucket="bucket" />
    </el-card>
  </main>
</template>


<style scoped>
.page {
  max-width: 1200px;
  margin: 0 auto;
  padding: 1.5rem;
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

h1 {
  margin: 0;
  font-size: 1.5rem;
}
</style>