import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '../composables/useApi'

export const useUserStore = defineStore('user', () => {
  const token = ref(localStorage.getItem('af_token') || '')
  const user = ref(JSON.parse(localStorage.getItem('af_user') || 'null'))

  const isLoggedIn = computed(() => !!token.value)
  const isTeacher = computed(() => ['teacher', 'admin'].includes(user.value?.role))

  function setAuth(accessToken, userData) {
    token.value = accessToken
    user.value = userData
    localStorage.setItem('af_token', accessToken)
    localStorage.setItem('af_user', JSON.stringify(userData))
    api.defaults.headers.common['Authorization'] = `Bearer ${accessToken}`
  }

  async function login(username, password) {
    const { data } = await api.post('/auth/login', { username, password })
    setAuth(data.access_token, data.user)
  }

  async function register(form) {
    const { data } = await api.post('/auth/register', form)
    setAuth(data.access_token, data.user)
  }

  function logout() {
    token.value = ''
    user.value = null
    localStorage.removeItem('af_token')
    localStorage.removeItem('af_user')
    delete api.defaults.headers.common['Authorization']
  }

  if (token.value) {
    api.defaults.headers.common['Authorization'] = `Bearer ${token.value}`
  }

  return { token, user, isLoggedIn, isTeacher, login, register, logout }
})
