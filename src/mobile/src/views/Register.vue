<template>
  <div class="register-page">
    <div class="reg-bg">
      <div class="bg-ambient a1"></div>
      <div class="bg-ambient a2"></div>
    </div>

    <div class="reg-header">
      <button class="back-btn" @click="router.back()">
        <span class="material-symbols-outlined" style="color:#fff;font-size:24px">arrow_back</span>
      </button>
      <div class="brand-icon-wrap"><span class="brand-emoji">🎯</span></div>
      <h1 class="reg-title">创建账号</h1>
      <p class="reg-sub">开启你的幸运之旅</p>
    </div>

    <div class="reg-card">
      <van-form @submit="handleRegister">
        <div class="input-group">
          <div class="input-field input-focus-ring">
            <span class="input-icon material-symbols-outlined">person</span>
            <input v-model="form.username" class="stitch-input-reset" placeholder="设置用户名" />
          </div>
        </div>
        <div class="input-group">
          <div class="input-field input-focus-ring">
            <span class="input-icon material-symbols-outlined">lock</span>
            <input v-model="form.password" type="password" class="stitch-input-reset" placeholder="设置密码" />
          </div>
        </div>
        <div class="input-group">
          <div class="input-field input-focus-ring">
            <span class="input-icon material-symbols-outlined">lock</span>
            <input v-model="form.confirmPwd" type="password" class="stitch-input-reset" placeholder="确认密码" />
          </div>
        </div>
        <div class="input-group">
          <div class="input-field input-focus-ring">
            <span class="input-icon material-symbols-outlined">phone</span>
            <input v-model="form.phone" type="tel" class="stitch-input-reset" placeholder="手机号（选填）" />
          </div>
        </div>

        <button type="submit" class="btn-primary" :disabled="loading" style="margin-top:8px">
          <span v-if="!loading">注 册</span>
          <span v-else><van-loading color="#fff" size="18" /> 注册中...</span>
        </button>
      </van-form>
      <p class="login-row">已有账号？<span class="login-link" @click="router.push('/login')">去登录</span></p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { register } from '../api/auth'
import { showToast } from 'vant'

const router = useRouter()
const authStore = useAuthStore()
const loading = ref(false)
const form = reactive({ username: '', password: '', confirmPwd: '', phone: '' })

async function handleRegister() {
  if (form.password !== form.confirmPwd) { showToast('两次密码不一致'); return }
  loading.value = true
  try {
    const res: any = await register(form.username, form.password, form.phone || undefined)
    authStore.setLogin(res.data)
    showToast({ message: '注册成功 🎉', icon: 'passed' })
    router.replace('/home')
  } catch (err: any) { showToast(err.message || '注册失败') }
  loading.value = false
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.register-page { min-height:100vh; background:linear-gradient(180deg,var(--primary) 0%,var(--primary-container) 45%,var(--bg-app) 45%); position:relative; }
.reg-bg { position:absolute; inset:0; pointer-events:none; overflow:hidden; }
.bg-ambient { position:absolute; border-radius:50%; }
.a1 { width:250px; height:250px; background:rgba(255,255,255,.06); top:-60px; left:-60px; }
.a2 { width:180px; height:180px; background:rgba(255,255,255,.06); bottom:58%; right:-50px; }
.reg-header { padding:20px var(--page-margin) 24px; position:relative; z-index:1; }
.back-btn { width:40px; height:40px; border-radius:50%; background:rgba(255,255,255,.15); border:none; display:flex; align-items:center; justify-content:center; cursor:pointer; backdrop-filter:blur(10px); margin-bottom:8px; }
.brand-icon-wrap { width:64px; height:64px; background:rgba(255,255,255,.18); backdrop-filter:blur(15px); border-radius:20px; display:flex; align-items:center; justify-content:center; margin:0 auto 16px; border:2px solid rgba(255,255,255,.2); }
.brand-emoji { font-size:32px; }
.reg-title { text-align:center; font-size:26px; font-weight:700; color:#fff; margin:0 0 4px; }
.reg-sub { text-align:center; font-size:14px; color:rgba(255,255,255,.7); margin:0; }
.reg-card { background:var(--bg-card); border-radius:32px 32px 0 0; padding:28px var(--page-margin) 24px; flex:1; }
.input-group { margin-bottom:14px; }
.input-field { position:relative; display:flex; align-items:center; background:var(--surface-container-low); border:1px solid transparent; border-radius:var(--radius-md); transition:border-color .2s,box-shadow .2s; }
.input-focus-ring:focus-within { border-color:var(--primary-container); box-shadow:0 0 0 2px rgba(255,107,53,.1); }
.input-icon { position:absolute; left:16px; color:var(--text-secondary); font-size:20px; font-variation-settings:'FILL' 0,'wght' 400; }
.stitch-input-reset { width:100%; padding:16px 16px 16px 48px; background:transparent; border:none; outline:none; font-family:var(--font-family); font-size:15px; color:var(--on-surface); }
.stitch-input-reset::placeholder { color:rgba(107,122,143,.5); }
.login-row { text-align:center; margin-top:24px; font-size:14px; color:var(--text-secondary); }
.login-link { color:var(--primary); font-weight:600; cursor:pointer; }
</style>
