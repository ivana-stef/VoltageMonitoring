<script setup lang="ts">
import { ref } from 'vue'
import TransformersTable from '@/components/TransformersTable.vue'
import VoltageChart from '@/components/VoltageChart.vue'
import type { BucketSize } from '@/model/ReadingsQuery'

function lastDays(count: number): [Date, Date] {
  const today = new Date()
  return [new Date(today.getFullYear(), today.getMonth(), today.getDate() - (count - 1)), today]
}

const selectedIds = ref<number[]>([])
const days = ref<[Date, Date]>(lastDays(7))
const bucket = ref<BucketSize>('Hour')
</script>

<template>
  <main class="page">
    <header>
      <h1>Voltage monitoring</h1>
    </header>

    <el-card shadow="never" class="section">
      <template #header>Transformers</template>
      <TransformersTable v-model:selected="selectedIds" />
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