<template>
  <div class="container">
    <header>
      <h1>LCIA Werte</h1>
    </header>
    <main class="content">
      <div class="top-section">
        <div class="flow-details" v-if="flow">
          <h2>Flow Details</h2>
          <div class="flow-grid">
            <p><strong>Name:</strong> {{ flow.floW_name }}</p>
            <p><strong>CAS Number:</strong> {{ flow.floW_casnumber || 'Not available' }}</p>
            <p><strong>EC Number:</strong> {{ flow.floW_ecnumber || 'Not available' }}</p>
            <p><strong>Category 0:</strong> {{ flow.floW_class0 || 'Not available' }}</p>
            <p><strong>Category 1:</strong> {{ flow.floW_class1 || 'Not available' }}</p>
            <p><strong>Category 2:</strong> {{ flow.floW_class2 || 'Not available' }}</p>
            <p><strong>Property:</strong> {{ flow.floW_property || 'Not available' }}</p>
            <p><strong>Property Unit:</strong> {{ flow.floW_propertyUnit || 'Not available' }}</p>
            <p><strong>Version:</strong> {{ flow.floW_version || 'Not available' }}</p>
          </div>
        </div>
      </div>
      <div class="bottom-section">
        <div class="lcia-methods" v-if="lciaMethodsCf.length">
          <h2>LCIA Methods</h2>
          <table class="materials-table">
            <thead>
              <tr>
                <th>LCIA Method Name</th>
                <th>CF</th>
                <th>Location</th>
                <th>Derivation</th>
                <th>Direction</th>
                <th>Category 0</th>
                <th>Category 1</th>
                <th>Category 2</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="method in lciaMethodsCf" :key="method.lciaMethod_uuid_EF31">
                <td @click="showModal(method.lciaMethod_uuid_EF31)" class="clickable">{{ method.lciaMethod_name }}</td>
                <td>{{ method.cF_EF31 }}</td>
                <td>{{ method.lciaMethod_location }}</td>
                <td>{{ method.lciaMethod_derivation }}</td>
                <td>{{ method.lciaMethod_direction }}</td>
                <td>{{ method.floW_class0 }}</td>
                <td>{{ method.floW_class1 }}</td>
                <td>{{ method.floW_class2 }}</td>
              </tr>
            </tbody>
          </table>
          <ChartComponent :leftData="lciaMethodsCf" :rightData="[]" />
        </div>
        <div v-else class="no-results">
          <h2>No LCIA Methods found</h2>
        </div>
      </div>
    </main>
    <footer class="footer">
      <div class="button-container">
        <button @click="goHome" class="footer-button">Homepage</button>
        <button @click="compare" class="footer-button">Compare</button>
        <button @click="showExportOptions" class="footer-button">Export</button>
      </div>
    </footer>
    <MethodsDetailsModal v-if="isModalVisible && selectedLciaMethod" :isVisible="isModalVisible" :lciaMethod="selectedLciaMethod" @close="closeModal" />
    <div v-if="error" class="error-message">
      <p>{{ error.message }}</p>
    </div>
    <div v-if="isExportModalVisible" class="modal">
      <div class="modal-content">
        <span class="close" @click="closeExportModal">&times;</span>
        <h2 class="modal-title">Export</h2>
        <p>Select export format:</p>
        <div class="button-group">
          <button class="modal-button" @click="exportPDF">PDF</button>
          <button class="modal-button" @click="exportCSV">CSV</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import apiService from '../api/apiService';
import MethodsDetailsModal from './MethodsDetailsModal.vue';
import ChartComponent from './ChartComponent.vue';

export default {
  name: 'LciaWerte',
  components: { MethodsDetailsModal, ChartComponent },
  setup() {
    const route = useRoute();
    const router = useRouter();
    const flow = ref(null);
    const lciaMethodsCf = ref([]);
    const isModalVisible = ref(false);
    const selectedLciaMethod = ref(null);
    const error = ref(null);
    const isExportModalVisible = ref(false);

    onMounted(async () => {
      const flowUuid = route.params.flowUuid;
      console.log(`Fetching data for flowUuid: ${flowUuid}`);

      try {
        const flowResponse = await apiService.getFlow(flowUuid);
        flow.value = flowResponse.data;

        const lciaMethodsCfResponse = await apiService.getLciaMethodsCf(flowUuid);
        lciaMethodsCf.value = lciaMethodsCfResponse.data;
      } catch (err) {
        console.error('Error fetching data:', err);
        error.value = err;
      }
    });

    const showModal = async (id) => {
      try {
        const response = await apiService.getLciaMethod(id);
        selectedLciaMethod.value = response.data;
        isModalVisible.value = true;
      } catch (err) {
        console.error('Error fetching LCIA method:', err);
        error.value = err;
      }
    };

    const closeModal = () => {
      isModalVisible.value = false;
      selectedLciaMethod.value = null;
    };

    const goHome = () => {
      router.push('/');
    };

    const compare = () => {
      router.push({ name: 'CompareFlows', params: { flowUuid: flow.value.floW_uuid } });
    };

    const showExportOptions = () => {
      isExportModalVisible.value = true;
    };

    const closeExportModal = () => {
      isExportModalVisible.value = false;
    };

    const exportPDF = async () => {
      try {
        const response = await apiService.exportFlowData(flow.value.floW_uuid, 'pdf');
        const blob = new Blob([response.data], { type: 'application/pdf' });
        const link = document.createElement('a');
        link.href = window.URL.createObjectURL(blob);
        link.download = `${flow.value.floW_name}.pdf`;
        link.click();
      } catch (err) {
        console.error('Error exporting PDF:', err);
        error.value = err;
      } finally {
        closeExportModal();
      }
    };

    const exportCSV = async () => {
      try {
        const response = await apiService.exportFlowData(flow.value.floW_uuid, 'csv');
        const blob = new Blob([response.data], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        link.href = window.URL.createObjectURL(blob);
        link.download = `${flow.value.floW_name}.csv`;
        link.click();
      } catch (err) {
        console.error('Error exporting CSV:', err);
        error.value = err;
      } finally {
        closeExportModal();
      }
    };

    return {
      flow,
      lciaMethodsCf,
      isModalVisible,
      selectedLciaMethod,
      showModal,
      closeModal,
      goHome,
      compare,
      showExportOptions,
      closeExportModal,
      exportPDF,
      exportCSV,
      isExportModalVisible,
      error,
    };
  },
};
</script>

<style scoped>
.container {
    display: flex;
  flex-direction: column;
  align-items: center;
  padding: 20px 20px;
  font-family: 'Roboto', sans-serif;
  min-height: 100vh;
  box-sizing: border-box;
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  overflow: auto;
}

header {
  width: 100%;
  padding: 20px;
  background-color: #283593;
  color: white;
  text-align: center;
  border-radius: 8px;
  margin-bottom: 20px;
}

header h1 {
  margin: 0;
  font-size: 2.5rem;
}

main {
  width: 100%;
  max-width: 1200px;
}

.top-section {
  margin-bottom: 10px;
}

.bottom-section {
  margin-top: 10px;
}

.flow-details {
  padding: 15px;
  border: 1px solid #ccc;
  border-radius: 8px;
  background-color: white;
  box-shadow: 0 4px 8px rgba(0,0,0,0.1);
}

.flow-details h2 {
  margin-top: 0;
  color: #283593;
}

.flow-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 10px;
}

.materials-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

.materials-table th,
.materials-table td {
  padding: 10px;
  text-align: left;
  border-bottom: 1px solid #ddd;
}

.materials-table th {
  background-color: #f5f5f5;
}

.materials-table td.material-name,
.materials-table td.clickable {
  word-break: break-word;
  white-space: normal;
  cursor: pointer;
}

.materials-table td.clickable:hover {
  text-decoration: underline;
}

.materials-table tr:hover {
  background-color: #f9f9f9;
}

.no-results {
  text-align: center;
}

.no-results p {
  font-size: 1.2rem;
  color: #666;
}

.no-results button {
  padding: 10px 20px;
  font-size: 1rem;
  color: white;
  background-color: #283593;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.no-results button:hover {
  background-color: #1a237e;
}

.error-message {
  color: red;
  text-align: center;
  margin-top: 20px;
}

.footer {
  width: 100%;
  max-width: 1200px;
  margin-top: 20px;
  font-size: 0.9em;
  color: #777;
}

.footer .button-container {
  display: flex;
  flex-direction: column;
  position: fixed;
  bottom: 20px;
  right: 20px;
}

footer button {
  margin-bottom: 10px;
  padding: 10px 20px;
  background-color: #283593;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s;
}

footer button:hover {
  background-color: #1a237e;
}

.footer-button {
  margin-bottom: 10px;
}

.modal {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.7);
  display: flex;
  justify-content: center;
  align-items: center;
}

.modal-content {
  background-color: white;
  padding: 20px;
  border-radius: 12px;
  width: 80%;
  max-width: 300px;
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2);
  position: relative;
  font-family: Arial, sans-serif;
}

.close {
  position: absolute;
  top: 10px;
  right: 10px;
  font-size: 2rem;
  cursor: pointer;
  color: #aaa;
}

.modal-title {
  margin-top: 0;
  font-size: 1.5rem;
  color: #007bff;
  text-align: center;
}

.button-group {
  display: flex;
  justify-content: center;
  gap: 10px;
  margin-top: 20px;
}

.modal-button {
  padding: 10px 20px;
  font-size: 1rem;
  background-color: #007bff;
  color: white;
  border: none;
  border-radius: 5px;
  cursor: pointer;
  transition: background-color 0.3s ease;
  margin: 5px;
}

.modal-button:hover {
  background-color: #0056b3;
}

.close-button:hover {
  background-color: #999;
}

.error-message {
  color: red;
  text-align: center;
}
</style>
