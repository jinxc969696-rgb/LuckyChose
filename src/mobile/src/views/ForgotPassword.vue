<template>
  <div class="forgot-page">
    <header class="forgot-header">
      <button class="back-btn" @click="router.back()">
        <span class="material-symbols-outlined" style="color:var(--primary);font-size:24px">arrow_back</span>
      </button>
    </header>

    <main class="forgot-body">
      <div class="forgot-icon">
        <span class="material-symbols-outlined" style="font-size:48px;color:var(--primary)">lock_reset</span>
      </div>
      <h1 class="headline-lg-mobile" style="text-align:center;margin:0 0 4px">重置密码</h1>
      <p class="body-md" style="text-align:center;color:var(--text-secondary);margin:0 0 32px">为了您的账号安全，请定期更换密码</p>

      <div class="input-group">
        <div class="input-field">
          <span class="material-symbols-outlined input-icon">person</span>
          <input v-model="form.username" class="stitch-input-reset" placeholder="用户名" />
        </div>
      </div>
      <div class="input-group">
        <div class="input-field">
          <span class="material-symbols-outlined input-icon">lock</span>
          <input v-model="form.newPassword" type="password" class="stitch-input-reset" placeholder="新密码" />
        </div>
      </div>

      <button class="btn-primary" @click="handleReset" :disabled="loading" style="margin-top:8px">
        <span v-if="!loading">确认重置</span>
        <span v-else><van-loading color="#fff" size="18" /> 处理中...</span>
      </button>

      <p class="back-link-row">
        <span class="back-link" @click="router.push('/login')">想起密码了？去登录</span>
      </p>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { forgotPassword } from '../api/auth'
import { showToast } from 'vant'

const router = useRouter()
const loading = ref(false)
const form = reactive({ username: '', newPassword: '' })

async function handleReset() {
  if (!form.username || !form.newPassword) { showToast('请填写完整信息'); return }
  loading.value = true
  try {
    await forgotPassword(form.username, form.newPassword)
    showToast({ message:'密码重置成功 ✅', icon:'passed' })
    router.push('/login')
  } catch(err:any) { showToast(err.message) }
  loading.value = false
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.forgot-page { min-height:100vh; background:var(--bg-app); }
.forgot-header { padding:16px var(--page-margin); }
.back-btn { width:40px; height:40px; border-radius:50%; border:none; background:var(--surface-container); display:flex; align-items:center; justify-content:center; cursor:pointer; }
.forgot-body { padding:0 var(--page-margin) 40px; }
.forgot-icon { text-align:center; padding:20px 0; }
.input-group { margin-bottom:14px; }
.input-field { position:relative; display:flex; align-items:center; background:var(--surface-container-low); border:1px solid transparent; border-radius:var(--radius-md); }
.input-field:focus-within { border-color:var(--primary-container); box-shadow:0 0 0 2px rgba(255,107,53,.1); }
.input-icon { position:absolute; left:16px; color:var(--text-secondary); font-size:20px; }
.stitch-input-reset { width:100%; padding:16px 16px 16px 48px; background:transparent; border:none; outline:none; font-family:var(--font-family); font-size:15px; }
.back-link-row { text-align:center; margin-top:24px; }
.back-link { font-size:14px; color:var(--primary); cursor:pointer; text-decoration:underline; }
</style>
