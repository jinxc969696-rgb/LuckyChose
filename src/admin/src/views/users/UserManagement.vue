<template>
  <div class="admin-page">
    <div class="page-header-admin">
      <h2>用户管理</h2>
    </div>
    <div class="admin-card" style="padding:0;overflow:auto">
      <table class="admin-table">
        <thead>
          <tr><th>ID</th><th>用户名</th><th>手机号</th><th>注册时间</th><th>等级</th><th>状态</th><th>操作</th></tr>
        </thead>
        <tbody>
          <tr v-for="u in users" :key="u.id">
            <td class="data-mono">{{ u.id }}</td>
            <td class="body-sm" style="font-weight:600">{{ u.username }}</td>
            <td class="body-sm">{{ u.phone || '-' }}</td>
            <td class="body-sm">{{ u.createdAt?.split('T')[0] }}</td>
            <td>
              <el-select :model-value="u.level ?? 0" size="small" style="width:155px" @change="(val:number) => handleLevelChange(u.id, val)">
                <el-option v-for="opt in levelOptions" :key="opt.value" :label="opt.label" :value="opt.value" />
              </el-select>
            </td>
            <td><span :class="['admin-tag', u.status === 1 ? 'admin-tag--success' : 'admin-tag--danger']">{{ u.status === 1 ? '正常' : '禁用' }}</span></td>
            <td><button class="btn-admin-primary" style="padding:4px 12px;font-size:12px;background:var(--secondary)" @click="toggleStatus(u.id, u.status === 1 ? 0 : 1)">{{ u.status === 1 ? '禁用' : '启用' }}</button>
              <button class="btn-admin-primary" style="padding:4px 12px;font-size:12px;background:var(--primary);margin-left:6px" @click="handleResetPassword(u.id, u.username)">重置密码</button></td>
          </tr>
        </tbody>
      </table>
    </div>
    <div class="admin-pagination" v-if="total > 20">
      <button @click="page--; loadUsers()">‹</button>
      <button v-for="p in pages" :key="p" :class="{ active: p === page }" @click="page = p; loadUsers()">{{ p }}</button>
      <button @click="page++; loadUsers()">›</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { getUsers, toggleUserStatus, resetUserPassword, setUserLevel } from '../../api/users'
import { ElMessage, ElMessageBox } from 'element-plus'

const users = ref<any[]>([]); const loading = ref(false); const page = ref(1); const total = ref(0)

const levelOptions = [
  { label: '普通用户（2次/天）', value: 0 },
  { label: '白金用户（5次/天）', value: 1 },
  { label: '至尊黄金用户（10次/天）', value: 2 },
]
const pages = computed(() => { const n = Math.ceil(total.value/20); return Array.from({length:n}, (_,i)=>i+1) })
onMounted(() => loadUsers())
async function loadUsers() {
  loading.value = true
  try { const res:any = await getUsers(page.value, 20); users.value = res.data.items; total.value = res.data.total } catch(_) {}
  loading.value = false
}
async function toggleStatus(id: number, status: number) {
  try { await toggleUserStatus(id, status); ElMessage.success('状态已更新'); loadUsers() } catch(err:any) { ElMessage.error(err.message) }
}
async function handleResetPassword(id: number, username: string) {
  try {
    await ElMessageBox.confirm(`确定将用户「${username}」的密码重置为 888888 吗？`, '确认重置', { confirmButtonText: '确定', cancelButtonText: '取消', type: 'warning' })
    await resetUserPassword(id)
    ElMessage.success(`用户「${username}」密码已重置为 888888`)
  } catch(_) { /* cancelled */ }
}
async function handleLevelChange(id: number, level: number) {
  try { await setUserLevel(id, level); ElMessage.success('等级已更新'); loadUsers() } catch(err:any) { ElMessage.error(err.message) }
}
</script>

<style scoped>
.admin-pagination { display:flex; gap:8px; justify-content:center; margin-top:20px; }
.admin-pagination button { padding:6px 14px; border:1px solid var(--outline-variant); background:var(--surface-container); border-radius:var(--radius-default); cursor:pointer; color:var(--text-primary); font-weight:500; }
.admin-pagination button.active { background:var(--primary-container); color:#fff; border-color:var(--primary-container); }
</style>
