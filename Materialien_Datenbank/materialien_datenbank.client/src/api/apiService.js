import axios from 'axios';

const apiService = {
  getFlows() {
    return axios.get('http://localhost:5298/api/flows');
  },
  getFlow(id) {
    return axios.get(`http://localhost:5298/api/flows/${id}`);
  },
  createFlow(flow) {
    return axios.post('http://localhost:5298/api/flows', flow, {
      headers: {
        'Content-Type': 'application/json'
      }
    });
  },
  getLciaMethods() {
    return axios.get('http://localhost:5298/api/LciaMethods');
  },
  getLciaMethodsCf(flowUuid) {
    return axios.get(`http://localhost:5298/api/LciaMethodsCf/ByFlow/${flowUuid}`);
  },
  getLciaMethod(id) {
    return axios.get(`http://localhost:5298/api/LciaMethods/${id}`);
  },
  createLciaMethodsCf(lciaMethodsCf) {
    return axios.post('http://localhost:5298/api/LciaMethodsCf', lciaMethodsCf, {
      headers: {
        'Content-Type': 'application/json'
      }
    });
  },
  exportFlowData(id, format) {
    return axios.get(`http://localhost:5298/api/export/${id}`, {
      params: { format },
      responseType: 'blob'
    });
  },
  exportCompareFlowData(leftId, rightId, format) {
    return axios.get(`http://localhost:5298/api/compareexport/${leftId}/${rightId}`, {
      params: { format },
      responseType: 'blob'
    });
  },
};

export default apiService;
