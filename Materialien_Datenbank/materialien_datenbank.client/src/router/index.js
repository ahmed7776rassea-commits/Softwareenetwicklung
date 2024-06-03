import { createRouter, createWebHistory } from 'vue-router';
import MaterialDatenbankView from '@/views/MaterialDatenbankView.vue';
import HelloView from '@/views/HelloView.vue';

const routes = [
  {
    path: '/',
    name: 'MaterialDatenbank',
    component: MaterialDatenbankView
  },
  {
    path: '/hello',
    name: 'Hello',
    component: HelloView
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

export default router;
