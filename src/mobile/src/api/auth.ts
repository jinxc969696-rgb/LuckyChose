import request from './request'

export function login(username: string, password: string) {
  return request.post('/auth/login', { username, password })
}

export function register(username: string, password: string, phone?: string) {
  return request.post('/auth/register', { username, password, phone })
}

export function forgotPassword(username: string, newPassword: string) {
  return request.post('/auth/forgot-password', { username, newPassword })
}
