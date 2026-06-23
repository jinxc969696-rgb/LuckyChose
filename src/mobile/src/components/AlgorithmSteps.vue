<template>
  <div class="algorithm-steps">
    <van-steps :active="currentStep" direction="vertical">
      <van-step v-for="(step, i) in steps" :key="i">
        <template #title>{{ step.title }}</template>
        <template #description>
          <p>{{ step.description }}</p>
          <div v-if="i === currentStep && step.detail" class="step-detail">
            {{ step.detail }}
          </div>
        </template>
      </van-step>
    </van-steps>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  currentStep: number
  steps: { title: string; description: string; detail?: string }[]
}>()
</script>

<style scoped>
.algorithm-steps { padding: 16px 0; }
.step-detail {
  margin-top: 8px;
  padding: 12px;
  background: #f5f7fa;
  border-radius: 8px;
  font-size: 13px;
  color: #606266;
  line-height: 1.6;
}
</style>
