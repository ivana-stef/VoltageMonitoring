<script setup lang="ts">
import { computed, ref, watch } from 'vue';
import { use, type ComposeOption } from 'echarts/core';
import { CanvasRenderer } from 'echarts/renderers';
import { LineChart, type LineSeriesOption } from 'echarts/charts';
import {
    GridComponent,
    LegendComponent,
    type GridComponentOption,
    type LegendComponentOption,
} from 'echarts/components';
import VChart from 'vue-echarts';
import { getReadings } from '@/api/readings';
import type { ReadingsResult } from '@/model/Readings';
import type { BucketSize } from '@/model/ReadingsQuery';

use([CanvasRenderer, LineChart, GridComponent, LegendComponent]);

type ChartOption = ComposeOption<LineSeriesOption | GridComponentOption | LegendComponentOption>

const props = defineProps<{
    assetIds: number[]
}>()

function utcMidnight(day: Date, addDays = 0): Date {
    return new Date(Date.UTC(day.getFullYear(), day.getMonth(), day.getDate() + addDays))
}

const days = defineModel<[Date, Date]>('days', { required: true })
const bucket = defineModel<BucketSize>('bucket', { required: true })

const from = computed(() => utcMidnight(days.value[0]))
const to = computed(() => utcMidnight(days.value[1], 1))

const firstDayText = computed(() => from.value.toISOString().slice(0, 10))
const lastDayText = computed(() => utcMidnight(days.value[1]).toISOString().slice(0, 10))

const seriesWithData = computed(() => result.value?.series.filter(s => s.points.length > 0) ?? [])
const namesWithoutData = computed(() =>
    result.value?.series.filter(s => s.points.length === 0).map(s => s.name) ?? [])

const result = ref<ReadingsResult | null>(null)
const loading = ref(false)
const error = ref<string | null>(null)

let controller: AbortController | null = null

async function load() {
    controller?.abort()

    if (props.assetIds.length === 0) {
        result.value = null
        loading.value = false
        return
    }

    controller = new AbortController()
    const { signal } = controller

    loading.value = true
    error.value = null
    try {
        result.value = await getReadings(
            { assetIds: props.assetIds, from: from.value, to: to.value, bucket: bucket.value },
            signal,
        )
    } catch (e) {
        if (signal.aborted) return
        error.value = e instanceof Error ? e.message : String(e)
        result.value = null
    } finally {
        if (!signal.aborted) loading.value = false
    }
}

watch([() => props.assetIds, from, to, bucket], load, { immediate: true })

const option = computed<ChartOption>(() => ({
    useUTC: true,
    legend: { top: 0 },
    grid: { left: 70, right: 24, top: 40, bottom: 40 },
    xAxis: { type: 'time' },
    yAxis: {
        type: 'value',
        name: 'Voltage (V)',
        scale: true,
    },
    series: seriesWithData.value.map(s => ({
        name: s.name,
        type: 'line',
        showSymbol: false,
        data: s.points.map(p => [p.time, p.avg]),
    })),
}))
</script>

<template>
    <div class="controls">
        <el-date-picker v-model="days" type="daterange" :clearable="false"
            start-placeholder="First day" end-placeholder="Last day" range-separator="to" />

        <el-radio-group v-model="bucket">
            <el-radio-button value="Hour">Hourly</el-radio-button>
            <el-radio-button value="Day">Daily</el-radio-button>
        </el-radio-group>

        <span class="hint">Days in UTC</span>
    </div>

    <el-empty v-if="assetIds.length === 0" description="Select transformers in the table to see their voltage."
        :image-size="60" />

    <el-alert v-else-if="error" type="error" :title="error"
        description="Change the time range or bucket to try again." show-icon :closable="false" />

    <div v-else v-loading="loading" class="chart-area">
        <el-empty v-if="result && seriesWithData.length === 0" :image-size="60"
            :description="`No readings between ${firstDayText} and ${lastDayText} (UTC) for the selected transformers.`" />

        <template v-else>
            <p v-if="namesWithoutData.length > 0" class="note">
                No readings in this range for: {{ namesWithoutData.join(', ') }}
            </p>
            <div class="chart">
                <v-chart :option="option" :update-options="{ replaceMerge: ['series'] }" autoresize />
            </div>
        </template>
    </div>
</template>

<style scoped>
.controls {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 0.75rem;
    margin-bottom: 1rem;
}

.hint {
    color: var(--el-text-color-secondary);
}

.chart-area {
    min-height: 200px;}

.note {
    margin: 0 0 0.5rem;
    color: var(--el-text-color-secondary);
}

.chart {
    height: 380px;}
</style>
