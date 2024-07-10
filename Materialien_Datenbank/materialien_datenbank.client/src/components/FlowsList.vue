<template>
  <div class="container">
    <header>
      <h1>Flows</h1>
    </header>
    <section class="search-section">
      <input v-model="searchQuery" type="text" class="search-bar" placeholder="Search flows..." @input="filterFlows" list="flow-names" />
      <datalist id="flow-names">
        <option v-for="flow in flows" :key="flow.FLOW_uuid" :value="flow.FLOW_name" />
      </datalist>
    </section>
    <main>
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
          <input type="number" v-model.number="gotoPageNumber" @keyup.enter="goToPage" min="1" :max="totalPages" placeholder="Page #"/>
          <button @click="nextPage" :disabled="currentPage === totalPages">Next</button>
        </div>
      </div>
    </main>
    <footer class="footer">
      <p>© 2024 HTW TEAM 12</p>
    </footer>
    <FlowDetailModal v-if="selectedFlow" :flow="selectedFlow" @close="selectedFlow = null" />
  </div>
</template>

<script>
import { ref, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import apiService from '../api/apiService';
import FlowDetailModal from './FlowDetailModal.vue';

export default {
  name: 'FlowsList',
  components: {
    FlowDetailModal,
  },
  setup() {
    const flows = ref([]);
    const searchQuery = ref('');
    const loading = ref(false);
    const error = ref(null);
    const currentPage = ref(1);
    const pageSize = 10;
    const selectedFlow = ref(null);
    const gotoPageNumber = ref(null);
    const router = useRouter();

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
        error.value = 'Fehler beim Laden der Flows';
      } finally {
        loading.value = false;
      }
    };

    const isNormalName = (name) => {
      return /^[a-zA-Z]/.test(name);
    };

    const filteredFlows = computed(() => {
      const query = searchQuery.value.toLowerCase();
      const normalFlows = flows.value.filter(flow => isNormalName(flow.FLOW_name));
      normalFlows.sort((a, b) => a.FLOW_name.localeCompare(b.FLOW_name));
      const startsWithQuery = normalFlows.filter(flow => flow.FLOW_name.toLowerCase().startsWith(query));
      const containsQuery = normalFlows.filter(flow =>
        !flow.FLOW_name.toLowerCase().startsWith(query) && flow.FLOW_name.toLowerCase().includes(query)
      );
      return [...new Set([...startsWithQuery, ...containsQuery])];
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
        selectedFlow.value = response.data;
      } catch (err) {
        error.value = 'Fehler beim Laden der Flow-Details';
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
        alert(`Please enter a page number between 1 and ${totalPages.value}`);
      }
    };

    onMounted(fetchFlows);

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
      selectedFlow,
      gotoPageNumber,
      goToPage,
    };
  },
};
</script>

<style scoped>
.container {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 40px 20px;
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

main {
  width: 100%;
  max-width: 1200px;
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
</style>
