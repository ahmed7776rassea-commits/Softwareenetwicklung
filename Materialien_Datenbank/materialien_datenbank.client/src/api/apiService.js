import axios from 'axios';

const apiService = {
  getFlows() {
    return axios.get('/api/flows');
  },
  getFlow(id) {
    return axios.get(`/api/flows/${id}`);
  }
};

export default apiService;
