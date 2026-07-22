import { createRouter, createWebHistory } from 'vue-router'
import { useUserStore } from '../stores/user'

const routes = [
  { path: '/login', name: 'Login', component: () => import('../views/Login.vue') },
  {
    path: '/',
    component: () => import('../views/Layout.vue'),
    meta: { requiresAuth: true },
    children: [
      { path: '', name: 'Dashboard', component: () => import('../views/Dashboard.vue') },
      { path: 'timeline', name: 'Timeline', component: () => import('../views/Timeline.vue') },
      { path: 'schedule', name: 'Schedule', component: () => import('../views/Schedule.vue'), meta: { roles: ['teacher', 'admin'] } },
      { path: 'submit', name: 'SubmitContent', component: () => import('../views/SubmitContent.vue') },
      { path: 'review', name: 'ReviewContent', component: () => import('../views/ReviewContent.vue'), meta: { roles: ['teacher', 'admin'] } },
      { path: 'library', name: 'ContentLibrary', component: () => import('../views/ContentLibrary.vue') },
      { path: 'analytics', name: 'Analytics', component: () => import('../views/Analytics.vue') },
      { path: 'display/:assemblyId', name: 'Display', component: () => import('../views/Display.vue') },
    ],
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

router.beforeEach((to) => {
  const userStore = useUserStore()
  if (to.meta.requiresAuth && !userStore.token) {
    return { name: 'Login' }
  }
  if (to.meta.roles && !to.meta.roles.includes(userStore.user?.role)) {
    return { name: 'Dashboard' }
  }
})

export default router
