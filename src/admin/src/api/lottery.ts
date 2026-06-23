import request from './request'

export function getLotteryData(type: number, page: number, size: number) {
  return request.get('/admin/lottery/data', { params: { type, page, size } })
}

export function createLotteryData(data: any) {
  return request.post('/admin/lottery/data', data)
}

export function updateLotteryData(id: number, data: any) {
  return request.put(`/admin/lottery/data/${id}`, data)
}

export function deleteLotteryData(id: number) {
  return request.delete(`/admin/lottery/data/${id}`)
}

export function fetchExternalData(type: number) {
  return request.post(`/admin/lottery/data/fetch?type=${type}`)
}
