<template>
  <div class="admin-page">
    <div class="page-header-admin">
      <h2>系统设置</h2>
    </div>
    <div class="admin-card" style="padding:0;overflow:auto">
      <table class="admin-table">
        <thead><tr><th>配置键</th><th>配置值</th><th>说明</th><th>操作</th></tr></thead>
        <tbody>
          <tr v-for="c in configs" :key="c.id">
            <td class="data-mono" style="font-weight:600">{{ c.configKey }}</td>
            <td class="body-sm">
              <input v-if="editingKey === c.configKey" v-model="editValue" class="admin-input" style="width:250px" />
              <span v-else style="font-family:var(--font-mono);font-size:13px">{{ c.configValue }}</span>
            </td>
            <td class="body-sm" style="color:var(--secondary)">{{ c.description }}</td>
            <td>
              <template v-if="editingKey === c.configKey">
                <button class="btn-admin-primary" style="padding:4px 10px;font-size:12px" @click="handleSave(c.configKey)">保存</button>
                <button class="btn-admin-secondary" style="padding:4px 10px;font-size:12px;margin-left:4px" @click="editingKey=''">取消</button>
              </template>
              <button v-else class="btn-admin-secondary" style="padding:4px 10px;font-size:12px" @click="startEdit(c)">编辑</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getConfigs, updateConfig } from '../../api/configs'
import { ElMessage } from 'element-plus'
const configs = ref<any[]>([]); const editingKey = ref(''); const editValue = ref('')
onMounted(async () => { try { const res:any = await getConfigs(); configs.value = res.data } catch(_) {} })
function startEdit(row: any) { editingKey.value = row.configKey; editValue.value = row.configValue }
async function handleSave(key: string) { try { await updateConfig(key, editValue.value); ElMessage.success('已更新'); editingKey.value = ''; const res:any = await getConfigs(); configs.value = res.data } catch(err:any) { ElMessage.error(err.message) } }
</script>
