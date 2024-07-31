import { createRouter, createWebHistory } from 'vue-router';
import FlowsList from '../components/FlowsList.vue';
import AddNewFlow from '../components/AddNewFlow.vue';
import LciaWerte from '../components/LciaWerte.vue';
import CompareFlows from '../components/CompareFlows.vue';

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
  },
  {
    path: '/lcia-werte/:flowUuid',
    name: 'LciaWerte',
    component: LciaWerte,
    props: true
  },
  {
    path: '/compare-flows/:flowUuid',
    name: 'CompareFlows',
    component: CompareFlows,
    props: true
  }
];

const router = createRouter({
  history: createWebHistory(process.env.BASE_URL),
  routes
});

export default router;
