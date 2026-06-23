<template>
  <div class="home-page">
    <div class="ambient-glow"></div>

    <header class="home-header">
      <div class="header-top">
        <div class="header-brand">
          <span class="brand-badge">🎯 幸运智选</span>
        </div>
        <button class="header-notif" @click="router.push('/profile')">
          <span class="material-symbols-outlined">notifications</span>
        </button>
      </div>

      <div class="lottery-tabs">
        <div :class="['ltab', { active: lotteryType === 1 }]" @click="switchType(1)">
          <span class="ltab-dot" style="background:var(--double-ball-red)"></span>
          <span>双色球</span>
        </div>
        <div :class="['ltab', { active: lotteryType === 2 }]" @click="switchType(2)">
          <span class="ltab-dot" style="background:var(--super-lotto-front)"></span>
          <span>大乐透</span>
        </div>
      </div>

      <div class="latest-row" v-if="latestData">
        <div class="latest-label label-sm">最新开奖 · <strong>{{ latestData.period }}期</strong></div>
        <div class="latest-balls">
          <span v-for="n in redBalls" :key="'r'+n" class="stitch-ball stitch-ball--red stitch-ball--sm">{{ String(n).padStart(2,'0') }}</span>
          <span class="latest-plus">+</span>
          <span v-for="n in blueBalls" :key="'b'+n" class="stitch-ball stitch-ball--blue stitch-ball--sm">{{ String(n).padStart(2,'0') }}</span>
        </div>
      </div>
    </header>

    <div class="home-body">
      <!-- 生成组数选择器 -->
      <div class="stitch-card gen-card fade-up">
        <div class="gen-emoji">✨</div>
        <h2 class="gen-title headline-lg-mobile">智能选号</h2>
        <p class="gen-desc body-md">基于加权马尔可夫链 · 频率组合算法</p>

        <!-- 今日剩余选号次数 -->
        <div class="remaining-row" v-if="remainingCount > 0">
          <span class="label-sm">今日还可选号 <strong style="color:var(--primary)">{{ remainingCount }}</strong> 次</span>
        </div>
        <div class="remaining-row" v-else-if="remainingCount === 0">
          <span class="label-sm" style="color:var(--error)">今日选号次数已用尽</span>
        </div>

        <!-- 组数选择 -->
        <div class="count-selector">
          <span class="count-label label-sm">生成组数</span>
          <div class="count-options">
            <div :class="['count-opt', { active: genCount === 3 }]" @click="genCount = 3">3组</div>
            <div :class="['count-opt', { active: genCount === 5 }]" @click="genCount = 5">5组</div>
            <div :class="['count-opt', { active: genCount === 10 }]" @click="genCount = 10">10组</div>
          </div>
        </div>

        <button class="btn-primary gen-btn" @click="handleGenerate" :disabled="generating">
          <span class="material-symbols-outlined" v-if="!generating">auto_awesome</span>
          <van-loading color="#fff" size="18" v-if="generating" />
          {{ generating ? '生成中...' : '开始选号' }}
        </button>
      </div>

      <div class="stitch-card algo-card fade-up" style="animation-delay:0.1s">
        <h3 class="card-title" style="margin-bottom:16px">📊 算法原理</h3>
        <div v-for="(s, i) in steps" :key="i" class="algo-step">
          <div class="algo-num">{{ i + 1 }}</div>
          <div class="algo-info">
            <strong class="card-title" style="font-size:14px">{{ s.title }}</strong>
            <p class="body-md" style="color:var(--text-secondary);margin:2px 0 0">{{ s.desc }}</p>
          </div>
        </div>
        <p class="disclaimer label-sm">⚠️ 本工具仅供娱乐参考，请理性购彩</p>
      </div>
    </div>

    <nav class="bottom-nav-stitch">
      <div class="nav-item-stitch nav-item-stitch--active">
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
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { usePredictionStore } from '../stores/prediction'
import { generatePrediction, getRemainingCount } from '../api/prediction'
import { getLatest } from '../api/lottery'
import { showToast } from 'vant'

const router = useRouter()
const store = usePredictionStore()
const lotteryType = ref(1)
const genCount = ref(5)
const generating = ref(false)
const latestData = ref<any>(null)
const remainingCount = ref(0)

const redBalls = computed(() => {
  const d = latestData.value; if (!d) return []
  return [d.red1,d.red2,d.red3,d.red4,d.red5,d.red6].filter(Boolean)
})
const blueBalls = computed(() => {
  const d = latestData.value; if (!d) return []
  return d.blue2 ? [d.blue1, d.blue2] : [d.blue1]
})

const steps = [
  { title:'数据采集', desc:'读取近500期历史开奖数据' },
  { title:'蓝球预测', desc:'加权马尔可夫链分析，4期加权' },
  { title:'红球组合', desc:'频率统计 + 热温冷号 + 4项约束' },
  { title:'结果输出', desc:'自动校验推荐号码' },
]

onMounted(async () => { await loadLatest(); await loadRemaining() })

async function loadLatest() {
  try { const res:any = await getLatest(lotteryType.value); latestData.value = res.data } catch (_) {}
}
async function loadRemaining() {
  try { const res:any = await getRemainingCount(); remainingCount.value = res.data } catch (_) {}
}

function switchType(type:number) {
  lotteryType.value = type; store.setLotteryType(type); loadLatest()
}

async function handleGenerate() {
  generating.value = true
  try {
    const res:any = await generatePrediction(lotteryType.value, genCount.value)
    store.setResult(res.data)
    store.setLotteryType(lotteryType.value)
    await loadRemaining()
    router.push('/prediction-result')
  } catch (err:any) { showToast(err.message || '生成失败') }
  generating.value = false
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.home-page { min-height:100vh; background:var(--bg-app); padding-bottom:80px; }

.home-header {
  background: linear-gradient(135deg, var(--primary) 0%, var(--primary-container) 100%);
  padding: 20px var(--page-margin) 24px;
  border-radius: 0 0 28px 28px;
  position: relative;
  overflow: hidden;
}

.header-top { display:flex; justify-content:space-between; margin-bottom:20px; }
.brand-badge { font-size:18px; font-weight:700; color:#fff; }
.header-notif { width:40px; height:40px; border-radius:50%; background:rgba(255,255,255,.12); border:none; display:flex; align-items:center; justify-content:center; cursor:pointer; }
.header-notif .material-symbols-outlined { color:#fff; font-size:22px; }

.lottery-tabs { display:flex; gap:12px; margin-bottom:20px; }
.ltab {
  flex:1; padding:10px; border-radius:10px; background:rgba(255,255,255,.1);
  display:flex; align-items:center; justify-content:center; gap:8px;
  color:rgba(255,255,255,.65); font-weight:600; font-size:15px; cursor:pointer;
  transition:all .2s; backdrop-filter:blur(10px);
}
.ltab.active { background:rgba(255,255,255,.22); color:#fff; }
.ltab-dot { width:10px; height:10px; border-radius:50%; display:inline-block; }

.latest-row { position:relative; z-index:1; }
.latest-label { color:rgba(255,255,255,.7); margin-bottom:8px; }
.latest-label strong { color:#fff; }
.latest-balls { display:flex; align-items:center; gap:4px; }
.latest-plus { color:rgba(255,255,255,.4); margin:0 6px; font-size:16px; }

.home-body { padding: var(--page-margin); display:flex; flex-direction:column; gap:16px; margin-top:-12px; }

.gen-card { text-align:center; padding:28px 20px; }
.gen-emoji { font-size:44px; margin-bottom:8px; }
.gen-title { margin:0 0 6px; color:var(--on-surface); }
.gen-desc { margin:0 0 20px; color:var(--text-secondary); }

.remaining-row { text-align:center; margin-bottom:12px; padding:6px 12px; background:var(--surface-container-low); border-radius:var(--radius-default); display:inline-block; width:100%; box-sizing:border-box; }

.count-selector { margin-bottom:20px; }
.count-label { display:block; margin-bottom:10px; color:var(--text-secondary); }
.count-options { display:flex; gap:10px; justify-content:center; }
.count-opt {
  flex:1; max-width:80px; padding:10px 0; border-radius:var(--radius-md);
  background:var(--surface-container-low); color:var(--text-secondary);
  font-size:14px; font-weight:600; cursor:pointer; text-align:center;
  transition:all .2s; border:1px solid transparent;
}
.count-opt.active {
  background:var(--primary-container); color:#fff;
  border-color:var(--primary); box-shadow:0 2px 8px rgba(255,107,53,.25);
}

.gen-btn { max-width:240px; margin:0 auto; }

.algo-card { padding:20px; }
.algo-step { display:flex; gap:12px; margin-bottom:14px; }
.algo-num { width:28px; height:28px; min-width:28px; border-radius:50%; background:var(--primary-container); color:#fff; display:flex; align-items:center; justify-content:center; font-size:13px; font-weight:700; }
.algo-info { flex:1; }
.disclaimer { margin-top:12px; padding:10px 12px; background:var(--error-container); border-radius:var(--radius-default); color:var(--on-error-container); }
</style>
