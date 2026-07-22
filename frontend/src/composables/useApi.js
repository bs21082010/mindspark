import axios from 'axios'

const api = axios.create({
  baseURL: '',
  headers: { 'Content-Type': 'application/json' },
})

api.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem('af_token')
      localStorage.removeItem('af_user')
      window.location.href = '/login'
    }
    return Promise.reject(err)
  }
)

export default api
