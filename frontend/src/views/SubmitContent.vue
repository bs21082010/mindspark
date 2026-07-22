<template>
  <div class="fade-in">
    <div class="page-header">
      <h2>Submit Content</h2>
      <p>{{ linkedSlot ? `Submitting for: ${linkedSlot.title}` : 'Submit your Word of the Day, Idiom, Thought, or Announcement' }}</p>
    </div>

    <div v-if="linkedSlot" style="margin-bottom: 1.5rem;">
      <div class="card" style="border-color: var(--accent);">
        <div style="display: flex; justify-content: space-between; align-items: center;">
          <div>
            <span :class="['slot-type-badge', `badge-${linkedSlot.slot_type.replace('_', '-')}`]">{{ formatType(linkedSlot.slot_type) }}</span>
            <h4 style="margin-top: 0.5rem;">{{ linkedSlot.title }}</h4>
          </div>
          <button class="btn btn-sm btn-outline" @click="clearLink">Clear</button>
        </div>
      </div>
    </div>

    <div class="card" style="max-width: 700px;">
      <form @submit.prevent="submit">
        <div class="form-group">
          <label>Content Type</label>
          <select v-model="form.slot_type">
            <option value="word_of_day">Word of the Day</option>
            <option value="idiom">Idiom</option>
            <option value="thought">Thought / Quote</option>
            <option value="announcement">Announcement</option>
            <option value="advertisement">Advertisement</option>
          </select>
        </div>
        <div class="form-group">
          <label>Title</label>
          <input v-model="form.title" required :placeholder="placeholderTitle" />
        </div>
        <div class="form-group">
          <label>Content</label>
          <textarea v-model="form.body" required rows="4" :placeholder="placeholderBody"></textarea>
        </div>
        <div class="form-group">
          <label>Source / Attribution</label>
          <input v-model="form.source" placeholder="e.g., Oxford Dictionary, Anonymous" />
        </div>

        <!-- Quick-fill buttons -->
        <div style="display: flex; gap: 0.5rem; flex-wrap: wrap; margin-bottom: 1rem;">
          <button type="button" class="btn btn-outline btn-sm" @click="fetchRandomWord" :disabled="aiLoading">
            {{ aiLoading ? 'Loading...' : 'Random Word' }}
          </button>
          <button type="button" class="btn btn-outline btn-sm" @click="fetchRandomQuote" :disabled="aiLoading">
            {{ aiLoading ? 'Loading...' : 'Random Quote' }}
          </button>
          <button type="button" class="btn btn-outline btn-sm" @click="getAISuggestion" :disabled="aiLoading">
            {{ aiLoading ? 'Loading...' : 'AI Suggest' }}
          </button>
        </div>

        <!-- Word lookup -->
        <div v-if="form.slot_type === 'word_of_day'" style="margin-bottom: 1rem;">
          <div style="display: flex; gap: 0.5rem;">
            <input v-model="lookupInput" placeholder="Look up a word..." style="flex: 1;" />
            <button type="button" class="btn btn-sm btn-primary" @click="lookupWord" :disabled="lookupLoading || !lookupInput">
              {{ lookupLoading ? '...' : 'Lookup' }}
            </button>
          </div>
          <div v-if="lookupResult" class="card" style="margin-top: 0.75rem; padding: 1rem;">
            <p style="font-weight: 600; margin-bottom: 0.5rem;">{{ lookupResult.word }} <span v-if="lookupResult.phonetic" style="color: var(--text-muted); font-weight: 400;">{{ lookupResult.phonetic }}</span></p>
            <audio v-if="lookupResult.audio" :src="lookupResult.audio" controls style="height: 32px; margin-bottom: 0.5rem;"></audio>
            <div v-for="(def, i) in lookupResult.definitions" :key="i" style="margin-bottom: 0.5rem;">
              <p style="font-size: 0.85rem;"><span style="color: var(--accent); font-weight: 600;">{{ def.part_of_speech }}</span> {{ def.definition }}</p>
              <p v-if="def.example" style="font-size: 0.8rem; color: var(--text-muted); font-style: italic; margin-left: 0.5rem;">"{{ def.example }}"</p>
            </div>
            <button type="button" class="btn btn-sm btn-success" style="margin-top: 0.5rem;" @click="useWord(lookupResult)">
              Use This Word
            </button>
          </div>
        </div>

        <p v-if="message" style="color: var(--success); font-size: 0.85rem; margin-bottom: 1rem;">{{ message }}</p>
        <p v-if="error" style="color: var(--danger); font-size: 0.85rem; margin-bottom: 1rem;">{{ error }}</p>

        <button type="submit" class="btn btn-primary" :disabled="submitting">
          {{ submitting ? 'Submitting...' : 'Submit Content' }}
        </button>
      </form>
    </div>

    <h3 style="margin-top: 2rem; margin-bottom: 1rem;">My Submissions</h3>
    <div class="table-container">
      <table>
        <thead>
          <tr><th>Type</th><th>Title</th><th>Status</th><th>Points</th><th>Date</th></tr>
        </thead>
        <tbody>
          <tr v-for="s in assemblyStore.submissions" :key="s.id">
            <td><span :class="['slot-type-badge', `badge-${s.slot_type.replace('_', '-')}`]">{{ formatType(s.slot_type) }}</span></td>
            <td>{{ s.title }}</td>
            <td><span :class="['status', `status-${s.status}`]">{{ s.status }}</span></td>
            <td>{{ s.points_awarded }}</td>
            <td>{{ new Date(s.created_at).toLocaleDateString() }}</td>
          </tr>
        </tbody>
      </table>
      <p v-if="!assemblyStore.submissions.length" style="color: var(--text-muted); text-align: center; padding: 1rem;">No submissions yet.</p>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAssemblyStore } from '../stores/assembly'

const route = useRoute()
const router = useRouter()
const assemblyStore = useAssemblyStore()

const form = reactive({ slot_type: 'word_of_day', title: '', body: '', source: '', slot_id: null })
const submitting = ref(false)
const message = ref('')
const error = ref('')
const aiLoading = ref(false)
const linkedSlot = ref(null)
const lookupInput = ref('')
const lookupResult = ref(null)
const lookupLoading = ref(false)

const typeNames = { word_of_day: 'Word of the Day', idiom: 'Idiom', thought: 'Thought', announcement: 'Announcement' }
function formatType(t) { return typeNames[t] || t }

const placeholderTitle = computed(() => ({
  word_of_day: 'e.g., Ephemeral', idiom: 'e.g., Break the ice', thought: 'e.g., Daily Reflection', announcement: 'e.g., Science Fair',
}[form.slot_type]))
const placeholderBody = computed(() => ({
  word_of_day: 'Define the word and use it in a sentence', idiom: 'Meaning and example', thought: 'A quote or reflection', announcement: 'Event details',
}[form.slot_type]))

function clearLink() {
  linkedSlot.value = null
  form.slot_id = null
  router.replace({ path: '/submit' })
}

async function submit() {
  submitting.value = true; message.value = ''; error.value = ''
  try {
    await assemblyStore.submitContent(form)
    message.value = 'Content submitted successfully! Awaiting review.'
    form.title = ''; form.body = ''; form.source = ''
    assemblyStore.fetchSubmissions()
  } catch (e) { error.value = e.response?.data?.detail || 'Failed to submit' }
  submitting.value = false
}

async function getAISuggestion() {
  aiLoading.value = true
  try {
    const text = await assemblyStore.suggestContent(form.slot_type)
    form.body = text
    message.value = 'Suggestion loaded into content. Edit as needed!'
  } catch { error.value = 'Could not get suggestion' }
  aiLoading.value = false
}

async function fetchRandomWord() {
  aiLoading.value = true
  try {
    const wordData = await assemblyStore.getRandomWord()
    form.title = wordData.word
    form.body = `${wordData.word} (${wordData.part_of_speech}): ${wordData.definition}`
    form.source = 'Oxford Dictionary'
    form.slot_type = 'word_of_day'
    message.value = 'Random word loaded! Edit or use the Lookup button for full details.'
  } catch { error.value = 'Could not fetch word' }
  aiLoading.value = false
}

async function fetchRandomQuote() {
  aiLoading.value = true
  try {
    const q = await assemblyStore.getRandomQuote()
    form.title = `Quote — ${q.author}`
    form.body = `"${q.quote}"`
    form.source = q.author
    form.slot_type = 'thought'
    message.value = 'Random quote loaded!'
  } catch { error.value = 'Could not fetch quote' }
  aiLoading.value = false
}

async function lookupWord() {
  if (!lookupInput.value) return
  lookupLoading.value = true; lookupResult.value = null
  try {
    lookupResult.value = await assemblyStore.lookupWord(lookupInput.value.trim())
  } catch { lookupResult.value = { word: lookupInput.value, phonetic: '', audio: null, definitions: [{ definition: 'Lookup failed.', part_of_speech: '', example: null }] } }
  lookupLoading.value = false
}

function useWord(wordData) {
  form.title = wordData.word
  const defs = wordData.definitions.map(d => {
    let line = `(${d.part_of_speech}) ${d.definition}`
    if (d.example) line += ` — "${d.example}"`
    return line
  }).join('\n')
  form.body = defs || wordData.word
  form.source = 'Oxford Dictionary'
  form.slot_type = 'word_of_day'
  message.value = 'Word loaded into form!'
}

onMounted(() => {
  assemblyStore.fetchSubmissions()
  if (route.query.slot_id) {
    form.slot_id = parseInt(route.query.slot_id)
    form.slot_type = route.query.slot_type || 'word_of_day'
    linkedSlot.value = { slot_type: form.slot_type, title: route.query.title || 'Slot' }
  }
})
</script>
