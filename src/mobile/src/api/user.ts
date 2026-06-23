import request from './request'

export function getProfile() {
  return request.get('/user/profile')
}

export function updateProfile(data: any) {
  return request.put('/user/profile', data)
}

export function changePassword(oldPassword: string, newPassword: string) {
  return request.put('/user/password', { oldPassword, newPassword })
}
