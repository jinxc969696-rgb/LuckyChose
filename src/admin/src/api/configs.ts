import request from './request'

export function getConfigs() {
  return request.get('/admin/configs')
}

export function updateConfig(key: string, value: string, description?: string) {
  return request.put('/admin/configs', { configKey: key, configValue: value, description })
}
