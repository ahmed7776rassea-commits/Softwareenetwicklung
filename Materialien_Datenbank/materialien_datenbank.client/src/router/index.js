import { createRouter, createWebHistory } from 'vue-router';
import MaterialDatenbankView from '@/views/MaterialDatenbankView.vue';
import MaterialDetailsView from '@/views/MaterialDetailsView.vue';

const routes = [
  {
    path: '/',
    name: 'MaterialDatenbank',
    component: MaterialDatenbankView
  },
  {
    path: '/material-details',
    name: 'MaterialDetails',
    component: MaterialDetailsView
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

export default router;
