<template>
  <div class="admin-layout">
    <!-- Sidebar - Stitch exact design -->
    <aside class="sidebar-admin">
      <div class="sidebar-logo">
        <h1 class="display-lg" style="color:#fff;font-size:24px;margin:0;line-height:1.2">Lucky Choice</h1>
        <p class="label-md" style="color:rgba(255,255,255,.4);margin:4px 0 0;text-transform:none;letter-spacing:normal">管理后台</p>
      </div>

      <nav style="flex:1;padding:12px 0">
        <div v-for="item in navItems" :key="item.path"
          :class="['sidebar-nav-item', { 'sidebar-nav-item--active': route.path === item.path }]"
          @click="router.push(item.path)">
          <span class="material-symbols-outlined">{{ item.icon }}</span>
          <span>{{ item.label }}</span>
        </div>
      </nav>

      <div style="border-top:1px solid rgba(255,255,255,.06);padding:12px 24px">
        <div class="sidebar-nav-item" @click="handleLogout" style="color:rgba(255,255,255,.4)">
          <span class="material-symbols-outlined">logout</span>
          <span>退出登录</span>
        </div>
      </div>
    </aside>

    <!-- Main Content -->
    <div class="admin-main">
      <!-- Top Bar -->
      <header class="admin-topbar">
        <div class="topbar-left">
          <span class="material-symbols-outlined topbar-menu" style="cursor:pointer">menu</span>
          <span class="body-md" style="color:var(--secondary)">{{ currentPageTitle }}</span>
        </div>
        <div class="topbar-right">
          <div class="topbar-user">
            <div class="user-avatar-admin">{{ authStore.username.charAt(0).toUpperCase() }}</div>
            <span class="body-sm" style="font-weight:600">{{ authStore.username }}</span>
          </div>
        </div>
      </header>

      <!-- Page Content -->
      <main class="admin-content">
        <router-view />
      </main>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const navItems = [
  { path: '/dashboard', icon: 'dashboard', label: '仪表盘' },
  { path: '/lottery', icon: 'trophy', label: '开奖管理' },
  { path: '/users', icon: 'group', label: '用户管理' },
  { path: '/predictions', icon: 'receipt_long', label: '预测管理' },
  { path: '/versions', icon: 'system_update', label: '版本管理' },
  { path: '/configs', icon: 'settings', label: '系统设置' },
  { path: '/logs', icon: 'history', label: '操作日志' },
]

const pageTitles: Record<string, string> = {
  '/dashboard': '仪表盘',
  '/lottery': '开奖管理',
  '/users': '用户管理',
  '/predictions': '预测管理',
  '/versions': '版本管理',
  '/configs': '系统设置',
  '/logs': '操作日志',
}
const currentPageTitle = computed(() => pageTitles[route.path] || route.path)

function handleLogout() {
  authStore.logout()
  router.push('/login')
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');

.admin-layout { display: flex; min-height: 100vh; }

.admin-main {
  margin-left: var(--sidebar-width);
  flex: 1;
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.admin-topbar {
  background: var(--surface-container-lowest);
  border-bottom: 1px solid var(--divider);
  padding: 16px var(--spacing-xl);
  display: flex;
  justify-content: space-between;
  align-items: center;
  position: sticky;
  top: 0;
  z-index: 50;
}

.topbar-left { display: flex; align-items: center; gap: 16px; }
.topbar-menu { color: var(--secondary); font-size: 24px; }

.topbar-right { display: flex; align-items: center; gap: 16px; }
.topbar-user { display: flex; align-items: center; gap: 10px; }

.user-avatar-admin {
  width: 32px; height: 32px; border-radius: 50%;
  background: var(--primary-container);
  display: flex; align-items: center; justify-content: center;
  color: #fff; font-weight: 700; font-size: 14px;
}

.admin-content {
  padding: var(--spacing-xl);
  flex: 1;
  max-width: var(--container-max);
  width: 100%;
  box-sizing: border-box;
}
</style>
