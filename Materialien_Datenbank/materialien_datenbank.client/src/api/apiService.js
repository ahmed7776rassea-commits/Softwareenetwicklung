import axios from 'axios';

const apiService = {
  getFlows() {
    return axios.get('http://localhost:5298/api/flows');
  },
  getFlow(id) {
    return axios.get(`http://localhost:5298/api/flows/${id}`);
  },
  createFlow(flow) {
    return axios.post('http://localhost:5298/api/flows', flow);
  },
  getLciaMethodsCf(flowUuid) {
    return axios.get(`http://localhost:5298/api/LciaMethodsCf/${flowUuid}`);
  },
  getLciaMethod(id) {
    return axios.get(`http://localhost:5298/api/LciaMethods/${id}`);
  },
};

export default apiService;
