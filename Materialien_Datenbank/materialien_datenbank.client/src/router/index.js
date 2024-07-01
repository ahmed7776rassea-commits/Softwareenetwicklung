import { createRouter, createWebHistory } from 'vue-router';
import FlowsList from '../components/FlowsList.vue';
import AddNewFlow from '../components/AddNewFlow.vue';

const routes = [
  {
    path: '/',
    name: 'FlowsList',
    component: FlowsList
  },
  {
    path: '/add-new-flow',
    name: 'AddNewFlow',
    component: AddNewFlow
  }
];

const router = createRouter({
  history: createWebHistory(process.env.BASE_URL),
  routes
});

export default router;
