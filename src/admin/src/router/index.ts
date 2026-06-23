import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'Login',
      component: () => import('../views/login/Login.vue'),
      meta: { requiresAuth: false }
    },
    {
      path: '/',
      component: () => import('../layouts/MainLayout.vue'),
      meta: { requiresAuth: true },
      redirect: '/dashboard',
      children: [
        { path: 'dashboard', name: 'Dashboard', component: () => import('../views/dashboard/Dashboard.vue') },
        { path: 'lottery', name: 'LotteryData', component: () => import('../views/lottery/LotteryDataList.vue') },
        { path: 'users', name: 'UserManagement', component: () => import('../views/users/UserManagement.vue') },
        { path: 'predictions', name: 'Predictions', component: () => import('../views/predictions/PredictionOverview.vue') },
        { path: 'versions', name: 'Versions', component: () => import('../views/versions/VersionManagement.vue') },
        { path: 'configs', name: 'Configs', component: () => import('../views/configs/SystemConfig.vue') },
        { path: 'logs', name: 'Logs', component: () => import('../views/logs/OperationLogs.vue') },
      ]
    },
  ]
})

router.beforeEach((to, _from, next) => {
  const token = localStorage.getItem('admin_token')
  if (to.meta.requiresAuth && !token) {
    next('/login')
  } else if (to.path === '/login' && token) {
    next('/dashboard')
  } else {
    next()
  }
})

export default router
