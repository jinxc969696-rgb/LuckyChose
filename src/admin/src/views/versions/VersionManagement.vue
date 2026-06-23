<template>
  <div class="admin-page">
    <div class="page-header-admin">
      <h2>版本管理</h2>
      <button class="btn-admin-primary" @click="openCreate"><span class="material-symbols-outlined" style="font-size:18px">add</span> 新增版本</button>
    </div>
    <div class="admin-card" style="padding:0;overflow:auto">
      <table class="admin-table">
        <thead><tr><th>版本名</th><th>版本号</th><th>平台</th><th>强制更新</th><th>更新日志</th><th>操作</th></tr></thead>
        <tbody>
          <tr v-for="v in versions" :key="v.id">
            <td class="body-sm" style="font-weight:600">{{ v.versionName }}</td>
            <td class="data-mono">{{ v.versionCode }}</td>
            <td><span :class="['admin-tag', v.platform===2?'admin-tag--success':'admin-tag--info']">{{ v.platform===2?'Android':'iOS' }}</span></td>
            <td><span :class="['admin-tag', v.forceUpdate?'admin-tag--warning':'admin-tag--neutral']">{{ v.forceUpdate?'是':'否' }}</span></td>
            <td class="body-sm" style="max-width:200px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap">{{ v.updateLog || '-' }}</td>
            <td><button class="btn-admin-secondary" style="padding:4px 10px;font-size:12px" @click="handleEdit(v)">编辑</button></td>
          </tr>
        </tbody>
      </table>
    </div>
    <div class="admin-dialog-overlay" v-if="showDialog" @click.self="showDialog=false">
      <div class="admin-dialog">
        <div class="admin-dialog-header"><h3>{{ editingId ? '编辑版本' : '新增版本' }}</h3></div>
        <div class="admin-dialog-body">
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:16px">
            <div class="form-group"><label class="admin-label">平台</label><select v-model="form.platform" class="admin-input"><option :value="2">Android</option><option :value="1">iOS</option></select></div>
            <div class="form-group"><label class="admin-label">强制更新</label><label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input v-model="form.forceUpdate" type="checkbox" /> 是</label></div>
          </div>
          <div style="display:grid;grid-template-columns:1fr 1fr;gap:16px">
            <div class="form-group"><label class="admin-label">版本名</label><input v-model="form.versionName" class="admin-input" placeholder="如 1.0.0" /></div>
            <div class="form-group"><label class="admin-label">版本号</label><input v-model="form.versionCode" type="number" class="admin-input" /></div>
          </div>
          <div class="form-group"><label class="admin-label">下载地址</label><input v-model="form.downloadUrl" class="admin-input" /></div>
          <div class="form-group"><label class="admin-label">更新日志</label><textarea v-model="form.updateLog" class="admin-input" rows="3"></textarea></div>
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
import { ref, reactive, onMounted } from 'vue'
import { getVersions, createVersion, updateVersion } from '../../api/versions'
import { ElMessage } from 'element-plus'
const versions = ref<any[]>([]); const loading = ref(false); const saving = ref(false); const showDialog = ref(false); const editingId = ref<number|null>(null)
const form = reactive({ platform:2, versionName:'', versionCode:1, downloadUrl:'', fileSize:0, md5:'', forceUpdate:false, updateLog:'' })
onMounted(async () => { loading.value = true; try { const res:any = await getVersions(); versions.value = res.data } catch(_) {}; loading.value = false })
function openCreate() { editingId.value = null; Object.assign(form, { platform:2, versionName:'', versionCode:1, downloadUrl:'', fileSize:0, md5:'', forceUpdate:false, updateLog:'' }); showDialog.value = true }
function handleEdit(row: any) { editingId.value = row.id; Object.assign(form, row); showDialog.value = true }
async function handleSave() {
  saving.value = true
  try { if (editingId.value) await updateVersion(editingId.value, form); else await createVersion(form); ElMessage.success('保存成功'); showDialog.value = false; const res:any = await getVersions(); versions.value = res.data } catch(err:any) { ElMessage.error(err.message) }
  saving.value = false
}
</script>
