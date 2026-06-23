<template>
  <div class="number-card" @click="$emit('click')">
    <div class="card-header">
      <span class="card-title">第 {{ index + 1 }} 组推荐号码</span>
      <span v-if="metadata" class="card-probability">蓝球概率: {{ (metadata.blueProbability * 100).toFixed(1) }}%</span>
    </div>
    <div class="balls-row">
      <LotteryBall v-for="r in reds" :key="r" :number="r" type="red" :size="36" />
      <span class="plus-sign">+</span>
      <LotteryBall :number="blue" type="blue" :size="36" />
    </div>
    <div v-if="metadata" class="card-meta">
      <van-tag type="primary" size="small">和值 {{ metadata.sum }}</van-tag>
      <van-tag type="success" size="small">奇偶 {{ metadata.oddEven }}</van-tag>
      <van-tag type="warning" size="small">三区 {{ metadata.zoneDistribution }}</van-tag>
    </div>
  </div>
</template>

<script setup lang="ts">
import LotteryBall from './LotteryBall.vue'

defineProps<{
  reds: number[]
  blue: number
  index: number
  metadata?: {
    sum: number
    oddEven: string
    zoneDistribution: string
    blueProbability: number
  }
}>()

defineEmits(['click'])
</script>

<style scoped>
.number-card {
  background: #fff;
  border-radius: 12px;
  padding: 16px;
  margin-bottom: 12px;
  box-shadow: 0 2px 12px rgba(0,0,0,.08);
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}
.card-title { font-weight: bold; font-size: 14px; }
.card-probability { font-size: 12px; color: #909399; }
.balls-row { display: flex; align-items: center; justify-content: center; gap: 4px; margin-bottom: 10px; }
.plus-sign { font-size: 20px; color: #909399; margin: 0 8px; }
.card-meta { display: flex; gap: 8px; justify-content: center; }
</style>
