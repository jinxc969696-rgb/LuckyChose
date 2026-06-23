import request from './request'

export function getUsers(page: number, size: number) {
  return request.get('/admin/users', { params: { page, size } })
}

export function toggleUserStatus(id: number, status: number) {
  return request.put(`/admin/users/${id}/status?status=${status}`)
}

export function resetUserPassword(id: number) {
  return request.put(`/admin/users/${id}/reset-password`)
}

export function setUserLevel(id: number, level: number) {
  return request.put(`/admin/users/${id}/level?level=${level}`)
}
