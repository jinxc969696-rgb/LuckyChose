import request from './request'

export function generatePrediction(lotteryType: number, count: number = 5) {
  return request.post('/prediction/generate', { lotteryType, count })
}

export function getPredictionHistory(page: number, size: number) {
  return request.get('/prediction/history', { params: { page, size } })
}

export function deletePrediction(id: number) {
  return request.delete(`/prediction/${id}`)
}

export function getRemainingCount() {
  return request.get('/prediction/remaining')
}
