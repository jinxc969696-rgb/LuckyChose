<template>
  <div class="admin-dashboard">
    <!-- Stats Cards -->
    <div class="stats-grid">
      <div class="stat-card-admin" v-for="card in stats" :key="card.label">
        <div class="label-md" style="color:var(--secondary);margin-bottom:8px">{{ card.label }}</div>
        <div class="stat-value">{{ card.value.toLocaleString() }}</div>
        <div class="body-sm" style="color:var(--outline-variant);margin-top:4px">{{ card.sub }}</div>
      </div>
    </div>

    <!-- Charts Row -->
    <div style="display:grid;grid-template-columns:2fr 1fr;gap:24px;margin-top:24px">
      <div class="admin-card">
        <div class="page-header-admin" style="margin-bottom:16px">
          <h3 class="headline-sm" style="margin:0;font-size:16px">预测趋势</h3>
        </div>
        <div ref="trendRef" style="height:280px"></div>
      </div>
      <div class="admin-card">
        <div class="page-header-admin" style="margin-bottom:16px">
          <h3 class="headline-sm" style="margin:0;font-size:16px">彩种分布</h3>
        </div>
        <div ref="pieRef" style="height:280px"></div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { getDashboard } from '../../api/dashboard'
import * as echarts from 'echarts'

const trendRef = ref<HTMLElement>()
const pieRef = ref<HTMLElement>()
let trendChart: any = null
let pieChart: any = null

const stats = ref([
  { label: '用户总数', value: 0, sub: '注册用户' },
  { label: '今日注册', value: 0, sub: '新增用户' },
  { label: '预测总数', value: 0, sub: '累计预测' },
  { label: '今日预测', value: 0, sub: '今日生成' },
])

onMounted(async () => {
  try {
    const res: any = await getDashboard()
    const d = res.data
    if (d) {
      stats.value[0].value = d.totalUsers || 0
      stats.value[1].value = d.todayRegisterUsers || 0
      stats.value[2].value = d.totalPredictions || 0
      stats.value[3].value = d.todayPredictions || 0
    }

    trendChart = echarts.init(trendRef.value!)
    trendChart.setOption({
      grid: { left: 50, right: 20, bottom: 30, top: 10 },
      xAxis: { type: 'category', data: d?.predictionTrend?.map((t: any) => t.date) || [], axisLine: { show: false }, axisTick: { show: false } },
      yAxis: { type: 'value', splitLine: { lineStyle: { color: '#e2e8f0' } }, axisLabel: { fontSize: 12 } },
      series: [{ data: d?.predictionTrend?.map((t: any) => t.count) || [], type: 'line', smooth: true, symbol: 'circle', symbolSize: 6, lineStyle: { width: 2, color: '#ff6b35' }, areaStyle: { color: new echarts.graphic.LinearGradient(0,0,0,1,[{offset:0,color:'rgba(255,107,53,.15)'},{offset:1,color:'rgba(255,107,53,.01)'}]) }, itemStyle: { color: '#ff6b35' } }],
      tooltip: { trigger: 'axis' },
    })

    pieChart = echarts.init(pieRef.value!)
    pieChart.setOption({
      tooltip: { trigger: 'item', formatter: '{b}: {c} ({d}%)' },
      series: [{ type: 'pie', radius: ['45%','70%'], center: ['50%','50%'], data: d?.lotteryDistribution || [], label: { show: true, formatter: '{b}\n{d}%', fontSize: 12 }, itemStyle: { borderRadius: 4, color: (params: any) => { const colors = ['#ff6b35','#585e6c','#38a169','#d69e2e']; return colors[params.dataIndex] || '#909399' } } }],
    })

    window.addEventListener('resize', () => { trendChart?.resize(); pieChart?.resize() })
  } catch(_) {}
})

onUnmounted(() => { trendChart?.dispose(); pieChart?.dispose() })
</script>

<style scoped>
.stats-grid { display:grid; grid-template-columns:repeat(4,1fr); gap:20px; }
</style>
