<template>
  <div class="fade-in">
    <div class="page-header">
      <h2>Analytics</h2>
      <p>Track participation, trends, and engagement</p>
    </div>

    <div class="stats-grid">
      <div class="stat-card">
        <div class="stat-value">{{ overview.total_users || 0 }}</div>
        <div class="stat-label">Total Users</div>
      </div>
      <div class="stat-card">
        <div class="stat-value">{{ overview.total_submissions || 0 }}</div>
        <div class="stat-label">Submissions</div>
      </div>
      <div class="stat-card">
        <div class="stat-value">{{ overview.approved_submissions || 0 }}</div>
        <div class="stat-label">Approved</div>
      </div>
      <div class="stat-card">
        <div class="stat-value">{{ overview.total_assemblies || 0 }}</div>
        <div class="stat-label">Assemblies</div>
      </div>
    </div>

    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 1.5rem;">
      <div class="card">
        <h3 style="margin-bottom: 1rem;">Top Contributors</h3>
        <table>
          <thead>
            <tr><th>#</th><th>Name</th><th>Role</th><th>Points</th></tr>
          </thead>
          <tbody>
            <tr v-for="(u, i) in contributors" :key="u.id">
              <td>{{ i + 1 }}</td>
              <td>{{ u.full_name }}</td>
              <td><span class="status status-claimed">{{ u.role }}</span></td>
              <td style="font-weight: 700; color: var(--accent);">{{ u.points }}</td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="card">
        <h3 style="margin-bottom: 1rem;">Content Trends</h3>
        <div v-for="(count, type) in trends" :key="type" style="display: flex; align-items: center; gap: 1rem; margin-bottom: 0.75rem;">
          <span :class="['slot-type-badge', `badge-${type.replace('_', '-')}`]">{{ formatType(type) }}</span>
          <div style="flex: 1; background: var(--bg-elevated); height: 8px; border-radius: 4px; overflow: hidden;">
            <div :style="{ width: trendPercent(count) + '%', height: '100%', background: 'var(--primary-light)', borderRadius: '4px' }"></div>
          </div>
          <span style="font-size: 0.8rem; color: var(--text-muted); min-width: 30px; text-align: right;">{{ count }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import api from '../composables/useApi'

const overview = ref({})
const contributors = ref([])
const trends = ref({})
const typeNames = { word_of_day: 'Word of the Day', idiom: 'Idiom', thought: 'Thought', announcement: 'Announcement' }
function formatType(t) { return typeNames[t] || t }

function trendPercent(count) {
  const max = Math.max(...Object.values(trends.value), 1)
  return (count / max) * 100
}

onMounted(async () => {
  const [o, c, t] = await Promise.all([
    api.get('/analytics/overview'),
    api.get('/analytics/top-contributors'),
    api.get('/analytics/content-trends'),
  ])
  overview.value = o.data
  contributors.value = c.data
  trends.value = t.data
})
</script>
