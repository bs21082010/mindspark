<template>
  <div class="fade-in">
    <div class="page-header">
      <h2>Schedule</h2>
      <p>Edit dates, times, and details for all assemblies in one place</p>
    </div>

    <div v-if="!editingId" style="margin-bottom: 1.5rem;">
      <button class="btn btn-primary" @click="showCreate = true">+ New Assembly</button>
    </div>

    <div class="table-container">
      <table>
        <thead>
          <tr>
            <th>Title</th>
            <th>Date</th>
            <th>Start</th>
            <th>End</th>
            <th>Description</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="a in assemblyStore.assemblies" :key="a.id">
            <template v-if="editingId === a.id">
              <td><input v-model="editForm.title" required /></td>
              <td><input v-model="editForm.assembly_date" type="date" required /></td>
              <td><input v-model="editForm.start_time" type="time" required /></td>
              <td><input v-model="editForm.end_time" type="time" /></td>
              <td><input v-model="editForm.description" placeholder="Optional" /></td>
              <td>
                <label style="display: flex; align-items: center; gap: 0.4rem; cursor: pointer; font-size: 0.85rem;">
                  <input type="checkbox" v-model="editForm.is_active" /> Active
                </label>
              </td>
              <td>
                <div style="display: flex; gap: 0.4rem;">
                  <button class="btn btn-sm btn-success" @click="saveEdit(a.id)" :disabled="saving">
                    {{ saving ? '...' : 'Save' }}
                  </button>
                  <button class="btn btn-sm btn-outline" @click="cancelEdit">Cancel</button>
                </div>
              </td>
            </template>
            <template v-else>
              <td style="font-weight: 600;">{{ a.title }}</td>
              <td>{{ a.assembly_date }}</td>
              <td>{{ a.start_time }}</td>
              <td>{{ a.end_time || '—' }}</td>
              <td style="color: var(--text-muted); max-width: 250px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">
                {{ a.description || '—' }}
              </td>
              <td>
                <span :class="['status', a.is_active ? 'status-approved' : 'status-open']">
                  {{ a.is_active ? 'Active' : 'Past' }}
                </span>
              </td>
              <td>
                <div style="display: flex; gap: 0.4rem;">
                  <button class="btn btn-sm btn-outline" @click="startEdit(a)">Edit</button>
                  <router-link :to="`/timeline`" class="btn btn-sm btn-outline">Timeline</router-link>
                </div>
              </td>
            </template>
          </tr>
        </tbody>
      </table>
      <p v-if="!assemblyStore.assemblies.length" style="color: var(--text-muted); text-align: center; padding: 2rem;">
        No assemblies yet. Create one to get started.
      </p>
    </div>

    <!-- Quick Summary -->
    <div v-if="assemblyStore.assemblies.length" style="margin-top: 1.5rem; display: flex; gap: 1rem; flex-wrap: wrap;">
      <div class="card" style="flex: 1; min-width: 150px; text-align: center;">
        <p style="font-size: 1.5rem; font-weight: 700; color: var(--accent);">{{ assemblyStore.assemblies.length }}</p>
        <p style="font-size: 0.85rem; color: var(--text-muted);">Total Assemblies</p>
      </div>
      <div class="card" style="flex: 1; min-width: 150px; text-align: center;">
        <p style="font-size: 1.5rem; font-weight: 700; color: var(--success);">{{ activeCount }}</p>
        <p style="font-size: 0.85rem; color: var(--text-muted);">Active</p>
      </div>
      <div class="card" style="flex: 1; min-width: 150px; text-align: center;">
        <p style="font-size: 1.5rem; font-weight: 700; color: var(--text-muted);">{{ pastCount }}</p>
        <p style="font-size: 0.85rem; color: var(--text-muted);">Past</p>
      </div>
    </div>

    <!-- CREATE ASSEMBLY MODAL -->
    <div v-if="showCreate" class="modal-overlay" @click.self="showCreate = false">
      <div class="modal">
        <h3>New Assembly</h3>
        <form @submit.prevent="createAssembly">
          <div class="form-group">
            <label>Title</label>
            <input v-model="createForm.title" required placeholder="e.g., Monday Assembly" />
          </div>
          <div class="form-group">
            <label>Date</label>
            <input v-model="createForm.assembly_date" type="date" required />
          </div>
          <div style="display: flex; gap: 1rem;">
            <div class="form-group" style="flex: 1;">
              <label>Start Time</label>
              <input v-model="createForm.start_time" type="time" required />
            </div>
            <div class="form-group" style="flex: 1;">
              <label>End Time</label>
              <input v-model="createForm.end_time" type="time" />
            </div>
          </div>
          <div class="form-group">
            <label>Description</label>
            <textarea v-model="createForm.description" placeholder="Optional"></textarea>
          </div>
          <p v-if="formError" style="color: var(--danger); font-size: 0.85rem; margin-bottom: 1rem;">{{ formError }}</p>
          <div style="display: flex; gap: 0.75rem; justify-content: flex-end;">
            <button type="button" class="btn btn-outline" @click="showCreate = false">Cancel</button>
            <button type="submit" class="btn btn-primary" :disabled="saving">{{ saving ? 'Creating...' : 'Create' }}</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useAssemblyStore } from '../stores/assembly'

const assemblyStore = useAssemblyStore()

const editingId = ref(null)
const saving = ref(false)
const showCreate = ref(false)
const formError = ref('')

const editForm = reactive({ title: '', assembly_date: '', start_time: '', end_time: '', description: '', is_active: true })
const createForm = reactive({ title: '', assembly_date: '', start_time: '08:00', end_time: '', description: '' })

const activeCount = computed(() => assemblyStore.assemblies.filter(a => a.is_active).length)
const pastCount = computed(() => assemblyStore.assemblies.filter(a => !a.is_active).length)

function startEdit(a) {
  editingId.value = a.id
  editForm.title = a.title
  editForm.assembly_date = a.assembly_date
  editForm.start_time = a.start_time
  editForm.end_time = a.end_time || ''
  editForm.description = a.description || ''
  editForm.is_active = a.is_active
}

function cancelEdit() {
  editingId.value = null
}

async function saveEdit(id) {
  saving.value = true; formError.value = ''
  try {
    await assemblyStore.updateAssembly(id, { ...editForm })
    editingId.value = null
  } catch (e) { formError.value = e.response?.data?.detail || 'Failed to save' }
  saving.value = false
}

async function createAssembly() {
  saving.value = true; formError.value = ''
  try {
    const a = await assemblyStore.createAssembly(createForm)
    showCreate.value = false
    createForm.title = ''; createForm.assembly_date = ''; createForm.end_time = ''; createForm.description = ''
  } catch (e) { formError.value = e.response?.data?.detail || 'Failed to create' }
  saving.value = false
}

onMounted(() => { assemblyStore.fetchAssemblies() })
</script>
