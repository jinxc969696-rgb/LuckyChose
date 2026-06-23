import { defineStore } from 'pinia'
import { ref } from 'vue'

export const usePredictionStore = defineStore('prediction', () => {
  const currentResult = ref<any>(null)
  const lotteryType = ref(1)
  const loading = ref(false)

  function setResult(result: any) {
    currentResult.value = result
  }

  function setLotteryType(type: number) {
    lotteryType.value = type
  }

  return { currentResult, lotteryType, loading, setResult, setLotteryType }
})
