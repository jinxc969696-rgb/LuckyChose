<template>
  <div class="result-page">
    <div class="ambient-glow"></div>

    <header class="result-header">
      <button class="back-btn" @click="router.back()">
        <span class="material-symbols-outlined" style="color:#fff;font-size:24px">arrow_back</span>
      </button>
      <div class="result-hero">
        <span class="hero-icon">🎯</span>
        <h1 class="hero-title">{{ store.lotteryType === 1 ? '双色球' : '大乐透' }} · 推荐号码</h1>
        <p class="hero-algo body-md">{{ result?.algorithmInfo?.name }}</p>
      </div>
    </header>

    <!-- 保存状态提示 -->
    <div v-if="saved" class="saved-banner fade-up">
      <span class="material-symbols-outlined" style="font-size:18px">check_circle</span>
      已保存到记录中
    </div>

    <!-- Number Cards -->
    <div class="numbers-wrap">
      <div v-for="(group, idx) in result?.numbers || []" :key="idx" class="stitch-card num-card fade-up" :style="{animationDelay:`${idx*0.1}s`}">
        <div class="num-card-top">
          <span class="num-badge">第 {{ idx + 1 }} 组</span>
          <span v-if="group.metadata" class="num-prob label-sm">蓝球概率 {{ (group.metadata.blueProbability * 100).toFixed(1) }}%</span>
        </div>
        <div class="num-balls-row">
          <span v-for="r in group.reds" :key="r" class="stitch-ball stitch-ball--red">{{ String(r).padStart(2,'0') }}</span>
          <span class="num-plus">+</span>
          <span v-if="group.blues && group.blues.length > 0" v-for="b in group.blues" :key="b" class="stitch-ball stitch-ball--blue">{{ String(b).padStart(2,'0') }}</span>
          <span v-else class="stitch-ball stitch-ball--blue">{{ String(group.blue).padStart(2,'0') }}</span>
        </div>
        <div class="num-tags" v-if="group.metadata">
          <span class="tag tag-sum">和 {{ group.metadata.sum }}</span>
          <span class="tag tag-oe">奇偶 {{ group.metadata.oddEven }}</span>
          <span class="tag tag-zone">三区 {{ group.metadata.zoneDistribution }}</span>
        </div>
      </div>
    </div>

    <div class="stitch-card algo-detail-card fade-up" style="animation-delay:0.3s">
      <h3 class="card-title" style="margin-bottom:12px">📐 算法依据</h3>
      <div class="algo-row"><span class="algo-label label-sm">蓝球预测</span><span class="body-md">{{ result?.algorithmInfo?.blueMethod }}</span></div>
      <div class="algo-row"><span class="algo-label label-sm">红球组合</span><span class="body-md">{{ result?.algorithmInfo?.redMethod }}</span></div>
      <div class="algo-row" v-if="result?.dataRange">
        <span class="algo-label label-sm">数据范围</span>
        <span class="body-md">{{ result.dataRange.totalCount }}期 · {{ result.dataRange.startDate }}~{{ result.dataRange.endDate }}</span>
      </div>
    </div>

    <div class="stitch-card zone-card fade-up" style="animation-delay:0.4s" v-if="result?.algorithmInfo?.hotNumbers">
      <h3 class="card-title" style="margin-bottom:12px">🌡️ 热温冷号分布</h3>
      <div class="zone-row"><span class="zone-lbl label-sm" style="color:var(--double-ball-red)">🔥 热号</span>
        <span v-for="n in result.algorithmInfo.hotNumbers.slice(0,8)" :key="n" class="stitch-ball stitch-ball--red stitch-ball--sm">{{ String(n).padStart(2,'0') }}</span>
      </div>
      <div class="zone-row"><span class="zone-lbl label-sm" style="color:#d97706">🌤 温号</span>
        <span v-for="n in result.algorithmInfo.warmNumbers.slice(0,8)" :key="n" class="stitch-ball stitch-ball--sm" style="background:linear-gradient(145deg,#f59e0b,#d97706);box-shadow:0 2px 6px rgba(217,119,6,.25)">{{ String(n).padStart(2,'0') }}</span>
      </div>
      <div class="zone-row"><span class="zone-lbl label-sm" style="color:var(--text-secondary)">❄️ 冷号</span>
        <span v-for="n in result.algorithmInfo.coldNumbers.slice(0,8)" :key="n" class="stitch-ball stitch-ball--sm" style="background:linear-gradient(145deg,#9ca3af,#6b7280);box-shadow:0 2px 6px rgba(107,114,128,.25)">{{ String(n).padStart(2,'0') }}</span>
      </div>
    </div>

    <div class="result-actions">
      <!-- 保存号码按钮（调用API保存到数据库） -->
      <button class="btn-primary save-btn" @click="handleSave" :disabled="saving || saved">
        <span class="material-symbols-outlined">{{ saved ? 'check_circle' : 'save' }}</span>
        {{ saved ? '已保存' : (saving ? '保存中...' : '保存号码') }}
      </button>

      <button class="btn-secondary" @click="router.push('/home')">
        <span class="material-symbols-outlined">replay</span> 重新选号
      </button>
    </div>

    <div class="disclaimer-box label-sm">
      <span class="material-symbols-outlined" style="font-size:16px">info</span>
      {{ result?.algorithmInfo?.disclaimer || '仅供娱乐参考' }}
    </div>

    <!-- 底部导航：智选保持激活，不再跳到"我的" -->
    <nav class="bottom-nav-stitch">
      <div class="nav-item-stitch nav-item-stitch--active" @click="router.push('/home')">
        <span class="material-symbols-outlined" style="font-variation-settings:'FILL' 1">auto_awesome</span>
        <span class="label-sm">智选</span>
      </div>
      <div class="nav-item-stitch" @click="router.push('/history')">
        <span class="material-symbols-outlined">history</span>
        <span class="label-sm">记录</span>
      </div>
      <div class="nav-item-stitch" @click="router.push('/profile')">
        <span class="material-symbols-outlined">person</span>
        <span class="label-sm">我的</span>
      </div>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'
import { usePredictionStore } from '../stores/prediction'
import { generatePrediction } from '../api/prediction'
import { showToast } from 'vant'

const router = useRouter()
const store = usePredictionStore()
const result = computed(() => store.currentResult)

const saved = ref(false)
const saving = ref(false)

async function handleSave() {
  if (saved.value) return
  saving.value = true
  try {
    // 调用API重新保存到数据库
    await generatePrediction(store.lotteryType, result.value?.numbers?.length || 5)
    saved.value = true
    showToast({ message: '已保存到记录 ✅', icon: 'passed' })
  } catch (err: any) {
    showToast(err.message || '保存失败')
  }
  saving.value = false
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.result-page { min-height:100vh; background:var(--bg-app); padding-bottom:80px; }

.result-header {
  background: linear-gradient(135deg, var(--primary) 0%, var(--primary-container) 100%);
  padding: 20px var(--page-margin) 32px;
  border-radius: 0 0 28px 28px;
}
.back-btn { width:40px; height:40px; border-radius:50%; background:rgba(255,255,255,.12); border:none; display:flex; align-items:center; justify-content:center; cursor:pointer; margin-bottom:12px; }
.result-hero { text-align:center; }
.hero-icon { font-size:40px; display:block; margin-bottom:8px; }
.hero-title { font-size:22px; font-weight:700; color:#fff; margin:0 0 4px; }
.hero-algo { color:rgba(255,255,255,.7); margin:0; }

.saved-banner {
  display:flex; align-items:center; justify-content:center; gap:6px;
  margin:12px var(--page-margin) 0; padding:10px; border-radius:var(--radius-md);
  background:#e8f5e9; color:#2e7d32; font-size:13px; font-weight:600;
}

.numbers-wrap { padding: var(--page-margin); display:flex; flex-direction:column; gap:14px; margin-top:-16px; }
.num-card-top { display:flex; justify-content:space-between; align-items:center; margin-bottom:12px; }
.num-badge { font-size:13px; font-weight:700; color:var(--primary); }
.num-prob { color:var(--text-secondary); }
.num-balls-row { display:flex; align-items:center; justify-content:center; gap:6px; margin-bottom:12px; }
.num-plus { color:#ccc; font-size:18px; margin:0 8px; }
.num-tags { display:flex; justify-content:center; gap:8px; flex-wrap:wrap; }
.tag { padding:4px 12px; border-radius:20px; font-size:12px; font-weight:500; }
.tag-sum { background:var(--primary-fixed); color:var(--on-primary-container); }
.tag-oe { background:#e8f5e9; color:#2e7d32; }
.tag-zone { background:#e3f2fd; color:#1565c0; }

.algo-detail-card { margin:0 var(--page-margin) 16px; }
.algo-row { padding:10px 0; }
.algo-row + .algo-row { border-top:1px solid var(--divider); }
.algo-label { display:block; color:var(--text-secondary); margin-bottom:2px; }

.zone-card { margin:0 var(--page-margin) 16px; }
.zone-row { display:flex; align-items:center; gap:4px; flex-wrap:wrap; margin-bottom:8px; }
.zone-lbl { min-width:44px; font-weight:600; }

.result-actions { padding:0 var(--page-margin); display:flex; flex-direction:column; gap:10px; margin-bottom:16px; }
.save-btn { width:100%; }
.btn-secondary {
  display:flex; align-items:center; justify-content:center; gap:6px;
  width:100%; padding:14px; border:1px solid var(--divider); border-radius:var(--radius-full);
  background:var(--bg-card); color:var(--text-secondary); font-size:15px; font-weight:600;
  cursor:pointer; transition:all .2s;
}
.btn-secondary:active { background:var(--surface-container-low); }

.disclaimer-box { display:flex; align-items:flex-start; gap:6px; margin:0 20px 24px; padding:12px; background:var(--error-container); border-radius:var(--radius-md); color:var(--on-error-container); line-height:1.5; }
</style>
