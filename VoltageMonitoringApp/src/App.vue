<script setup lang="ts">
import TransformersTable from '@/components/TransformersTable.vue'
</script>

<template>
  <main class="page">
    <header>
      <h1>Voltage monitoring</h1>
    </header>

    <el-card shadow="never" class="section">
      <template #header>Transformers</template>
      <TransformersTable />
    </el-card>

    <el-card shadow="never" class="section">
      <template #header>Voltage</template>
      <!-- VoltageChart comes here -->
      <el-empty description="Select transformers in the table to see their voltage." :image-size="60" />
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