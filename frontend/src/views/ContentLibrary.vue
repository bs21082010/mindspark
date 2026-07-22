<template>
  <div class="fade-in">
    <div class="page-header">
      <h2>Content Library</h2>
      <p>Curated idioms, quotes, and words for auto-fill and inspiration</p>
    </div>

    <div style="display: flex; gap: 1rem; margin-bottom: 1.5rem; align-items: center;">
      <select v-model="filterCategory" class="btn btn-outline" style="padding: 0.5rem 1rem;">
        <option value="">All</option>
        <option value="idiom">Idioms</option>
        <option value="quote">Quotes</option>
        <option value="word">Words</option>
        <option value="thought">Thoughts</option>
      </select>
      <button class="btn btn-primary" @click="showAdd = true">+ Add Item</button>
      <button class="btn btn-outline" @click="getRandom">Random Pick</button>
    </div>

    <div v-if="randomItem" class="card" style="max-width: 600px; margin-bottom: 1.5rem; border-color: var(--accent);">
      <div style="display: flex; justify-content: space-between; align-items: start;">
        <div>
          <span :class="['slot-type-badge', `badge-${randomItem.category}`]">{{ randomItem.category }}</span>
          <h4 style="margin-top: 0.5rem;">{{ randomItem.title }}</h4>
          <p style="color: var(--text-muted); margin-top: 0.25rem;">{{ randomItem.body }}</p>
        </div>
        <button class="btn btn-sm btn-outline" @click="randomItem = null">x</button>
      </div>
    </div>

    <div class="card-grid">
      <div v-for="item in items" :key="item.id" class="card">
        <span :class="['slot-type-badge', `badge-${item.category}`]">{{ item.category }}</span>
        <h4 style="margin-top: 0.5rem;">{{ item.title }}</h4>
        <p style="color: var(--text-muted); font-size: 0.85rem; margin-top: 0.25rem;">{{ item.body }}</p>
        <p v-if="item.source" style="color: var(--text-muted); font-size: 0.75rem; margin-top: 0.5rem;">Source: {{ item.source }}</p>
        <p style="color: var(--text-muted); font-size: 0.7rem; margin-top: 0.25rem;">Used {{ item.times_used }} times</p>
      </div>
    </div>

    <div v-if="showAdd" class="modal-overlay" @click.self="showAdd = false">
      <div class="modal">
        <h3>Add to Library</h3>
        <form @submit.prevent="addItem">
          <div class="form-group">
            <label>Category</label>
            <select v-model="newItem.category">
              <option value="idiom">Idiom</option>
              <option value="quote">Quote</option>
              <option value="word">Word</option>
              <option value="thought">Thought</option>
            </select>
          </div>
          <div class="form-group">
            <label>Title</label>
            <input v-model="newItem.title" required />
          </div>
          <div class="form-group">
            <label>Body</label>
            <textarea v-model="newItem.body" required></textarea>
          </div>
          <div class="form-group">
            <label>Source</label>
            <input v-model="newItem.source" />
          </div>
          <div style="display: flex; gap: 0.75rem; justify-content: flex-end;">
            <button type="button" class="btn btn-outline" @click="showAdd = false">Cancel</button>
            <button type="submit" class="btn btn-primary">Add</button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, watch } from 'vue'
import api from '../composables/useApi'

const items = ref([])
const filterCategory = ref('')
const showAdd = ref(false)
const randomItem = ref(null)

const newItem = reactive({ category: 'idiom', title: '', body: '', source: '' })

async function loadItems() {
  const params = filterCategory.value ? { category: filterCategory.value } : {}
  const { data } = await api.get('/library/', { params })
  items.value = data
}

async function addItem() {
  await api.post('/library/', null, { params: newItem })
  showAdd.value = false
  loadItems()
}

async function getRandom() {
  const cat = filterCategory.value || 'quote'
  try {
    const { data } = await api.get('/library/random', { params: { category: cat } })
    randomItem.value = data
  } catch {}
}

watch(filterCategory, loadItems)
onMounted(loadItems)
</script>
