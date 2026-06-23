import request from './request'

export function getHistory(type: number, page: number, size: number) {
  return request.get('/lottery/history', { params: { type, page, size } })
}

export function getLatest(type: number) {
  return request.get('/lottery/latest', { params: { type } })
}
