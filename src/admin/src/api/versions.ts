import request from './request'

export function getVersions() {
  return request.get('/admin/versions')
}

export function createVersion(data: any) {
  return request.post('/admin/versions', data)
}

export function updateVersion(id: number, data: any) {
  return request.put(`/admin/versions/${id}`, data)
}

export function deleteVersion(id: number) {
  return request.delete(`/admin/versions/${id}`)
}
