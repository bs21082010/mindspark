import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '../composables/useApi'

export const useAssemblyStore = defineStore('assembly', () => {
  const assemblies = ref([])
  const currentAssembly = ref(null)
  const slots = ref([])
  const openSlots = ref([])
  const submissions = ref([])
  const pendingReviews = ref([])

  async function fetchAssemblies() {
    const { data } = await api.get('/assemblies/')
    assemblies.value = data
  }

  async function fetchAssembly(id) {
    const { data } = await api.get(`/assemblies/${id}`)
    currentAssembly.value = data.assembly
    slots.value = data.slots
  }

  async function createAssembly(form) {
    const { data } = await api.post('/assemblies/', form)
    assemblies.value.unshift(data)
    return data
  }

  async function deleteAssembly(id) {
    await api.delete(`/assemblies/${id}`)
    assemblies.value = assemblies.value.filter(a => a.id !== id)
    if (currentAssembly.value?.id === id) {
      currentAssembly.value = null
      slots.value = []
    }
  }

  async function updateAssembly(id, form) {
    const { data } = await api.put(`/assemblies/${id}`, form)
    const idx = assemblies.value.findIndex(a => a.id === id)
    if (idx !== -1) assemblies.value[idx] = data
    if (currentAssembly.value?.id === id) currentAssembly.value = data
    return data
  }

  async function addSlot(assemblyId, form) {
    const { data } = await api.post(`/assemblies/${assemblyId}/slots`, form)
    return data
  }

  async function deleteSlot(slotId) {
    await api.delete(`/assemblies/slots/${slotId}`)
    slots.value = slots.value.filter(s => s.id !== slotId)
  }

  async function updateSlot(slotId, form) {
    const { data } = await api.put(`/assemblies/slots/${slotId}`, form)
    const idx = slots.value.findIndex(s => s.id === slotId)
    if (idx !== -1) slots.value[idx] = data
    return data
  }

  async function reorderSlots(assemblyId, slotIds) {
    await api.put(`/assemblies/${assemblyId}/slots/reorder`, { slot_ids: slotIds })
  }

  async function claimSlot(slotId) {
    const { data } = await api.post(`/assemblies/slots/${slotId}/claim`)
    const idx = slots.value.findIndex(s => s.id === slotId)
    if (idx !== -1) slots.value[idx] = data
    return data
  }

  async function unclaimSlot(slotId) {
    const { data } = await api.post(`/assemblies/slots/${slotId}/unclaim`)
    const idx = slots.value.findIndex(s => s.id === slotId)
    if (idx !== -1) slots.value[idx] = data
    return data
  }

  async function autoFillSlot(slotId) {
    const { data } = await api.post(`/assemblies/slots/${slotId}/auto-fill`)
    const idx = slots.value.findIndex(s => s.id === slotId)
    if (idx !== -1) slots.value[idx] = data
    return data
  }

  async function fetchOpenSlots() {
    const { data } = await api.get('/assemblies/slots/open')
    openSlots.value = data
  }

  async function submitContent(form) {
    const { data } = await api.post('/content/', form)
    return data
  }

  async function fetchSubmissions() {
    const { data } = await api.get('/content/')
    submissions.value = data
  }

  async function fetchPendingReviews() {
    const { data } = await api.get('/content/pending')
    pendingReviews.value = data
  }

  async function reviewContent(id, status, note) {
    const { data } = await api.put(`/content/${id}/review`, { status, review_note: note })
    return data
  }

  async function suggestContent(slotType) {
    const { data } = await api.post('/ai/suggest', null, { params: { slot_type: slotType } })
    return data.suggestion
  }

  async function lookupWord(word) {
    const { data } = await api.get(`/dictionary/word/${encodeURIComponent(word)}`)
    return data
  }

  async function getRandomWord() {
    const { data } = await api.get('/dictionary/word')
    return data
  }

  async function getRandomQuote() {
    const { data } = await api.get('/dictionary/quote')
    return data
  }

  return {
    assemblies, currentAssembly, slots, openSlots, submissions, pendingReviews,
    fetchAssemblies, fetchAssembly, createAssembly, updateAssembly, deleteAssembly,
    addSlot, updateSlot, deleteSlot, reorderSlots, claimSlot, unclaimSlot, autoFillSlot,
    fetchOpenSlots, submitContent, fetchSubmissions, fetchPendingReviews, reviewContent,
    suggestContent, lookupWord, getRandomWord, getRandomQuote,
  }
})
