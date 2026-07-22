<template>
  <div class="fade-in">
    <div class="page-header">
      <h2>Timeline</h2>
      <p>Plan and manage assembly slots visually</p>
    </div>

    <div v-if="selectedAssembly" style="margin-bottom: 1.5rem; display: flex; gap: 1rem; align-items: center; flex-wrap: wrap;">
      <h3>{{ selectedAssembly.title }} — {{ selectedAssembly.assembly_date }}</h3>
      <button class="btn btn-sm btn-outline" @click="backToList">Back to list</button>
      <router-link :to="`/display/${selectedAssembly.id}`" class="btn btn-sm btn-primary">Display Mode</router-link>
      <button v-if="userStore.isTeacher" class="btn btn-sm btn-outline" @click="openEditAssembly">Edit Assembly</button>
      <button v-if="userStore.isTeacher" class="btn btn-sm btn-danger" @click="deleteAssembly">Delete Assembly</button>
    </div>

    <!-- ASSEMBLY LIST -->
    <div v-if="!selectedAssembly">
      <div v-if="userStore.isTeacher" style="margin-bottom: 1.5rem;">
        <button class="btn btn-primary" @click="showCreateAssembly = true">+ New Assembly</button>
      </div>
      <div class="card-grid">
        <div v-for="a in assemblyStore.assemblies" :key="a.id" class="card" style="cursor: pointer;" @click="selectAssembly(a)">
          <div style="display: flex; justify-content: space-between; align-items: start;">
            <div>
              <h4>{{ a.title }}</h4>
              <p style="color: var(--text-muted); font-size: 0.85rem;">{{ a.assembly_date }} at {{ a.start_time }}<span v-if="a.end_time"> — {{ a.end_time }}</span></p>
            </div>
            <span :class="['status', a.is_active ? 'status-approved' : 'status-open']">{{ a.is_active ? 'Active' : 'Past' }}</span>
          </div>
        </div>
        <div v-if="!assemblyStore.assemblies.length" class="card" style="text-align: center; color: var(--text-muted);">
          No assemblies yet. Create one to get started.
        </div>
      </div>
    </div>

    <!-- TIMELINE VIEW -->
    <div v-if="selectedAssembly">
      <div v-if="userStore.isTeacher" style="margin-bottom: 1.5rem; display: flex; gap: 0.75rem; flex-wrap: wrap;">
        <button class="btn btn-success" @click="openAddSlot">+ Add Slot</button>
      </div>

      <div class="timeline">
        <div
          v-for="(slot, index) in assemblyStore.slots"
          :key="slot.id"
          :class="['timeline-slot', slot.status]"
          draggable="true"
          @dragstart="onDragStart($event, index)"
          @dragover.prevent="onDragOver($event, index)"
          @drop="onDrop($event, index)"
          @dragend="onDragEnd"
        >
          <div :class="['slot-card', { dragging: dragIndex === index }]">
            <div style="display: flex; justify-content: space-between; align-items: start; margin-bottom: 0.75rem;">
              <div>
                <span :class="['slot-type-badge', `badge-${slot.slot_type.replace('_', '-')}`]">
                  {{ formatType(slot.slot_type) }}
                </span>
                <h4 style="margin-top: 0.5rem;">{{ slot.title }}</h4>
                <p style="color: var(--text-muted); font-size: 0.75rem; margin-top: 0.25rem;">
                  Slot #{{ slot.order }}
                  <span v-if="slot.start_time && slot.end_time"> · {{ slot.start_time }} — {{ slot.end_time }}</span>
                  <span v-else> · {{ slot.duration_minutes }} min</span>
                </p>
              </div>
              <span :class="['status', `status-${slot.status}`]">{{ formatStatus(slot.status) }}</span>
            </div>
            <p v-if="slot.description" style="color: var(--text-muted); font-size: 0.85rem; margin-bottom: 0.75rem;">
              {{ slot.description }}
            </p>
            <p v-if="slot.auto_fill_content" style="color: var(--accent); font-size: 0.8rem; margin-bottom: 0.75rem; font-style: italic;">
              {{ slot.auto_fill_content }}
            </p>

            <div style="display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 0.5rem;">
              <div style="display: flex; gap: 0.5rem; flex-wrap: wrap;">
                <button v-if="slot.status === 'open'" class="btn btn-sm btn-primary" @click="claimSlot(slot)">Claim</button>
                <button v-if="slot.status === 'claimed' && slot.claimed_by === userStore.user?.id" class="btn btn-sm btn-warning" @click="unclaimSlot(slot)">Unclaim</button>
                <button v-if="slot.status === 'claimed' && slot.claimed_by === userStore.user?.id" class="btn btn-sm btn-success" @click="goSubmit(slot)">Submit Content</button>

                <button v-if="userStore.isTeacher && slot.status !== 'auto_filled'" class="btn btn-sm btn-outline" @click="autoFillSlot(slot)">Auto-Fill</button>
                <button v-if="userStore.isTeacher" class="btn btn-sm btn-outline" style="border-color: var(--accent); color: var(--accent);" @click="smartSuggest(slot)">
                  {{ slot._suggesting ? '...' : 'Smart Suggest' }}
                </button>
                <button v-if="userStore.isTeacher" class="btn btn-sm btn-outline" @click="openEditSlot(slot)">Edit</button>
                <button v-if="userStore.isTeacher" class="btn btn-sm btn-danger" @click="removeSlot(slot)">Delete</button>
              </div>
              <span v-if="slot.claimed_by" style="font-size: 0.7rem; color: var(--text-muted);">
                Claimed by user #{{ slot.claimed_by }}
              </span>
            </div>

            <div v-if="slot.content_id" style="margin-top: 0.75rem; padding: 0.75rem; background: var(--bg-elevated); border-radius: 8px;">
              <p style="font-size: 0.75rem; color: var(--text-muted); margin-bottom: 0.25rem;">Submitted content:</p>
              <p style="font-size: 0.85rem;">{{ getSubmissionTitle(slot.content_id) }}</p>
            </div>

            <div v-if="slot._suggestText" style="margin-top: 0.75rem; padding: 0.75rem; background: var(--bg-elevated); border-radius: 8px; border-left: 3px solid var(--accent);">
              <p style="font-size: 0.75rem; color: var(--accent); margin-bottom: 0.25rem;">Suggestion:</p>
              <p style="font-size: 0.85rem;">{{ slot._suggestText }}</p>
            </div>
          </div>
        </div>

        <div v-if="!assemblyStore.slots.length" style="padding: 2rem; text-align: center; color: var(--text-muted);">
          No slots yet. Add slots to build your assembly timeline.
        </div>
      </div>
    </div>

    <!-- CREATE ASSEMBLY MODAL -->
    <div v-if="showCreateAssembly" class="modal-overlay" @click.self="showCreateAssembly = false">
      <div class="modal">
        <h3>Create New Assembly</h3>
        <form @submit.prevent="createAssembly">
          <div class="form-group">
            <label>Title</label>
            <input v-model="newAssembly.title" required placeholder="Monday Assembly" />
          </div>
          <div class="form-group">
            <label>Date</label>
            <input v-model="newAssembly.assembly_date" type="date" required />
          </div>
          <div class="form-group">
            <label>Start Time</label>
            <input v-model="newAssembly.start_time" type="time" required />
          </div>
          <div class="form-group">
            <label>End Time</label>
            <input v-model="newAssembly.end_time" type="time" />
          </div>
          <div class="form-group">
            <label>Description</label>
            <textarea v-model="newAssembly.description" placeholder="Optional"></textarea>
          </div>
          <p v-if="formError" style="color: var(--danger); font-size: 0.85rem; margin-bottom: 1rem;">{{ formError }}</p>
          <div style="display: flex; gap: 0.75rem; justify-content: flex-end;">
            <button type="button" class="btn btn-outline" @click="showCreateAssembly = false">Cancel</button>
            <button type="submit" class="btn btn-primary" :disabled="submitting">{{ submitting ? 'Creating...' : 'Create' }}</button>
          </div>
        </form>
      </div>
    </div>

    <!-- EDIT ASSEMBLY MODAL -->
    <div v-if="showEditAssembly" class="modal-overlay" @click.self="showEditAssembly = false">
      <div class="modal">
        <h3>Edit Assembly</h3>
        <form @submit.prevent="saveAssembly">
          <div class="form-group">
            <label>Title</label>
            <input v-model="editAssemblyForm.title" required />
          </div>
          <div class="form-group">
            <label>Date</label>
            <input v-model="editAssemblyForm.assembly_date" type="date" required />
          </div>
          <div class="form-group">
            <label>Start Time</label>
            <input v-model="editAssemblyForm.start_time" type="time" required />
          </div>
          <div class="form-group">
            <label>End Time</label>
            <input v-model="editAssemblyForm.end_time" type="time" />
          </div>
          <div class="form-group">
            <label>Description</label>
            <textarea v-model="editAssemblyForm.description" placeholder="Optional"></textarea>
          </div>
          <div class="form-group">
            <label style="display: flex; align-items: center; gap: 0.5rem; cursor: pointer;">
              <input type="checkbox" v-model="editAssemblyForm.is_active" /> Active
            </label>
          </div>
          <p v-if="formError" style="color: var(--danger); font-size: 0.85rem; margin-bottom: 1rem;">{{ formError }}</p>
          <div style="display: flex; gap: 0.75rem; justify-content: flex-end;">
            <button type="button" class="btn btn-outline" @click="showEditAssembly = false">Cancel</button>
            <button type="submit" class="btn btn-primary" :disabled="submitting">{{ submitting ? 'Saving...' : 'Save Changes' }}</button>
          </div>
        </form>
      </div>
    </div>

    <!-- ADD/EDIT SLOT MODAL (unified) -->
    <div v-if="showSlotModal" class="modal-overlay" @click.self="showSlotModal = false">
      <div class="modal">
        <h3>{{ editingSlotId ? 'Edit Slot' : 'Add Slot' }}</h3>
        <form @submit.prevent="saveSlot">
          <div class="form-group">
            <label>Slot Type</label>
            <select v-model="slotForm.slot_type" @change="onSlotTypeChange">
              <option value="word_of_day">Word of the Day</option>
              <option value="idiom">Idiom</option>
              <option value="thought">Thought / Quote</option>
              <option value="announcement">Announcement</option>
              <option value="prayer">Prayer</option>
              <option value="pledge">Pledge</option>
              <option value="advertisement">Advertisement</option>
              <option value="custom">Custom</option>
            </select>
          </div>
          <div class="form-group">
            <label>Title</label>
            <input v-model="slotForm.title" required />
          </div>
          <div class="form-group">
            <label>Description</label>
            <textarea v-model="slotForm.description" placeholder="Optional context"></textarea>
          </div>
          <div style="display: flex; gap: 1rem;">
            <div class="form-group" style="flex: 1;">
              <label>Order</label>
              <input v-model.number="slotForm.order" type="number" min="1" required />
            </div>
            <div class="form-group" style="flex: 1;">
              <label>Duration (min)</label>
              <input v-model.number="slotForm.duration_minutes" type="number" min="1" max="30" />
            </div>
          </div>
          <div style="display: flex; gap: 1rem;">
            <div class="form-group" style="flex: 1;">
              <label>Start Time</label>
              <input v-model="slotForm.start_time" type="time" />
            </div>
            <div class="form-group" style="flex: 1;">
              <label>End Time</label>
              <input v-model="slotForm.end_time" type="time" />
            </div>
          </div>
          <div class="form-group">
            <label>Auto-Fill Content</label>
            <textarea v-model="slotForm.auto_fill_content" rows="3" placeholder="Pre-filled content (optional)"></textarea>
          </div>
          <p v-if="formError" style="color: var(--danger); font-size: 0.85rem; margin-bottom: 1rem;">{{ formError }}</p>
          <div style="display: flex; gap: 0.75rem; justify-content: flex-end;">
            <button type="button" class="btn btn-outline" @click="showSlotModal = false">Cancel</button>
            <button type="submit" class="btn btn-primary" :disabled="submitting">{{ submitting ? 'Saving...' : (editingSlotId ? 'Save Changes' : 'Add Slot') }}</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '../stores/user'
import { useAssemblyStore } from '../stores/assembly'
import api from '../composables/useApi'

const router = useRouter()
const userStore = useUserStore()
const assemblyStore = useAssemblyStore()

const selectedAssembly = ref(null)
const showCreateAssembly = ref(false)
const showEditAssembly = ref(false)
const showSlotModal = ref(false)
const submitting = ref(false)
const formError = ref('')
const submissionCache = ref({})

const newAssembly = reactive({ title: '', assembly_date: '', start_time: '08:00', end_time: '', description: '' })
const editAssemblyForm = reactive({ title: '', assembly_date: '', start_time: '', end_time: '', description: '', is_active: true })
const slotForm = reactive({ slot_type: 'word_of_day', title: '', description: '', order: 1, duration_minutes: 3, start_time: '', end_time: '', auto_fill_content: '' })
const editingSlotId = ref(null)

const typeNames = { word_of_day: 'Word of the Day', idiom: 'Idiom', thought: 'Thought', announcement: 'Announcement', prayer: 'Prayer', pledge: 'Pledge', advertisement: 'Advertisement', custom: 'Custom' }
const statusNames = { open: 'Open', claimed: 'Claimed', submitted: 'Submitted', approved: 'Approved', rejected: 'Rejected', auto_filled: 'Auto-Filled' }
function formatType(t) { return typeNames[t] || t }
function formatStatus(s) { return statusNames[s] || s }

const slotTitles = { word_of_day: 'Word of the Day', idiom: 'Idiom of the Day', thought: 'Thought for the Day', announcement: 'Announcements', prayer: 'Opening Prayer', pledge: 'School Pledge', advertisement: 'Advertisement', custom: 'Custom Slot' }
function onSlotTypeChange() {
  if (!editingSlotId.value) slotForm.title = slotTitles[slotForm.slot_type] || ''
}

function getSubmissionTitle(contentId) {
  const sub = submissionCache.value[contentId]
  return sub ? `"${sub.title}" — ${sub.body.slice(0, 80)}${sub.body.length > 80 ? '...' : ''}` : `Submission #${contentId}`
}

async function selectAssembly(a) {
  await assemblyStore.fetchAssembly(a.id)
  selectedAssembly.value = assemblyStore.currentAssembly
  await loadSubmissionCache()
}

function backToList() {
  selectedAssembly.value = null
  assemblyStore.currentAssembly = null
  assemblyStore.slots = []
}

async function loadSubmissionCache() {
  for (const slot of assemblyStore.slots) {
    if (slot.content_id && !submissionCache.value[slot.content_id]) {
      try {
        const { data } = await api.get(`/content/${slot.content_id}`)
        submissionCache.value[slot.content_id] = data
      } catch {}
    }
  }
}

async function createAssembly() {
  submitting.value = true; formError.value = ''
  try {
    const a = await assemblyStore.createAssembly(newAssembly)
    showCreateAssembly.value = false
    newAssembly.title = ''; newAssembly.assembly_date = ''; newAssembly.end_time = ''; newAssembly.description = ''
    await selectAssembly(a)
  } catch (e) { formError.value = e.response?.data?.detail || 'Failed to create' }
  submitting.value = false
}

function openEditAssembly() {
  editAssemblyForm.title = selectedAssembly.value.title
  editAssemblyForm.assembly_date = selectedAssembly.value.assembly_date
  editAssemblyForm.start_time = selectedAssembly.value.start_time
  editAssemblyForm.end_time = selectedAssembly.value.end_time || ''
  editAssemblyForm.description = selectedAssembly.value.description || ''
  editAssemblyForm.is_active = selectedAssembly.value.is_active
  formError.value = ''
  showEditAssembly.value = true
}

async function saveAssembly() {
  submitting.value = true; formError.value = ''
  try {
    await assemblyStore.updateAssembly(selectedAssembly.value.id, { ...editAssemblyForm })
    showEditAssembly.value = false
  } catch (e) { formError.value = e.response?.data?.detail || 'Failed to save' }
  submitting.value = false
}

async function deleteAssembly() {
  if (!confirm('Delete this assembly and all its slots?')) return
  await assemblyStore.deleteAssembly(selectedAssembly.value.id)
  backToList()
}

function openAddSlot() {
  editingSlotId.value = null
  slotForm.slot_type = 'word_of_day'
  slotForm.title = slotTitles['word_of_day']
  slotForm.description = ''
  slotForm.order = assemblyStore.slots.length + 1
  slotForm.duration_minutes = 3
  slotForm.start_time = ''
  slotForm.end_time = ''
  slotForm.auto_fill_content = ''
  formError.value = ''
  showSlotModal.value = true
}

function openEditSlot(slot) {
  editingSlotId.value = slot.id
  slotForm.slot_type = slot.slot_type
  slotForm.title = slot.title
  slotForm.description = slot.description || ''
  slotForm.order = slot.order
  slotForm.duration_minutes = slot.duration_minutes
  slotForm.start_time = slot.start_time || ''
  slotForm.end_time = slot.end_time || ''
  slotForm.auto_fill_content = slot.auto_fill_content || ''
  formError.value = ''
  showSlotModal.value = true
}

async function saveSlot() {
  submitting.value = true; formError.value = ''
  try {
    if (editingSlotId.value) {
      await assemblyStore.updateSlot(editingSlotId.value, { ...slotForm })
    } else {
      await assemblyStore.addSlot(selectedAssembly.value.id, { ...slotForm })
    }
    showSlotModal.value = false
    await assemblyStore.fetchAssembly(selectedAssembly.value.id)
  } catch (e) { formError.value = e.response?.data?.detail || 'Failed to save slot' }
  submitting.value = false
}

async function removeSlot(slot) {
  if (!confirm(`Delete slot "${slot.title}"?`)) return
  await assemblyStore.deleteSlot(slot.id)
}

async function claimSlot(slot) {
  try { await assemblyStore.claimSlot(slot.id) } catch (e) { alert(e.response?.data?.detail || 'Cannot claim') }
}

async function unclaimSlot(slot) {
  await assemblyStore.unclaimSlot(slot.id)
}

async function autoFillSlot(slot) {
  await assemblyStore.autoFillSlot(slot.id)
}

async function smartSuggest(slot) {
  slot._suggesting = true
  try {
    const text = await assemblyStore.suggestContent(slot.slot_type)
    slot._suggestText = text
  } catch { slot._suggestText = 'Could not generate suggestion.' }
  slot._suggesting = false
}

function goSubmit(slot) {
  router.push({ path: '/submit', query: { slot_id: slot.id, slot_type: slot.slot_type, title: slot.title } })
}

const dragIndex = ref(null)
const dragOverIndex = ref(null)

function onDragStart(e, index) {
  dragIndex.value = index
  e.dataTransfer.effectAllowed = 'move'
}
function onDragOver(e, index) {
  dragOverIndex.value = index
}
function onDrop(e, targetIndex) {
  e.preventDefault()
  if (dragIndex.value === null || dragIndex.value === targetIndex) return
  const items = [...assemblyStore.slots]
  const [moved] = items.splice(dragIndex.value, 1)
  items.splice(targetIndex, 0, moved)
  assemblyStore.slots = items
  const slotIds = items.map(s => s.id)
  assemblyStore.reorderSlots(selectedAssembly.value.id, slotIds)
  dragIndex.value = null
  dragOverIndex.value = null
}
function onDragEnd() {
  dragIndex.value = null
  dragOverIndex.value = null
}

onMounted(() => { assemblyStore.fetchAssemblies() })
</script>
