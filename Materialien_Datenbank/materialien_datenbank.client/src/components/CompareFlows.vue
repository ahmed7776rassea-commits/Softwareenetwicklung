<template>
  <div class="compare-container">
    <header>
      <h1>Compare Flows</h1>
    </header>
    <div class="vs-container">
      <div class="vs">VS</div>
    </div>
    <div class="comparison">
      <div class="panel">
        <div class="flow-details" v-if="selectedFlowLeft">
          <h2 :style="{ color: leftFlowColor }">{{ selectedFlowLeft.floW_name }}</h2>
          <div class="flow-grid">
            <p><strong>CAS Number:</strong> {{ selectedFlowLeft.floW_casnumber || 'Not available' }}</p>
            <p><strong>EC Number:</strong> {{ selectedFlowLeft.floW_ecnumber || 'Not available' }}</p>
            <p><strong>Category 0:</strong> {{ selectedFlowLeft.floW_class0 || 'Not available' }}</p>
            <p><strong>Category 1:</strong> {{ selectedFlowLeft.floW_class1 || 'Not available' }}</p>
            <p><strong>Category 2:</strong> {{ selectedFlowLeft.floW_class2 || 'Not available' }}</p>
            <p><strong>Property:</strong> {{ selectedFlowLeft.floW_property || 'Not available' }}</p>
            <p><strong>Property Unit:</strong> {{ selectedFlowLeft.floW_propertyUnit || 'Not available' }}</p>
            <p><strong>Version:</strong> {{ selectedFlowLeft.floW_version || 'Not available' }}</p>
          </div>
          <h2>LCIA Methods</h2>
          <table class="methods-table">
            <thead>
              <tr>
                <th>LCIA Method Name</th>
                <th>CF</th>
                <th>Location</th>
                <th>Derivation</th>
                <th>Direction</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="method in lciaMethodsLeft" :key="method.lciaMethod_uuid_EF31">
                <td @click="showModal(method.lciaMethod_uuid_EF31)" class="clickable">{{ method.lciaMethod_name }}</td>
                <td>{{ method.cF_EF31 }}</td>
                <td>{{ method.lciaMethod_location }}</td>
                <td>{{ method.lciaMethod_derivation }}</td>
                <td>{{ method.lciaMethod_direction }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
      <div class="panel fixed-panel">
        <div class="flow-selector" v-if="!selectedFlowRight">
          <div class="search-section">
            <input v-model="searchQuery" type="text" class="search-bar" placeholder="Search flows..."
              @input="filterFlows" list="flow-names" />
            <datalist id="flow-names">
              <option v-for="flow in filteredFlows" :key="flow.FLOW_uuid" :value="flow.FLOW_name" />
            </datalist>
          </div>
          <div v-if="loading" class="loading-indicator">
            <p>Loading...</p>
          </div>
          <div v-else>
            <table v-if="paginatedFlows.length" class="materials-table">
              <thead>
                <tr>
                  <th>Flow Name</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="flow in paginatedFlows" :key="flow.FLOW_uuid" @click="loadFlowDetails(flow.FLOW_uuid)">
                  <td class="material-name">{{ flow.FLOW_name }}</td>
                </tr>
              </tbody>
            </table>
            <div v-else class="no-results">
              <p>No flows found.</p>
              <button @click="navigateToAddNewFlow">Add New Flow</button>
            </div>
            <div class="pagination" v-if="totalPages > 1">
              <button @click="prevPage" :disabled="currentPage === 1">Previous</button>
              <span>Page {{ currentPage }} of {{ totalPages }}</span>
              <input type="number" v-model.number="gotoPageNumber" @keyup.enter="goToPage" min="1" :max="totalPages"
                placeholder="Page #" />
              <button @click="nextPage" :disabled="currentPage === totalPages">Next</button>
            </div>
          </div>
        </div>
        <div class="flow-details" v-if="selectedFlowRight">
          <h2 :style="{ color: rightFlowColor }">{{ selectedFlowRight.floW_name }}</h2>
          <div class="flow-grid">
            <p><strong>CAS Number:</strong> {{ selectedFlowRight.floW_casnumber || 'Not available' }}</p>
            <p><strong>EC Number:</strong> {{ selectedFlowRight.floW_ecnumber || 'Not available' }}</p>
            <p><strong>Category 0:</strong> {{ selectedFlowRight.floW_class0 || 'Not available' }}</p>
            <p><strong>Category 1:</strong> {{ selectedFlowRight.floW_class1 || 'Not available' }}</p>
            <p><strong>Category 2:</strong> {{ selectedFlowRight.floW_class2 || 'Not available' }}</p>
            <p><strong>Property:</strong> {{ selectedFlowRight.floW_property || 'Not available' }}</p>
            <p><strong>Property Unit:</strong> {{ selectedFlowRight.floW_propertyUnit || 'Not available' }}</p>
            <p><strong>Version:</strong> {{ selectedFlowRight.floW_version || 'Not available' }}</p>
          </div>
          <h2>LCIA Methods</h2>
          <table class="methods-table">
            <thead>
              <tr>
                <th>LCIA Method Name</th>
                <th>CF</th>
                <th>Location</th>
                <th>Derivation</th>
                <th>Direction</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="method in lciaMethodsRight" :key="method.lciaMethod_uuid_EF31">
                <td @click="showModal(method.lciaMethod_uuid_EF31)" class="clickable">{{ method.lciaMethod_name }}</td>
                <td>{{ method.cF_EF31 }}</td>
                <td>{{ method.lciaMethod_location }}</td>
                <td>{{ method.lciaMethod_derivation }}</td>
                <td>{{ method.lciaMethod_direction }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
    <ChartComponent :leftData="lciaMethodsLeft" :rightData="lciaMethodsRight" ref="chart" />
    <footer class="footer">
      <p>© 2024 HTW TEAM 12</p>
    </footer>
    <div class="action-buttons">
      <button @click="navigateToHomepage">Homepage</button>
      <button v-if="selectedFlowRight" @click="exportFlow">Export</button>
      <button v-if="selectedFlowRight" @click="compareWithAnotherFlow">Compare with another Flow</button>
    </div>
    <MethodsDetailsModal v-if="isModalVisible && selectedLciaMethod" :isVisible="isModalVisible"
      :lciaMethod="selectedLciaMethod" @close="closeModal" />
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
import { ref, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import apiService from '../api/apiService';
import ChartComponent from './ChartComponent.vue';
import MethodsDetailsModal from './MethodsDetailsModal.vue';

export default {
  name: 'CompareFlows',
  components: { ChartComponent, MethodsDetailsModal },
  setup() {
    const flows = ref([]);
    const searchQuery = ref('');
    const loading = ref(false);
    const error = ref(null);
    const currentPage = ref(1);
    const pageSize = 10;
    const selectedFlowLeft = ref(null);
    const selectedFlowRight = ref(null);
    const lciaMethodsLeft = ref([]);
    const lciaMethodsRight = ref([]);
    const gotoPageNumber = ref(null);
    const router = useRouter();
    const isExportModalVisible = ref(false);
    const isModalVisible = ref(false);
    const selectedLciaMethod = ref(null);

    // Define the colors for the left and right flows
    const leftFlowColor = '#283593';  // Blue
    const rightFlowColor = '#FF5733'; // Orange

    const fetchFlows = async () => {
      loading.value = true;
      try {
        const response = await apiService.getFlows();
        flows.value = response.data.map(flow => ({
          FLOW_uuid: flow.floW_uuid,
          FLOW_name: flow.floW_name,
          FLOW_casnumber: flow.FLOW_casnumber,
          FLOW_ecnumber: flow.FLOW_ecnumber,
          FLOW_class0: flow.FLOW_class0,
          FLOW_class1: flow.FLOW_class1,
          FLOW_class2: flow.FLOW_class2,
          FLOW_property: flow.FLOW_property,
          FLOW_propertyUnit: flow.FLOW_propertyUnit,
          FLOW_version: flow.FLOW_version,
        }));
      } catch (err) {
        error.value = 'Error loading flows';
      } finally {
        loading.value = false;
      }
    };

    const filteredFlows = computed(() => {
      const query = searchQuery.value.toLowerCase();
      return flows.value.filter(flow => flow.FLOW_name.toLowerCase().startsWith(query));
    });

    const paginatedFlows = computed(() => {
      const start = (currentPage.value - 1) * pageSize;
      const end = start + pageSize;
      return filteredFlows.value.slice(start, end);
    });

    const totalPages = computed(() => {
      return Math.ceil(filteredFlows.value.length / pageSize);
    });

    const filterFlows = () => {
      currentPage.value = 1;
    };

    const nextPage = () => {
      if (currentPage.value < totalPages.value) {
        currentPage.value++;
      }
    };

    const prevPage = () => {
      if (currentPage.value > 1) {
        currentPage.value--;
      }
    };

    const loadFlowDetails = async (uuid) => {
      try {
        loading.value = true;
        const response = await apiService.getFlow(uuid);
        selectedFlowRight.value = response.data;
        const lciaMethodsResponse = await apiService.getLciaMethodsCf(uuid);
        lciaMethodsRight.value = lciaMethodsResponse.data;
      } catch (err) {
        error.value = 'Error loading flow details';
      } finally {
        loading.value = false;
      }
    };

    const navigateToAddNewFlow = () => {
      router.push({ name: 'AddNewFlow' });
    };

    const goToPage = () => {
      if (gotoPageNumber.value >= 1 && gotoPageNumber.value <= totalPages.value) {
        currentPage.value = gotoPageNumber.value;
      } else {
        alert(`Please enter a page between 1 and ${totalPages.value}`);
      }
    };

    const navigateToHomepage = () => {
      router.push({ name: 'FlowsList' });
    };

    const compareWithAnotherFlow = () => {
      selectedFlowRight.value = null;
      lciaMethodsRight.value = [];
    };

    const exportFlow = () => {
      isExportModalVisible.value = true;
    };

    const closeExportModal = () => {
      isExportModalVisible.value = false;
    };

    const exportPDF = async () => {
      try {
        const response = await apiService.exportCompareFlowData(selectedFlowLeft.value.floW_uuid, selectedFlowRight.value.floW_uuid, 'pdf');
        const blob = new Blob([response.data], { type: 'application/pdf' });
        const link = document.createElement('a');
        link.href = window.URL.createObjectURL(blob);
        link.download = 'comparison.pdf';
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
        const response = await apiService.exportCompareFlowData(selectedFlowLeft.value.floW_uuid, selectedFlowRight.value.floW_uuid, 'csv');
        const blob = new Blob([response.data], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        link.href = window.URL.createObjectURL(blob);
        link.download = 'comparison.csv';
        link.click();
      } catch (err) {
        console.error('Error exporting CSV:', err);
        error.value = err;
      } finally {
        closeExportModal();
      }
    };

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

    onMounted(async () => {
      const flowUuid = router.currentRoute.value.params.flowUuid;
      if (flowUuid) {
        const flowResponse = await apiService.getFlow(flowUuid);
        selectedFlowLeft.value = flowResponse.data;

        const lciaMethodsResponse = await apiService.getLciaMethodsCf(flowUuid);
        lciaMethodsLeft.value = lciaMethodsResponse.data;
      }

      fetchFlows();
    });

    return {
      flows,
      searchQuery,
      loading,
      error,
      currentPage,
      pageSize,
      filteredFlows,
      paginatedFlows,
      totalPages,
      filterFlows,
      nextPage,
      prevPage,
      loadFlowDetails,
      navigateToAddNewFlow,
      selectedFlowLeft,
      selectedFlowRight,
      lciaMethodsLeft,
      lciaMethodsRight,
      gotoPageNumber,
      goToPage,
      navigateToHomepage,
      compareWithAnotherFlow,
      exportFlow,
      isExportModalVisible,
      closeExportModal,
      exportPDF,
      exportCSV,
      leftFlowColor,
      rightFlowColor,
      isModalVisible,
      selectedLciaMethod,
      showModal,
      closeModal
    };
  },
};
</script>

<style scoped>
.compare-container {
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

.vs-container {
  display: flex;
  justify-content: center;
  align-items: center;
  width: 100%;
  margin-bottom: 20px;
}

.vs {
  font-size: 2rem;
  font-weight: bold;
  color: #283593;
}

.comparison {
  display: flex;
  justify-content: space-between;
  width: 100%;
  max-width: 1200px;
}

.panel {
  width: 45%;
}

.fixed-panel {
  position: sticky;
  top: 0;
}

.flow-details {
  padding: 15px;
  border: 1px solid #ccc;
  border-radius: 8px;
  background-color: white;
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
}

.flow-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 10px;
}

.methods-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

.methods-table th,
.methods-table td {
  padding: 10px;
  text-align: left;
  border-bottom: 1px solid #ddd;
}

.methods-table th {
  background-color: #f5f5f5;
}

.methods-table td.clickable {
  cursor: pointer;
  text-decoration: none;
}

.methods-table td.clickable:hover {
  text-decoration: underline;
}

.search-section {
  display: flex;
  justify-content: center;
  align-items: center;
  width: 100%;
  max-width: 800px;
  margin-bottom: 20px;
}

.search-bar {
  flex: 1;
  padding: 12px;
  font-size: 1rem;
  border: 2px solid #283593;
  border-radius: 4px;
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

.materials-table td.material-name {
  word-break: break-word;
  white-space: normal;
  cursor: pointer;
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

.loading-indicator {
  text-align: center;
  font-size: 1.2rem;
  color: #666;
}

.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  margin-top: 20px;
}

.pagination button {
  padding: 5px 10px;
  margin: 0 5px;
  font-size: 1rem;
  color: white;
  background-color: #283593;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.pagination button:disabled {
  background-color: #aaa;
  cursor: not-allowed;
}

.pagination span {
  margin: 0 10px;
}

.pagination input {
  width: 50px;
  margin-left: 10px;
  padding: 5px;
  font-size: 1rem;
  text-align: center;
}

.footer {
  margin-top: 20px;
  font-size: 0.9em;
  color: #777;
}

.action-buttons {
  position: fixed;
  bottom: 20px;
  right: 20px;
  display: flex;
  flex-direction: column;
}

.action-buttons button {
  padding: 5px 10px;
  font-size: 0.8rem;
  color: white;
  background-color: #283593;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  margin-bottom: 5px;
}

.action-buttons button:hover {
  background-color: #1a237e;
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
</style>
