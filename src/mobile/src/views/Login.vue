<template>
  <div class="login-page">
    <div class="login-bg">
      <div class="bg-ambient a1"></div>
      <div class="bg-ambient a2"></div>
    </div>

    <div class="login-header">
      <div class="brand-icon-wrap">
        <span class="brand-emoji">🎯</span>
      </div>
      <h1 class="login-title">欢迎回来</h1>
      <p class="login-sub">登录幸运智选，开启智能选号</p>
    </div>

    <div class="login-card">
      <van-form @submit="handleLogin">
        <!-- 用户名输入 -->
        <div class="input-group">
          <div class="input-field input-focus-ring">
            <span class="input-icon material-symbols-outlined">person</span>
            <input v-model="form.username" class="stitch-input-reset" placeholder="请输入用户名" />
          </div>
        </div>

        <!-- 密码输入 -->
        <div class="input-group">
          <div class="input-field input-focus-ring">
            <span class="input-icon material-symbols-outlined">lock</span>
            <input v-model="form.password" :type="showPwd ? 'text' : 'password'" class="stitch-input-reset" placeholder="请输入密码" />
            <button type="button" class="pwd-toggle" @click="showPwd = !showPwd">
              <span class="material-symbols-outlined">{{ showPwd ? 'visibility_off' : 'visibility' }}</span>
            </button>
          </div>
        </div>

        <div class="login-options">
          <label class="remember-row">
            <input type="checkbox" v-model="remember" class="remember-checkbox" />
            <span class="remember-label label-sm">记住我</span>
          </label>
          <span class="forgot-link label-sm" @click="router.push('/forgot-password')">忘记密码？</span>
        </div>

        <button type="submit" class="btn-primary" :disabled="loading">
          <span v-if="!loading">登 录</span>
          <span v-else class="btn-loading-inner"><van-loading color="#fff" size="18" /> 登录中...</span>
        </button>
      </van-form>

      <p class="register-row">
        还没有账号？<span class="register-link" @click="router.push('/register')">立即注册</span>
      </p>
    </div>

    <p class="login-footer label-sm">登录即表示同意《服务条款》和《隐私政策》</p>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { login } from '../api/auth'
import { showToast } from 'vant'

const router = useRouter()
const authStore = useAuthStore()
const loading = ref(false)
const showPwd = ref(false)
const remember = ref(true)
const form = reactive({ username: '', password: '' })

async function handleLogin() {
  loading.value = true
  try {
    const res: any = await login(form.username, form.password)
    authStore.setLogin(res.data)
    showToast({ message: '登录成功 🎉', icon: 'passed' })
    router.replace('/home')
  } catch (err: any) {
    showToast(err.message || '登录失败')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');

.login-page {
  min-height: 100vh;
  background: linear-gradient(180deg, var(--primary) 0%, var(--primary-container) 48%, var(--bg-app) 48%);
  position: relative;
  display: flex;
  flex-direction: column;
}

.login-bg { position: absolute; inset: 0; pointer-events: none; overflow: hidden; }
.bg-ambient { position: absolute; border-radius: 50%; }
.a1 { width: 280px; height: 280px; background: rgba(255,255,255,0.06); top: -80px; right: -60px; }
.a2 { width: 200px; height: 200px; background: rgba(255,255,255,0.06); bottom: 55%; left: -60px; }

.login-header {
  padding: 60px var(--page-margin) 32px;
  text-align: center;
  position: relative;
  z-index: 1;
}

.brand-icon-wrap {
  width: 72px; height: 72px;
  background: rgba(255,255,255,0.18);
  backdrop-filter: blur(15px);
  border-radius: 22px;
  display: flex; align-items: center; justify-content: center;
  margin: 0 auto 20px;
  border: 2px solid rgba(255,255,255,0.2);
}
.brand-emoji { font-size: 36px; }

.login-title {
  font-family: var(--font-family);
  font-size: 28px;
  font-weight: 700;
  color: #fff;
  margin: 0 0 6px;
}

.login-sub {
  font-family: var(--font-family);
  font-size: 14px;
  color: rgba(255,255,255,0.75);
  margin: 0;
}

.login-card {
  background: var(--bg-card);
  border-radius: 32px 32px 0 0;
  padding: 32px var(--page-margin) 24px;
  flex: 1;
  position: relative;
  z-index: 1;
}

.input-group { margin-bottom: 14px; }

.input-field {
  position: relative;
  display: flex;
  align-items: center;
  background: var(--surface-container-low);
  border: 1px solid transparent;
  border-radius: var(--radius-md);
  transition: border-color 0.2s, box-shadow 0.2s;
}

.input-focus-ring:focus-within {
  border-color: var(--primary-container);
  box-shadow: 0 0 0 2px rgba(255, 107, 53, 0.1);
}

.input-icon {
  position: absolute;
  left: 16px;
  color: var(--text-secondary);
  font-size: 20px;
  font-variation-settings: 'FILL' 0, 'wght' 400;
}

.stitch-input-reset {
  width: 100%;
  padding: 16px 16px 16px 48px;
  background: transparent;
  border: none;
  outline: none;
  font-family: var(--font-family);
  font-size: 15px;
  color: var(--on-surface);
}
.stitch-input-reset::placeholder { color: rgba(107, 122, 143, 0.5); }

.pwd-toggle {
  position: absolute;
  right: 12px;
  background: none;
  border: none;
  cursor: pointer;
  color: var(--text-secondary);
  display: flex;
  padding: 4px;
}
.pwd-toggle .material-symbols-outlined { font-size: 20px; }

.login-options {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin: 16px 0 28px;
}

.remember-row { display: flex; align-items: center; gap: 8px; cursor: pointer; }
.remember-checkbox { accent-color: var(--primary); width: 16px; height: 16px; }
.remember-label { color: var(--text-secondary); }
.forgot-link { color: var(--primary); cursor: pointer; }

.btn-loading-inner { display: flex; align-items: center; gap: 8px; }

.register-row { text-align: center; margin-top: 24px; font-size: 14px; color: var(--text-secondary); }
.register-link { color: var(--primary); font-weight: 600; cursor: pointer; }

.login-footer {
  text-align: center;
  padding: 20px;
  color: var(--text-secondary);
  opacity: 0.6;
  margin: 0;
  position: relative;
  z-index: 1;
}
</style>
