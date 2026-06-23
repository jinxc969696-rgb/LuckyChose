<template>
  <div class="admin-login-page">
    <div class="login-left-panel">
      <div class="brand-section">
        <h1 class="display-lg" style="color:#fff;font-size:36px;margin:0 0 8px">Lucky Choice</h1>
        <p class="label-md" style="color:rgba(255,255,255,.5);text-transform:none;letter-spacing:normal;font-size:14px">幸运智选 · 管理后台</p>
      </div>
      <div class="feature-list">
        <div class="feature-row"><span class="material-symbols-outlined">check_circle</span> 开奖数据管理</div>
        <div class="feature-row"><span class="material-symbols-outlined">check_circle</span> 用户与权限管理</div>
        <div class="feature-row"><span class="material-symbols-outlined">check_circle</span> 系统配置与版本控制</div>
        <div class="feature-row"><span class="material-symbols-outlined">check_circle</span> 操作日志审计</div>
      </div>
    </div>
    <div class="login-right-panel">
      <div class="login-form-card">
        <h2 class="headline-sm" style="margin:0 0 4px">管理员登录</h2>
        <p class="body-md" style="color:var(--secondary);margin:0 0 32px">请输入您的账户信息</p>

        <div class="form-group">
          <label class="admin-label">用户名</label>
          <input v-model="form.username" class="admin-input" placeholder="请输入用户名" />
        </div>
        <div class="form-group">
          <label class="admin-label">密码</label>
          <input v-model="form.password" type="password" class="admin-input" placeholder="请输入密码" @keyup.enter="handleLogin" />
        </div>

        <button class="btn-admin-primary" style="width:100%;justify-content:center;padding:12px;margin-top:8px" :disabled="loading" @click="handleLogin">
          {{ loading ? '登录中...' : '登录' }}
        </button>

        <p class="label-sm" style="color:var(--outline-variant);text-align:center;margin:20px 0 0">默认账号 admin / admin123</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../../stores/auth'
import { adminLogin } from '../../api/auth'
import { ElMessage } from 'element-plus'

const router = useRouter()
const authStore = useAuthStore()
const loading = ref(false)
const form = reactive({ username: 'admin', password: 'admin123' })

async function handleLogin() {
  if (!form.username || !form.password) { ElMessage.warning('请填写完整信息'); return }
  loading.value = true
  try {
    const res: any = await adminLogin(form.username, form.password)
    authStore.setLogin(res.data)
    ElMessage.success('登录成功')
    router.push('/dashboard')
  } catch (err: any) {
    ElMessage.error(err.message || '登录失败')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.admin-login-page {
  min-height: 100vh;
  display: flex;
  background: var(--sidebar-bg);
}
.login-left-panel {
  flex: 1;
  display: flex;
  flex-direction: column;
  justify-content: center;
  padding: 80px;
}
.brand-section { margin-bottom: 60px; }
.feature-list { display: flex; flex-direction: column; gap: 20px; }
.feature-row { display: flex; align-items: center; gap: 12px; color: rgba(255,255,255,.6); font-size: 15px; }
.feature-row .material-symbols-outlined { color: var(--primary-container); font-size: 22px; }
.login-right-panel {
  width: 440px;
  background: var(--surface);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 60px 40px;
}
.login-form-card { width: 100%; }
.form-group { margin-bottom: 20px; }
</style>
