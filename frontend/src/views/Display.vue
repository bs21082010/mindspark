<template>
  <div class="display-mode" v-if="current">
    <div style="position: fixed; top: 1rem; right: 1rem; display: flex; gap: 0.75rem; z-index: 10;">
      <button class="btn btn-outline btn-sm" @click="$router.push('/')">Exit Display</button>
      <button class="btn btn-primary btn-sm" @click="toggleAutoPlay">
        {{ autoPlaying ? 'Pause' : 'Auto Play' }}
      </button>
    </div>

    <div style="position: fixed; top: 1rem; left: 1rem; z-index: 10;">
      <span :class="['slot-type-badge', `badge-${current.slot_type.replace('_', '-')}`]" style="font-size: 0.9rem; padding: 0.4rem 1rem;">
        {{ formatType(current.slot_type) }}
      </span>
    </div>

    <div v-if="current.start_time && current.end_time" style="position: fixed; top: 1rem; left: 50%; transform: translateX(-50%); z-index: 10;">
      <span style="color: var(--text-muted); font-size: 0.85rem; background: var(--bg-card); padding: 0.3rem 0.8rem; border-radius: 20px;">
        {{ current.start_time }} — {{ current.end_time }}
      </span>
    </div>

    <div style="position: fixed; bottom: 2rem; left: 50%; transform: translateX(-50%); display: flex; gap: 0.75rem; align-items: center; z-index: 10;">
      <button class="btn btn-outline" @click="prev" :disabled="currentIndex <= 0">Previous</button>
      <span style="display: flex; align-items: center; color: var(--text-muted); font-size: 0.85rem;">
        {{ currentIndex + 1 }} / {{ allSlots.length }}
      </span>
      <button class="btn btn-outline" @click="next" :disabled="currentIndex >= allSlots.length - 1">Next</button>
    </div>

    <div style="position: fixed; top: 3.5rem; left: 50%; transform: translateX(-50%); z-index: 10;">
      <h3 style="color: var(--text-muted); font-size: 0.9rem;">{{ assemblyStore.currentAssembly?.title }} — {{ assemblyStore.currentAssembly?.assembly_date }}</h3>
    </div>

    <transition name="fade" mode="out-in">
      <div :key="currentIndex" style="text-align: center; max-width: 900px;">
        <template v-if="current.slot_type === 'advertisement'">
          <div class="display-title" style="color: var(--accent);">📢 {{ displayTitle }}</div>
          <div class="display-body" style="font-size: 1.6rem; line-height: 1.6;">{{ displayBody }}</div>
          <div v-if="displaySource" class="display-source">— {{ displaySource }}</div>
        </template>
        <template v-else>
          <div class="display-title">{{ displayTitle }}</div>
          <div class="display-body">{{ displayBody }}</div>
          <div v-if="displaySource" class="display-source">— {{ displaySource }}</div>
        </template>
      </div>
    </transition>
  </div>

  <div v-else class="display-mode">
    <div class="display-title" style="color: var(--text-muted);">Loading assembly...</div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import { useAssemblyStore } from '../stores/assembly'
import api from '../composables/useApi'

const route = useRoute()
const assemblyStore = useAssemblyStore()
const currentIndex = ref(0)
const autoPlaying = ref(false)
let autoTimer = null

const contentCache = ref({})

const allSlots = computed(() => assemblyStore.slots)
const current = computed(() => allSlots.value[currentIndex.value] || null)

const displayTitle = computed(() => {
  if (!current.value) return ''
  const sub = contentCache.value[current.value.content_id]
  if (sub) return sub.title
  if (current.value.auto_fill_content) {
    const parts = current.value.auto_fill_content.split(' — ')
    return parts[0] || current.value.title
  }
  return current.value.title
})

const displayBody = computed(() => {
  if (!current.value) return ''
  const sub = contentCache.value[current.value.content_id]
  if (sub) return sub.body
  if (current.value.auto_fill_content) {
    const parts = current.value.auto_fill_content.split(' — ')
    return parts.slice(1).join(' — ') || current.value.auto_fill_content
  }
  return 'Content pending'
})

const displaySource = computed(() => {
  if (!current.value) return ''
  const sub = contentCache.value[current.value.content_id]
  if (sub?.source) return sub.source
  return current.value.description || ''
})

const typeNames = { word_of_day: 'Word of the Day', idiom: 'Idiom', thought: 'Thought', announcement: 'Announcement', prayer: 'Prayer', pledge: 'Pledge', advertisement: 'Advertisement', custom: 'Custom' }
function formatType(t) { return typeNames[t] || t }

function next() { if (currentIndex.value < allSlots.value.length - 1) currentIndex.value++ }
function prev() { if (currentIndex.value > 0) currentIndex.value-- }

function toggleAutoPlay() {
  autoPlaying.value = !autoPlaying.value
  if (autoPlaying.value) {
    autoTimer = setInterval(() => {
      if (currentIndex.value < allSlots.value.length - 1) currentIndex.value++
      else { autoPlaying.value = false; clearInterval(autoTimer) }
    }, 5000)
  } else {
    clearInterval(autoTimer)
  }
}

async function fetchContent() {
  for (const slot of allSlots.value) {
    if (slot.content_id && !contentCache.value[slot.content_id]) {
      try {
        const { data } = await api.get(`/content/${slot.content_id}`)
        contentCache.value[slot.content_id] = data
      } catch {}
    }
  }
}

onMounted(async () => {
  await assemblyStore.fetchAssembly(route.params.assemblyId)
  await fetchContent()
})
onUnmounted(() => { clearInterval(autoTimer) })
</script>

<style scoped>
.fade-enter-active, .fade-leave-active { transition: opacity 0.5s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>
