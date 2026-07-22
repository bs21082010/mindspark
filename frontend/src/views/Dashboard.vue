<template>
  <div class="fade-in">
    <div class="page-header">
      <h2>Dashboard</h2>
      <p>Welcome back, {{ userStore.user?.full_name }}</p>
    </div>

    <div class="stats-grid">
      <div class="stat-card">
        <div class="stat-value">{{ stats.total_assemblies || 0 }}</div>
        <div class="stat-label">Assemblies</div>
      </div>
      <div class="stat-card">
        <div class="stat-value">{{ stats.total_submissions || 0 }}</div>
        <div class="stat-label">Submissions</div>
      </div>
      <div class="stat-card">
        <div class="stat-value">{{ stats.approved_submissions || 0 }}</div>
        <div class="stat-label">Approved</div>
      </div>
      <div class="stat-card">
        <div class="stat-value">{{ userStore.user?.points || 0 }}</div>
        <div class="stat-label">My Points</div>
      </div>
    </div>

    <h3 style="margin-bottom: 1rem;">Assemblies</h3>
    <div class="card-grid">
      <div v-for="a in assemblyStore.assemblies" :key="a.id" class="card" style="cursor: pointer;" @click="$router.push('/timeline')">
        <div style="display: flex; justify-content: space-between; align-items: start;">
          <div>
            <h4>{{ a.title }}</h4>
            <p style="color: var(--text-muted); font-size: 0.85rem;">{{ a.assembly_date }} at {{ a.start_time }}</p>
          </div>
          <span :class="['status', a.is_active ? 'status-approved' : 'status-open']">
            {{ a.is_active ? 'Active' : 'Past' }}
          </span>
        </div>
      </div>
      <div v-if="!assemblyStore.assemblies.length" class="card" style="text-align: center; color: var(--text-muted);">
        No assemblies yet. Create one from the Timeline page.
      </div>
    </div>

    <div style="margin-top: 2rem; display: flex; gap: 1rem;">
      <button class="btn btn-primary" @click="$router.push('/timeline')">Open Timeline</button>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useUserStore } from '../stores/user'
import { useAssemblyStore } from '../stores/assembly'
import api from '../composables/useApi'

const userStore = useUserStore()
const assemblyStore = useAssemblyStore()
const stats = ref({})

async function loadStats() {
  try {
    const { data } = await api.get('/analytics/overview')
    stats.value = data
  } catch {}
}

onMounted(() => {
  assemblyStore.fetchAssemblies()
  loadStats()
})
</script>
