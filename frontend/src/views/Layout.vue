<template>
  <div class="app-layout">
    <aside class="sidebar">
      <div class="sidebar-brand">
        <h1>MindSpark</h1>
        <span>School Assembly Planner</span>
      </div>
      <nav>
        <router-link to="/" exact-active-class="active">Dashboard</router-link>
        <router-link to="/timeline" active-class="active">Timeline</router-link>
        <router-link v-if="userStore.isTeacher" to="/schedule" active-class="active">Schedule</router-link>
        <router-link to="/submit" active-class="active">Submit Content</router-link>
        <router-link v-if="userStore.isTeacher" to="/review" active-class="active">Review</router-link>
        <router-link to="/library" active-class="active">Content Library</router-link>
        <router-link to="/analytics" active-class="active">Analytics</router-link>
      </nav>
      <div class="sidebar-user" @click="handleLogout" style="cursor: pointer;" title="Click to log out">
        <div class="avatar">{{ userStore.user?.full_name?.charAt(0) || '?' }}</div>
        <div class="info">
          <div class="name">{{ userStore.user?.full_name }}</div>
          <div class="role">{{ userStore.user?.role }}</div>
        </div>
        <div class="points">{{ userStore.user?.points }} pts</div>
      </div>
    </aside>
    <main class="main-content">
      <router-view />
    </main>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'
import { useUserStore } from '../stores/user'
const router = useRouter()
const userStore = useUserStore()
function handleLogout() {
  userStore.logout()
  router.push('/login')
}
</script>
