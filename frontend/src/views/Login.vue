<template>
  <div class="login-container">
    <div class="login-card fade-in">
      <h1>MindSpark</h1>
      <p class="subtitle">Timeline-driven assembly planner</p>

      <div class="login-tabs">
        <button :class="{ active: mode === 'login' }" @click="switchMode('login')">Sign In</button>
        <button :class="{ active: mode === 'register' }" @click="switchMode('register')">Register</button>
      </div>

      <form @submit.prevent="handleSubmit">
        <div v-if="mode === 'register'" class="form-group">
          <label>Full Name</label>
          <input v-model="form.full_name" type="text" required placeholder="John Doe" />
        </div>
        <div class="form-group">
          <label>Username</label>
          <input v-model="form.username" type="text" required placeholder="johndoe" />
        </div>
        <div v-if="mode === 'register'" class="form-group">
          <label>Email</label>
          <input v-model="form.email" type="email" required placeholder="john@school.edu" />
        </div>
        <div class="form-group">
          <label>Password</label>
          <input v-model="form.password" type="password" required placeholder="Enter password" />
        </div>
        <div v-if="mode === 'register'" class="form-group">
          <label>Role</label>
          <select v-model="form.role">
            <option value="student">Student</option>
            <option value="teacher">Teacher</option>
          </select>
        </div>
        <div v-if="mode === 'register' && form.role === 'teacher'" class="form-group">
          <label>Teacher Type</label>
          <select v-model="form.teacher_type" required>
            <option value="">Select type</option>
            <option value="PGT">PGT (Post Graduate Teacher)</option>
            <option value="TGT">TGT (Trained Graduate Teacher)</option>
          </select>
        </div>
        <div v-if="mode === 'register'" class="form-group">
          <label>Grade (optional)</label>
          <input v-model="form.grade" type="text" placeholder="e.g. 10th" />
        </div>

        <p v-if="error" class="error-msg">{{ error }}</p>
        <p v-if="success" class="success-msg">{{ success }}</p>

        <button type="submit" class="btn btn-primary" style="width: 100%;" :disabled="loading">
          {{ loading ? 'Please wait...' : (mode === 'login' ? 'Sign In' : 'Create Account') }}
        </button>
      </form>

      <p v-if="mode === 'login'" style="text-align: center; margin-top: 1rem; font-size: 0.8rem; color: var(--text-muted);">
        Don't have an account? <a href="#" @click.prevent="switchMode('register')" style="color: var(--accent);">Register here</a>
      </p>
      <p v-else style="text-align: center; margin-top: 1rem; font-size: 0.8rem; color: var(--text-muted);">
        Already have an account? <a href="#" @click.prevent="switchMode('login')" style="color: var(--accent);">Sign in</a>
      </p>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useUserStore } from '../stores/user'

const router = useRouter()
const userStore = useUserStore()
const mode = ref('login')
const error = ref('')
const success = ref('')
const loading = ref(false)

const form = reactive({
  username: '',
  password: '',
  email: '',
  full_name: '',
  role: 'student',
  teacher_type: '',
  grade: '',
})

function switchMode(m) {
  mode.value = m
  error.value = ''
  success.value = ''
}

async function handleSubmit() {
  error.value = ''
  success.value = ''
  loading.value = true

  try {
    if (mode.value === 'login') {
      await userStore.login(form.username, form.password)
      router.push('/')
    } else {
      const payload = {
        username: form.username,
        password: form.password,
        email: form.email,
        full_name: form.full_name,
        role: form.role,
      }
      if (form.role === 'teacher' && form.teacher_type) {
        payload.teacher_type = form.teacher_type
      }
      if (form.grade && form.grade.trim()) {
        payload.grade = form.grade.trim()
      }
      await userStore.register(payload)
      router.push('/')
    }
  } catch (e) {
    const detail = e.response?.data?.detail
    if (Array.isArray(detail)) {
      error.value = detail.map(d => d.msg || d).join(', ')
    } else if (typeof detail === 'string') {
      error.value = detail
    } else {
      error.value = 'Something went wrong. Please try again.'
    }
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.error-msg {
  color: var(--danger, #ef4444);
  font-size: 0.85rem;
  margin-bottom: 1rem;
  padding: 0.5rem 0.75rem;
  background: #ef444415;
  border-radius: 6px;
  border: 1px solid #ef444430;
}
.success-msg {
  color: var(--success, #22c55e);
  font-size: 0.85rem;
  margin-bottom: 1rem;
  padding: 0.5rem 0.75rem;
  background: #22c55e15;
  border-radius: 6px;
  border: 1px solid #22c55e30;
}
</style>
