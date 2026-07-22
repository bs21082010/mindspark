<template>
  <div class="fade-in">
    <div class="page-header">
      <h2>Review Content</h2>
      <p>Review and approve student submissions</p>
    </div>

    <div class="table-container">
      <table>
        <thead>
          <tr><th>Student</th><th>Type</th><th>Title</th><th>Content</th><th>Date</th><th>Actions</th></tr>
        </thead>
        <tbody>
          <tr v-for="s in assemblyStore.pendingReviews" :key="s.id">
            <td>{{ s.author_id }}</td>
            <td><span :class="['slot-type-badge', `badge-${s.slot_type.replace('_', '-')}`]">{{ formatType(s.slot_type) }}</span></td>
            <td>{{ s.title }}</td>
            <td style="max-width: 300px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">{{ s.body }}</td>
            <td>{{ new Date(s.created_at).toLocaleDateString() }}</td>
            <td>
              <div style="display: flex; gap: 0.5rem;">
                <button class="btn btn-sm btn-success" @click="review(s.id, 'approved')">Approve</button>
                <button class="btn btn-sm btn-danger" @click="review(s.id, 'rejected')">Reject</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
      <p v-if="!assemblyStore.pendingReviews.length" style="color: var(--text-muted); text-align: center; padding: 2rem;">No pending reviews.</p>
    </div>
  </div>
</template>

<script setup>
import { onMounted } from 'vue'
import { useAssemblyStore } from '../stores/assembly'

const assemblyStore = useAssemblyStore()
const typeNames = { word_of_day: 'Word of the Day', idiom: 'Idiom', thought: 'Thought', announcement: 'Announcement' }
function formatType(t) { return typeNames[t] || t }

async function review(id, status) {
  await assemblyStore.reviewContent(id, status, status === 'rejected' ? 'Needs revision' : null)
  assemblyStore.fetchPendingReviews()
}

onMounted(() => { assemblyStore.fetchPendingReviews() })
</script>
