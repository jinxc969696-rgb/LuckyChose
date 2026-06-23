import request from './request'

export function getLogs(page: number, size: number, action?: string) {
  return request.get('/admin/logs', { params: { page, size, action } })
}
