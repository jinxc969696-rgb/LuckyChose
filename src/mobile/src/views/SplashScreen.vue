<template>
  <div class="splash-page">
    <div class="ambient-glow"></div>

    <div class="splash-content">
      <div class="brand-icon-wrap">
        <span class="brand-emoji">🎯</span>
      </div>
      <h1 class="splash-title">幸运智选</h1>
      <p class="splash-sub">基于学术算法的智能选号工具</p>

      <div class="splash-loader">
        <div class="loader-bar">
          <div class="loader-fill"></div>
        </div>
        <p class="loader-text">加载中...</p>
      </div>
    </div>

    <p class="splash-version">v1.0.0</p>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

onMounted(async () => {
  await new Promise(resolve => setTimeout(resolve, 2200))
  const token = localStorage.getItem('token')
  router.replace(token ? '/home' : '/login')
})
</script>

<style scoped>
.splash-page {
  min-height: 100vh;
  background: linear-gradient(135deg, var(--primary) 0%, var(--primary-container) 100%);
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  position: relative;
  overflow: hidden;
}

.splash-content {
  position: relative;
  z-index: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  padding: var(--page-margin);
}

.brand-icon-wrap {
  width: 100px;
  height: 100px;
  background: rgba(255,255,255,0.15);
  backdrop-filter: blur(20px);
  border-radius: 28px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 24px;
  border: 2px solid rgba(255,255,255,0.25);
  box-shadow: 0 8px 32px rgba(0,0,0,0.12);
  animation: gentleFloat 3s ease-in-out infinite;
}

.brand-emoji {
  font-size: 48px;
}

.splash-title {
  font-family: var(--font-family);
  font-size: 38px;
  font-weight: 800;
  color: #fff;
  margin: 0 0 8px;
  letter-spacing: 2px;
  text-shadow: 0 2px 8px rgba(0,0,0,0.1);
}

.splash-sub {
  font-family: var(--font-family);
  font-size: 15px;
  color: rgba(255,255,255,0.75);
  margin: 0 0 64px;
  font-weight: 400;
}

.splash-loader {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12px;
}

.loader-bar {
  width: 120px;
  height: 3px;
  background: rgba(255,255,255,0.2);
  border-radius: 2px;
  overflow: hidden;
}

.loader-fill {
  width: 40%;
  height: 100%;
  background: rgba(255,255,255,0.8);
  border-radius: 2px;
  animation: loadingBar 1.4s ease-in-out infinite;
}

.loader-text {
  font-family: var(--font-family);
  font-size: 13px;
  color: rgba(255,255,255,0.5);
  margin: 0;
}

.splash-version {
  position: absolute;
  bottom: 40px;
  font-family: var(--font-family);
  font-size: 12px;
  color: rgba(255,255,255,0.3);
  letter-spacing: 1px;
  margin: 0;
}

@keyframes gentleFloat {
  0%, 100% { transform: translateY(0); }
  50% { transform: translateY(-8px); }
}

@keyframes loadingBar {
  0% { transform: translateX(-100%); }
  100% { transform: translateX(350%); }
}
</style>
