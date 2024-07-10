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
    return axios.get(`http://localhost:5298/api/LciaMethodsCf/ByFlow/${flowUuid}`);
  },
  getLciaMethod(id) {
    return axios.get(`http://localhost:5298/api/LciaMethods/${id}`);
  },
  exportFlowData(id, format) {
    return axios.get(`http://localhost:5298/api/export/${id}`, {
      params: { format },
      responseType: 'blob'
    });
  },
};

export default apiService;
