<template>
  <div class="admin-page">
    <div class="page-header-admin">
      <h2>预测管理</h2>
    </div>
    <div class="admin-card" style="padding:0;overflow:auto">
      <table class="admin-table">
        <thead><tr><th>ID</th><th>用户ID</th><th>彩种</th><th>号码组数</th><th>时间</th><th>操作</th></tr></thead>
        <tbody>
          <tr v-for="p in predictions" :key="p.id">
            <td class="data-mono">{{ p.id }}</td>
            <td class="body-sm">{{ p.userId }}</td>
            <td><span :class="['admin-tag', p.lotteryType===1?'admin-tag--danger':'admin-tag--warning']">{{ p.lotteryType===1?'双色球':'大乐透' }}</span></td>
            <td class="body-sm">{{ p.numbers ? (typeof p.numbers === 'string' ? JSON.parse(p.numbers).length : p.numbers.length) : 0 }}组</td>
            <td class="body-sm">{{ p.createdAt?.split('T').join(' ')?.slice(0,16) }}</td>
            <td><button class="btn-admin-primary" style="padding:4px 12px;font-size:12px;background:var(--error)" @click="handleDelete(p.id)">删除</button></td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
const { default: request } = await import('../../api/request')
async function getList(p: number, s: number) { return request.get('/admin/predictions', { params: { page:p, size:s } }) }
async function delItem(id: number) { return request.delete(`/admin/predictions/${id}`) }
const predictions = ref<any[]>([]); const loading = ref(false)
onMounted(async () => { loading.value = true; try { const res:any = await getList(1,50); predictions.value = res.data.items } catch(_) {}; loading.value = false })
async function handleDelete(id: number) { if (!confirm('确定删除？')) return; try { await delItem(id); ElMessage.success('已删除'); predictions.value = predictions.value.filter(i => i.id !== id) } catch(_) {} }
</script>
