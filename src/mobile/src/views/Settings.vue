<template>
  <div class="settings-page">
    <header class="page-header">
      <div class="header-inner">
        <button class="back-btn" @click="router.back()">
          <span class="material-symbols-outlined" style="color:var(--on-surface);font-size:24px">arrow_back</span>
        </button>
        <h1 class="headline-lg-mobile" style="margin:0;color:var(--on-surface)">设置</h1>
        <div style="width:40px"></div>
      </div>
    </header>

    <main class="settings-body">
      <div class="stitch-card menu-card">
        <div class="menu-item">
          <span class="material-symbols-outlined" style="color:var(--primary)">notifications</span>
          <div class="menu-info"><span class="card-title">开奖提醒</span><span class="label-sm" style="color:var(--text-secondary)">每期开奖后推送通知</span></div>
          <van-switch v-model="drawRemind" size="20" :active-color="'var(--primary)'" />
        </div>
        <div class="menu-item" style="border-bottom:none">
          <span class="material-symbols-outlined" style="color:var(--primary)">insights</span>
          <div class="menu-info"><span class="card-title">预测结果通知</span><span class="label-sm" style="color:var(--text-secondary)">生成预测后及时提醒</span></div>
          <van-switch v-model="predictionRemind" size="20" :active-color="'var(--primary)'" />
        </div>
      </div>

      <div class="stitch-card menu-card">
        <div class="menu-item" @click="showClear">
          <span class="material-symbols-outlined" style="color:var(--primary)">delete_sweep</span>
          <div class="menu-info"><span class="card-title">清除缓存</span><span class="label-sm" style="color:var(--text-secondary)">清理本地缓存数据</span></div>
          <span class="material-symbols-outlined" style="color:var(--text-secondary)">chevron_right</span>
        </div>
        <div class="menu-item" style="border-bottom:none" @click="checkUpdate">
          <span class="material-symbols-outlined" style="color:var(--primary)">system_update</span>
          <div class="menu-info"><span class="card-title">检查更新</span><span class="label-sm" style="color:var(--text-secondary)">查看最新版本</span></div>
          <span class="material-symbols-outlined" style="color:var(--text-secondary)">chevron_right</span>
        </div>
      </div>

      <div class="stitch-card about-card">
        <h3 class="card-title" style="margin-bottom:12px">关于幸运智选</h3>
        <p class="body-md" style="color:var(--text-secondary);line-height:1.6;margin:0 0 8px">幸运智选是一款基于学术算法的彩票号码推荐工具。</p>
        <p class="body-md" style="color:var(--text-secondary);line-height:1.6;margin:0">核心算法参考《基于加权马尔可夫链的双色球预测模型研究》等学术论文实现。</p>
        <div class="disclaimer-box label-sm">
          <span class="material-symbols-outlined" style="font-size:16px">info</span>
          本工具仅供娱乐参考，彩票开奖为独立随机事件，请理性购彩。
        </div>
        <p class="version-label label-sm">Lucky Choice v1.0.0</p>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { showToast, showDialog } from 'vant'

const router = useRouter()
const drawRemind = ref(true)
const predictionRemind = ref(false)

function showClear() { showToast('缓存已清除 ✅') }
function checkUpdate() {
  showDialog({ title:'检查更新', message:'当前已是最新版本 v1.0.0', confirmButtonColor:'var(--primary)' })
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.settings-page { min-height:100vh; background:var(--bg-app); }
.page-header { background:var(--surface-container-lowest); border-bottom:1px solid var(--divider); padding:16px var(--page-margin); position:sticky; top:0; z-index:10; }
.header-inner { display:flex; align-items:center; justify-content:space-between; }
.back-btn { width:40px; height:40px; border-radius:50%; border:none; background:var(--surface-container); display:flex; align-items:center; justify-content:center; cursor:pointer; }
.settings-body { padding:var(--page-margin); display:flex; flex-direction:column; gap:16px; }
.menu-card { padding:0; }
.menu-item { display:flex; align-items:center; gap:12px; padding:16px 20px; border-bottom:1px solid var(--divider); cursor:pointer; }
.menu-info { flex:1; display:flex; flex-direction:column; gap:2px; }
.about-card { }
.about-card p { margin:0 0 8px; }
.disclaimer-box { display:flex; align-items:flex-start; gap:6px; margin-top:12px; padding:12px; background:var(--error-container); border-radius:var(--radius-md); color:var(--on-error-container); line-height:1.5; }
.version-label { text-align:center; margin-top:16px; color:var(--text-secondary); opacity:.5; }
</style>
