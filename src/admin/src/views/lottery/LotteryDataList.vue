<template>
  <div class="admin-page">
    <div class="page-header-admin">
      <h2>开奖管理</h2>
      <div style="display:flex;gap:8px">
        <button class="btn-admin-secondary" @click="handleFetch">
          <span class="material-symbols-outlined" style="font-size:18px">cloud_download</span> 外部抓取
        </button>
        <button class="btn-admin-primary" @click="openCreate">
          <span class="material-symbols-outlined" style="font-size:18px">add</span> 新增数据
        </button>
      </div>
    </div>

    <!-- Type Tabs -->
    <div style="display:flex;gap:0;margin-bottom:20px;border-bottom:1px solid var(--divider)">
      <div :class="['type-tab', { active: lotteryType === 1 }]" @click="lotteryType = 1; loadData()">🔴 双色球</div>
      <div :class="['type-tab', { active: lotteryType === 2 }]" @click="lotteryType = 2; loadData()">🟡 大乐透</div>
    </div>

    <!-- Data Table -->
    <div class="admin-card" style="padding:0;overflow:auto">
      <table class="admin-table">
        <thead>
          <tr>
            <th>期号</th>
            <th>日期</th>
            <th>开奖号码</th>
            <th style="width:120px">操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="row in tableData" :key="row.id">
            <td class="data-mono" style="font-weight:600">{{ row.period }}</td>
            <td class="body-sm">{{ formatDate(row.drawDate) }}</td>
            <td>
              <span v-for="n in redBalls(row)" :key="'r'+n" class="ball-sm ball-sm--red">{{ String(n).padStart(2,'0') }}</span>
              <span style="margin:0 4px;color:#ccc">+</span>
              <span class="ball-sm ball-sm--blue">{{ String(row.blue1).padStart(2,'0') }}</span>
              <span v-if="row.blue2" class="ball-sm ball-sm--blue">{{ String(row.blue2).padStart(2,'0') }}</span>
            </td>
            <td>
              <button class="btn-admin-secondary" style="padding:4px 12px;font-size:12px;margin-right:4px" @click="handleEdit(row)">编辑</button>
              <button class="btn-admin-primary" style="padding:4px 12px;font-size:12px;background:var(--error)" @click="handleDelete(row.id)">删除</button>
            </td>
          </tr>
          <tr v-if="!loading && tableData.length === 0">
            <td colspan="4" style="text-align:center;padding:40px;color:var(--outline-variant)">暂无数据</td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="admin-pagination" v-if="total > 20">
      <button :disabled="page <= 1" @click="page--; loadData()">‹</button>
      <button v-for="p in pageRange" :key="p" :class="{ active: p === page }" @click="page = p; loadData()">{{ p }}</button>
      <button :disabled="page * 20 >= total" @click="page++; loadData()">›</button>
    </div>

    <!-- Dialog -->
    <div class="admin-dialog-overlay" v-if="showDialog" @click.self="showDialog = false">
      <div class="admin-dialog">
        <div class="admin-dialog-header">
          <h3>{{ editingId ? '编辑开奖数据' : '新增开奖数据' }}</h3>
        </div>
        <div class="admin-dialog-body">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:16px">
            <div class="form-group"><label class="admin-label">期号</label><input v-model="form.period" class="admin-input" /></div>
            <div class="form-group"><label class="admin-label">开奖日期</label><input v-model="form.drawDate" type="date" class="admin-input" /></div>
          </div>
            <div class="form-group">
              <label class="admin-label">
                {{ lotteryType === 1 ? '🔴 红球 (6个，1-33)' : '🟡 前区 (5个，1-35)' }}
              </label>
              <div style="display:flex;gap:8px;flex-wrap:wrap">
                <div v-for="i in (lotteryType===2?5:6)" :key="'r'+i" style="text-align:center">
                  <div class="ball-sm" :class="lotteryType===1?'ball-sm--red':'ball-sm--gold'" style="margin-bottom:4px;cursor:default">{{ form[`red${i}`] || '--' }}</div>
                  <input v-model="form[`red${i}`]" type="number" :min="lotteryType===1?1:1" :max="lotteryType===1?33:35" class="admin-input" style="width:60px;text-align:center;padding:6px" />
                </div>
              </div>
            </div>
            <div class="form-group">
              <label class="admin-label">
                {{ lotteryType === 1 ? '🔵 蓝球 (1个，1-16)' : '🟢 后区 (2个，1-12)' }}
              </label>
              <div style="display:flex;gap:16px;align-items:center">
                <div style="text-align:center">
                  <div class="ball-sm ball-sm--blue" style="margin-bottom:4px;cursor:default">{{ form.blue1 || '--' }}</div>
                  <input v-model="form.blue1" type="number" :min="1" :max="lotteryType===2?12:16" class="admin-input" style="width:60px;text-align:center;padding:6px" />
                </div>
                <div v-if="lotteryType===2" style="text-align:center">
                  <div class="ball-sm ball-sm--green" style="margin-bottom:4px;cursor:default">{{ form.blue2 || '--' }}</div>
                  <input v-model="form.blue2" type="number" min="1" max="12" class="admin-input" style="width:60px;text-align:center;padding:6px" />
                </div>
              </div>
            </div>
        </div>
        <div class="admin-dialog-footer">
          <button class="btn-admin-secondary" @click="showDialog=false">取消</button>
          <button class="btn-admin-primary" :disabled="saving" @click="handleSave">{{ saving ? '保存中...' : '保存' }}</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { getLotteryData, createLotteryData, updateLotteryData, deleteLotteryData, fetchExternalData } from '../../api/lottery'
import { ElMessage } from 'element-plus'

const tableData = ref<any[]>([])
const loading = ref(false)
const saving = ref(false)
const lotteryType = ref(1)
const page = ref(1)
const total = ref(0)
const showDialog = ref(false)
const editingId = ref<number | null>(null)
const form = reactive({ period: '', drawDate: '', red1: 1, red2: 2, red3: 3, red4: 4, red5: 5, red6: 6, blue1: 1, blue2: null as any })

const pageRange = computed(() => {
  const totalPages = Math.ceil(total.value / 20)
  const start = Math.max(1, page.value - 2)
  const end = Math.min(totalPages, page.value + 2)
  return Array.from({ length: end - start + 1 }, (_, i) => start + i)
})

function redBalls(row: any) { return [row.red1,row.red2,row.red3,row.red4,row.red5,row.red6].filter(Boolean) }
function formatDate(d: string) { return d ? d.split('T')[0] : '' }

onMounted(() => loadData())
async function loadData() {
  loading.value = true
  try { const res: any = await getLotteryData(lotteryType.value, page.value, 20); tableData.value = res.data.items; total.value = res.data.total } catch(_) {}
  loading.value = false
}

function openCreate() { editingId.value = null; Object.assign(form, { period:'', drawDate:'', red1:1, red2:2, red3:3, red4:4, red5:5, red6:6, blue1:1, blue2:null }); showDialog.value = true }
function handleEdit(row: any) { editingId.value = row.id; Object.assign(form, { period:row.period,drawDate:row.drawDate?.split('T')[0],red1:row.red1,red2:row.red2,red3:row.red3,red4:row.red4,red5:row.red5,red6:row.red6,blue1:row.blue1,blue2:row.blue2 }); showDialog.value = true }

async function handleSave() {
  saving.value = true
  try {
    const data = { ...form, lotteryType: lotteryType.value }
    if (editingId.value) await updateLotteryData(editingId.value, data); else await createLotteryData(data)
    ElMessage.success('保存成功'); showDialog.value = false; loadData()
  } catch(err: any) { ElMessage.error(err.message) }
  saving.value = false
}

async function handleDelete(id: number) {
  if (!confirm('确定删除？')) return
  try { await deleteLotteryData(id); ElMessage.success('已删除'); loadData() } catch(_) {}
}

async function handleFetch() {
  try { const res: any = await fetchExternalData(lotteryType.value); ElMessage.success(`获取完成，新增${res.data||0}条`); loadData() } catch(err: any) { ElMessage.error(err.message) }
}
</script>

<style scoped>
.admin-page { max-width: var(--container-max); }
.type-tab { padding: 12px 24px; font-size: 14px; font-weight: 600; color: var(--secondary); cursor: pointer; border-bottom: 2px solid transparent; transition: all .15s; }
.type-tab.active { color: var(--primary-container); border-bottom-color: var(--primary-container); }
.ball-sm { display: inline-flex; align-items: center; justify-content: center; width: 28px; height: 28px; border-radius: 50%; font-size: 11px; font-weight: 700; color: #fff; margin: 0 1px; }
.ball-sm--red { background: #e53e3e; }
.ball-sm--blue { background: #3182ce; }
.ball-sm--gold { background: #d69e2e; }
.ball-sm--green { background: #38a169; }
.form-group { margin-bottom: 12px; }
</style>
