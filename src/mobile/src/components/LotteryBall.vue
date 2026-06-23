<template>
  <span :class="['lottery-ball', type]" :style="ballStyle">{{ number }}</span>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(defineProps<{
  number: number
  type?: 'red' | 'blue'
  size?: number
}>(), { type: 'red', size: 28 })

const ballStyle = computed(() => ({
  width: `${props.size}px`,
  height: `${props.size}px`,
  lineHeight: `${props.size}px`,
  fontSize: `${Math.max(12, props.size * 0.45)}px`,
}))
</script>

<style scoped>
.lottery-ball {
  display: inline-block;
  border-radius: 50%;
  text-align: center;
  color: #fff;
  font-weight: bold;
  margin: 0 3px;
  box-shadow: 0 2px 4px rgba(0,0,0,.2);
}
.red {
  background: linear-gradient(135deg, #f56c6c, #e02020);
}
.blue {
  background: linear-gradient(135deg, #409eff, #1a7fd1);
}
</style>
