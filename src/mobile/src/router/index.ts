import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'Splash', component: () => import('../views/SplashScreen.vue') },
    { path: '/login', name: 'Login', component: () => import('../views/Login.vue') },
    { path: '/register', name: 'Register', component: () => import('../views/Register.vue') },
    { path: '/forgot-password', name: 'ForgotPassword', component: () => import('../views/ForgotPassword.vue') },
    { path: '/home', name: 'Home', component: () => import('../views/Home.vue') },
    { path: '/prediction-result', name: 'PredictionResult', component: () => import('../views/PredictionResult.vue') },
    { path: '/history', name: 'History', component: () => import('../views/History.vue') },
    { path: '/profile', name: 'Profile', component: () => import('../views/Profile.vue') },
    { path: '/settings', name: 'Settings', component: () => import('../views/Settings.vue') },
  ]
})

router.beforeEach((to, _from, next) => {
  const token = localStorage.getItem('token')
  const publicPages = ['/', '/login', '/register', '/forgot-password']
  if (!token && !publicPages.includes(to.path)) {
    next('/login')
  } else {
    next()
  }
})

export default router
