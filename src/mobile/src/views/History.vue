<template>
  <div class="history-page">
    <header class="page-header">
      <div class="header-top">
        <button class="back-btn" @click="router.back()">
          <span class="material-symbols-outlined" style="color:var(--primary);font-size:24px">arrow_back</span>
        </button>
        <h1 class="headline-lg-mobile" style="color:var(--on-surface);margin:0">记录</h1>
        <div style="width:40px"></div>
      </div>
      <div class="history-tabs">
        <div :class="['htab', { 'htab--active': filterType === 0 }]" @click="filterType = 0; reload()">全部</div>
        <div :class="['htab', { 'htab--active': filterType === 1 }]" @click="filterType = 1; reload()">双色球</div>
        <div :class="['htab', { 'htab--active': filterType === 2 }]" @click="filterType = 2; reload()">大乐透</div>
      </div>
    </header>

    <div class="stats-row">
      <div class="stat-box"><span class="stat-num">{{ totalCount }}</span><span class="stat-lbl label-sm">总记录</span></div>
      <div class="stat-box"><span class="stat-num">{{ ssqCount }}</span><span class="stat-lbl label-sm">双色球</span></div>
      <div class="stat-box"><span class="stat-num">{{ lottoCount }}</span><span class="stat-lbl label-sm">大乐透</span></div>
    </div>

    <div class="list-wrap">
      <van-list v-model:loading="loading" :finished="finished" finished-text="— 已显示全部记录 —" @load="onLoad">
        <div v-for="item in filteredList" :key="item.id" class="stitch-card record-card fade-up" @click="showDetail(item)">
          <div class="record-top">
            <div>
              <span class="card-title" style="font-size:14px;font-weight:600">
                <span :style="{color: item.lotteryType === 1 ? 'var(--double-ball-red)' : 'var(--super-lotto-front)'}">
                  {{ item.lotteryType === 1 ? '🔴 双色球' : '🟡 大乐透' }}
                </span>
              </span>
              <span class="label-sm" style="color:var(--text-secondary);display:block;margin-top:2px">{{ item.createdAt }}</span>
            </div>
            <div style="display:flex;align-items:center;gap:8px">
              <span class="record-badge label-sm">{{ item.numbers?.length || 0 }}组</span>
              <van-icon name="delete" class="record-del" @click.stop="handleDelete(item.id)" />
            </div>
          </div>
          <div class="record-balls" v-if="item.numbers?.[0]">
            <span v-for="r in item.numbers[0].reds" :key="r" class="stitch-ball stitch-ball--red stitch-ball--sm">{{ String(r).padStart(2,'0') }}</span>
            <span class="num-plus" style="font-size:14px;margin:0 4px">+</span>
            <span v-if="item.numbers[0].blues?.length" v-for="b in item.numbers[0].blues" :key="b" class="stitch-ball stitch-ball--blue stitch-ball--sm">{{ String(b).padStart(2,'0') }}</span>
            <span v-else class="stitch-ball stitch-ball--blue stitch-ball--sm">{{ String(item.numbers[0].blue).padStart(2,'0') }}</span>
            <span class="label-sm" style="color:var(--text-secondary);margin-left:8px">等{{ item.numbers?.length }}组</span>
          </div>
          <div class="record-footer">
            <span class="label-sm" style="color:var(--text-secondary)">{{ item.algorithmInfo?.name || '算法生成' }}</span>
            <span class="label-sm" style="color:var(--primary)">点击查看全部 →</span>
          </div>
        </div>
        <van-empty v-if="!loading && list.length === 0" description="暂无预测记录" />
      </van-list>
    </div>

    <!-- 详情弹窗 -->
    <van-dialog v-model:show="showDetailDialog" title="查看号码" class="detail-dialog"
      :show-confirm-button="true" confirm-button-text="关闭" confirm-button-color="var(--primary)">
      <div class="detail-content" v-if="detailItem">
        <div class="detail-header">
          <span class="card-title" :style="{color: detailItem.lotteryType === 1 ? 'var(--double-ball-red)' : 'var(--super-lotto-front)'}">
            {{ detailItem.lotteryType === 1 ? '🔴 双色球' : '🟡 大乐透' }}
          </span>
          <span class="label-sm" style="color:var(--text-secondary)">{{ detailItem.createdAt }}</span>
        </div>
        <div class="detail-list">
          <div v-for="(group, idx) in detailItem.numbers" :key="idx" class="detail-group">
            <div class="detail-group-label">第 {{ idx + 1 }} 组</div>
            <div class="detail-balls">
              <span v-for="r in group.reds" :key="r" class="stitch-ball stitch-ball--red stitch-ball--sm">{{ String(r).padStart(2,'0') }}</span>
              <span class="num-plus" style="font-size:14px;margin:0 4px">+</span>
              <span v-if="group.blues?.length" v-for="b in group.blues" :key="b" class="stitch-ball stitch-ball--blue stitch-ball--sm">{{ String(b).padStart(2,'0') }}</span>
              <span v-else class="stitch-ball stitch-ball--blue stitch-ball--sm">{{ String(group.blue).padStart(2,'0') }}</span>
            </div>
            <div class="detail-tags" v-if="group.metadata">
              <span class="tag tag-sum">和 {{ group.metadata.sum }}</span>
              <span class="tag tag-oe">奇偶 {{ group.metadata.oddEven }}</span>
              <span class="tag tag-zone">三区 {{ group.metadata.zoneDistribution }}</span>
            </div>
          </div>
        </div>
      </div>
    </van-dialog>

    <nav class="bottom-nav-stitch">
      <div class="nav-item-stitch" @click="router.push('/home')">
        <span class="material-symbols-outlined">auto_awesome</span><span class="label-sm">智选</span>
      </div>
      <div class="nav-item-stitch nav-item-stitch--active">
        <span class="material-symbols-outlined" style="font-variation-settings:'FILL' 1">history</span><span class="label-sm">记录</span>
      </div>
      <div class="nav-item-stitch" @click="router.push('/profile')">
        <span class="material-symbols-outlined">person</span><span class="label-sm">我的</span>
      </div>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getPredictionHistory, deletePrediction } from '../api/prediction'
import { showConfirmDialog, showToast } from 'vant'

const router = useRouter()
const list = ref<any[]>([])
const loading = ref(false)
const finished = ref(false)
const page = ref(1)
const totalCount = ref(0)
const filterType = ref(0)

const detailItem = ref<any>(null)
const showDetailDialog = ref(false)

const ssqCount = computed(() => list.value.filter(i => i.lotteryType === 1).length)
const lottoCount = computed(() => list.value.filter(i => i.lotteryType === 2).length)

const filteredList = computed(() =>
  filterType.value === 0 ? list.value : list.value.filter(i => i.lotteryType === filterType.value)
)

onMounted(async () => {
  try { const res:any = await getPredictionHistory(1,1); totalCount.value = res.data?.total || 0 } catch(_) {}
})

function reload() {
  list.value = []
  page.value = 1
  finished.value = false
  loading.value = false
  onLoad()
}

async function onLoad() {
  loading.value = true
  try {
    const res:any = await getPredictionHistory(page.value, 20)
    const data = res.data
    totalCount.value = data.total || 0
    list.value.push(...(data.items || []).map((i:any) => ({
      ...i,
      numbers: typeof i.numbers === 'string' ? JSON.parse(i.numbers) : i.numbers,
      algorithmInfo: typeof i.algorithmInfo === 'string' ? JSON.parse(i.algorithmInfo) : i.algorithmInfo,
    })))
    page.value++
    if (list.value.length >= totalCount.value) finished.value = true
  } catch(_) { finished.value = true }
  loading.value = false
}

function showDetail(item: any) {
  detailItem.value = item
  showDetailDialog.value = true
}

async function handleDelete(id: number) {
  try {
    await showConfirmDialog({ message:'确定删除？', confirmButtonColor:'var(--primary)' })
    await deletePrediction(id)
    showToast('已删除')
    list.value = list.value.filter(i => i.id !== id)
    totalCount.value--
  } catch(_) {}
}
</script>

<style scoped>
@import url('https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:opsz,wght,FILL,GRAD@20..48,100..700,0..1,0..1');
.history-page { min-height:100vh; background:var(--bg-app); padding-bottom:80px; }

.page-header {
  background:var(--surface-container-lowest);
  border-bottom:1px solid var(--divider);
  padding:16px var(--page-margin) 0;
  position:sticky; top:0; z-index:10;
}
.header-top { display:flex; align-items:center; justify-content:space-between; margin-bottom:12px; }
.back-btn { width:40px; height:40px; border-radius:50%; border:none; background:var(--surface-container); display:flex; align-items:center; justify-content:center; cursor:pointer; }
.back-btn .material-symbols-outlined { color:var(--on-surface); font-size:22px; }

.history-tabs { display:flex; gap:24px; }
.htab {
  padding-bottom:12px; border-bottom:3px solid transparent;
  font-size:14px; font-weight:600; color:var(--text-secondary); cursor:pointer;
  transition:all .2s;
}
.htab--active { border-color:var(--primary); color:var(--on-surface); }

.stats-row { display:flex; gap:var(--element-gap); padding:var(--page-margin); }
.stat-box { flex:1; background:var(--surface-container-lowest); border:1px solid var(--outline-variant); border-radius:var(--radius-md); padding:16px; display:flex; flex-direction:column; gap:4px; }
.stat-num { font-size:24px; font-weight:700; color:var(--on-surface); }
.stat-lbl { color:var(--text-secondary); }

.list-wrap { padding:0 var(--page-margin); }
.record-card { margin-bottom:12px; cursor:pointer; transition:transform .15s; }
.record-card:active { transform:scale(0.98); }
.record-top { display:flex; align-items:flex-start; justify-content:space-between; margin-bottom:10px; }
.record-badge { padding:2px 10px; border-radius:20px; background:var(--surface-container-low); color:var(--text-secondary); }
.record-del { font-size:20px; color:#ddd; cursor:pointer; padding:4px; }
.record-del:active { color:var(--error); }
.record-balls { display:flex; align-items:center; justify-content:center; gap:4px; margin-bottom:10px; }
.record-footer { display:flex; justify-content:space-between; border-top:1px solid var(--divider); padding-top:10px; }

/* 弹窗样式 */
.detail-dialog :deep(.van-dialog__header) { font-weight:700; font-size:17px; padding-top:20px; }
.detail-content { padding:0 20px 10px; max-height:70vh; overflow-y:auto; }
.detail-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:16px; }
.detail-list { display:flex; flex-direction:column; gap:16px; }
.detail-group { background:var(--surface-container-low); border-radius:var(--radius-md); padding:14px; }
.detail-group-label { font-size:13px; font-weight:600; color:var(--text-secondary); margin-bottom:8px; }
.detail-balls { display:flex; align-items:center; justify-content:center; gap:4px; margin-bottom:8px; }
.detail-tags { display:flex; gap:6px; justify-content:center; }
.tag { padding:3px 10px; border-radius:20px; font-size:11px; font-weight:500; }
.tag-sum { background:var(--primary-fixed); color:var(--on-primary-container); }
.tag-oe { background:#e8f5e9; color:#2e7d32; }
.tag-zone { background:#e3f2fd; color:#1565c0; }
</style>
