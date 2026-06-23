import request from './request'

export function adminLogin(username: string, password: string) {
  return request.post('/admin/login', { username, password })
}
