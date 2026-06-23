<template>
  <div class="profile-page">
    <header class="profile-header">
      <div class="header-top">
        <span class="material-symbols-outlined" style="color:#fff;cursor:pointer">menu</span>
        <h1 class="headline-lg-mobile" style="color:#fff;margin:0">我的</h1>
        <span class="material-symbols-outlined" style="color:#fff;cursor:pointer">notifications</span>
      </div>
    </header>

    <main class="profile-body">
      <!-- User Card -->
      <div class="stitch-card user-card">
        <div class="user-info">
          <div class="user-avatar">{{ authStore.username.charAt(0).toUpperCase() }}</div>
          <div>
            <h2 class="headline-lg-mobile" style="margin:0">{{ authStore.username }}</h2>
            <p class="body-md" style="color:var(--text-secondary);margin:2px 0 0">UID: {{ authStore.user?.id || '--' }}</p>
          </div>
          <span class="material-symbols-outlined" style="color:var(--text-secondary);margin-left:auto">chevron_right</span>
        </div>
        <div class="user-stats">
          <div class="us-item"><span class="number-display" style="color:var(--primary)">{{ predCount }}</span><span class="label-sm" style="color:var(--text-secondary)">已生成 组</span></div>
          <div class="us-divider"></div>
          <div class="us-item"><span class="number-display" style="color:var(--primary)">{{ savedCount }}</span><span class="label-sm" style="color:var(--text-secondary)">已保存 组</span></div>
        </div>
      </div>

      <!-- Menu List -->
      <div class="stitch-card menu-card">
        <div class="menu-item" @click="showChangePwd=true">
          <span class="material-symbols-outlined" style="color:var(--primary)">lock</span>
          <span class="card-title" style="flex:1">修改密码</span>
          <span class="material-symbols-outlined" style="color:var(--text-secondary);font-size:18px">chevron_right</span>
        </div>
        <div class="menu-item">
          <span class="material-symbols-outlined" style="color:var(--primary)">shield</span>
          <span class="card-title" style="flex:1">账号与安全</span>
          <span class="material-symbols-outlined" style="color:var(--text-secondary);font-size:18px">chevron_right</span>
        </div>
        <div class="menu-item" @click="router.push('/settings')">
          <span class="material-symbols-outlined" style="color:var(--primary)">settings</span>
          <span class="card-title" style="flex:1">偏好设置</span>
          <span class="material-symbols-outlined" style="color:var(--text-secondary);font-size:18px">chevron_right</span>
        </div>
        <div class="menu-item">
          <span class="material-symbols-outlined" style="color:var(--primary)">database</span>
          <span class="card-title" style="flex:1">数据管理</span>
          <span class="material-symbols-outlined" style="color:var(--text-secondary);font-size:18px">chevron_right</span>
        </div>
        <div class="menu-item">
          <span class="material-symbols-outlined" style="color:var(--primary)">menu_book</span>
          <span class="card-title" style="flex:1">关于我们</span>
          <span class="material-symbols-outlined" style="color:var(--text-secondary);font-size:18px">chevron_right</span>
        </div>
        <div class="menu-item" style="border-bottom:none">
          <span class="material-symbols-outlined" style="color:var(--primary)">chat_bubble</span>
          <span class="card-title" style="flex:1">用户反馈</span>
          <span class="material-symbols-outlined" style="color:var(--text-secondary);font-size:18px">chevron_right</span>
        </div>
      </div>

      <button class="logout-btn" @click="handleLogout">
        <span class="material-symbols-outlined" style="color:var(--error)">logout</span>
        <span class="card-title" style="color:var(--error);font-weight:600">退出登录</span>
      </button>

      <p class="version-label label-sm">Lucky Choice v1.0.0</p>
    </main>

    <van-dialog v-model:show="showChangePwd" title="修改密码" show-cancel-button
      confirm-button-color="var(--primary)" @confirm="handleChangePwd">
      <div style="padding:16px">
        <div class="input-group" style="margin-bottom:12px">
          <div class="input-field">
            <input v-model="pwdForm.oldPassword" type="password" class="stitch-input-reset" placeholder="当前密码" />
          </div>
        </div>
        <div class="input-group">
          <div class="input-field">
            <input v-model="pwdForm.newPassword" type="password" class="stitch-input-reset" placeholder="新密码" />
          </div>
        </div>
      </div>
    </van-dialog>

    <nav class="bottom-nav-stitch">
      <div class="nav-item-stitch" @click="router.push('/home')">
        <span class="material-symbols-outlined">auto_awesome</span><span class="label-sm">智选</span>
      </div>
      <div class="nav-item-stitch" @click="router.push('/history')">
        <span class="material-symbols-outlined">history</span><span class="label-sm">记录</span>
      </div>
      <div class="nav-item-stitch nav-item-stitch--active">
        <span class="material-symbols-outlined" style="font-variation-settings:'FILL' 1">person</span><span class="label-sm">我的</span>
      </div>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { changePassword } from '../api/user'
import { getPredictionHistory } from '../api/prediction'
import { showToast } from 'vant'

const router = useRouter()
const authStore = useAuthStore()
const showChangePwd = ref(false)
const predCount = ref(0)
const savedCount = ref(0)
const pwdForm = ref({ oldPassword: '', newPassword: '' })

onMounted(async () => {
  try { const res:any = await getPredictionHistory(1,1); predCount.value = res.data?.total || 0 } catch(_) {}
})

function handleLogout() { authStore.logout(); router.replace('/login') }

async function handleChangePwd() {
  if (!pwdForm.value.oldPassword || !pwdForm.value.newPassword) { showToast('请填写完整'); return }
  try {
    await changePassword(pwdForm.value.oldPassword, pwdForm.value.newPassword)
    showToast({ message:'密码修改成功 ✅', icon:'passed' })
    pwdForm.value = { oldPassword:'', newPassword:'' }
  } catch(err:any) { showToast(err.message) }
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.profile-page { min-height:100vh; background:var(--bg-app); padding-bottom:80px; }
.profile-header {
  background:linear-gradient(135deg,var(--primary) 0%,var(--primary-container) 100%);
  padding: 20px var(--page-margin) 48px;
  border-radius:0 0 28px 28px;
}
.header-top { display:flex; justify-content:space-between; align-items:center; }
.profile-body { padding:0 var(--page-margin); margin-top:-24px; }
.user-card { position:relative; overflow:hidden; }
.user-info { display:flex; align-items:center; gap:12px; margin-bottom:16px; }
.user-avatar { width:60px; height:60px; border-radius:50%; border:2px solid var(--primary-container); display:flex; align-items:center; justify-content:center; font-size:26px; font-weight:700; color:var(--primary); background:var(--primary-fixed); }
.user-stats { display:flex; align-items:center; border-top:1px solid var(--divider); padding-top:16px; }
.us-item { flex:1; display:flex; flex-direction:column; align-items:center; gap:2px; }
.us-divider { width:1px; height:32px; background:var(--divider); }
.menu-card { margin-top:16px; padding:0; }
.menu-item { display:flex; align-items:center; gap:12px; padding:16px 20px; border-bottom:1px solid var(--divider); cursor:pointer; transition:background .2s; }
.menu-item:active { background:rgba(0,0,0,.03); }
.logout-btn { width:100%; display:flex; align-items:center; justify-content:center; gap:8px; margin-top:20px; padding:16px; background:var(--surface-container-lowest); border:none; border-radius:var(--radius-lg); cursor:pointer; box-shadow:var(--shadow-card); }
.version-label { text-align:center; margin-top:20px; color:var(--text-secondary); opacity:.5; }
.input-group { margin-bottom:12px; }
.input-field { display:flex; align-items:center; background:var(--surface-container-low); border-radius:var(--radius-md); padding:0 16px; }
.stitch-input-reset { width:100%; padding:14px 0; background:transparent; border:none; outline:none; font-family:var(--font-family); font-size:15px; }
</style>
