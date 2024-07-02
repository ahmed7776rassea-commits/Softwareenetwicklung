<template>
  <div class="container">
    <header>
      <h1>LCIA Werte</h1>
    </header>
    <main class="content">
      <div class="left-section">
        <div class="flow-details" v-if="flow">
          <h2>Flow Details</h2>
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
      <div class="right-section">
        <div class="lcia-methods" v-if="lciaMethodsCf.length">
          <h2>LCIA Methods</h2>
          <table class="materials-table">
            <thead>
              <tr>
                <th>Name</th>
                <th>CF</th>
                <th>Location</th>
                <th>Derivation</th>
                <th>Direction</th>
                <th>Class 0</th>
                <th>Class 1</th>
                <th>Class 2</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="method in lciaMethodsCf" :key="method.LCIAMethod_uuid_EF31">
                <td>{{ method.LCIAMethod_name || method.LCIAMethod_uuid_EF31 }}</td>
                <td>{{ method.CF_EF31 }}</td>
                <td>{{ method.LCIAMethod_location }}</td>
                <td>{{ method.LCIAMethod_derivation }}</td>
                <td>{{ method.LCIAMethod_direction }}</td>
                <td>{{ method.FLOW_class0 }}</td>
                <td>{{ method.FLOW_class1 }}</td>
                <td>{{ method.FLOW_class2 }}</td>
              </tr>
            </tbody>
          </table>
        </div>
        <div v-else class="no-results">
          <h2>No LCIA Methods found</h2>
        </div>
      </div>
    </main>
    <footer>
      <button @click="goHome">Homepage</button>
      <button @click="compare">Compare</button>
      <button @click="exportData">Export</button>
    </footer>
  </div>
</template>

<script>
import { ref, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import apiService from '../api/apiService';

export default {
  name: 'LciaWerte',
  setup() {
    const route = useRoute();
    const router = useRouter();
    const flow = ref(null);
    const lciaMethodsCf = ref([]);

    onMounted(async () => {
      const flowUuid = route.params.flowUuid;
      console.log(`Fetching data for flowUuid: ${flowUuid}`);

      try {
        const flowResponse = await apiService.getFlow(flowUuid);
        flow.value = flowResponse.data;

        const lciaMethodsCfResponse = await apiService.getLciaMethodsCf(flowUuid);
        lciaMethodsCf.value = lciaMethodsCfResponse.data;

        // Fetch LCIAMethod names if methods are available
        if (lciaMethodsCf.value.length > 0) {
          for (let method of lciaMethodsCf.value) {
            const lciaMethodResponse = await apiService.getLciaMethod(method.LCIAMethod_uuid_EF31);
            method.LCIAMethod_name = lciaMethodResponse.data.LCIAMethod_name;
          }
        }
      } catch (error) {
        console.error('Error fetching data:', error);
      }
    });

    const goHome = () => {
      router.push('/');
    };

    const compare = () => {
      alert('Compare functionality to be implemented.');
    };

    const exportData = () => {
      alert('Export functionality to be implemented.');
    };

    return {
      flow,
      lciaMethodsCf,
      goHome,
      compare,
      exportData,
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

main {
  display: flex;
  width: 100%;
  max-width: 1200px;
}

.left-section {
  flex: 1;
  margin-right: 20px;
}

.right-section {
  flex: 2;
}

.flow-details {
  padding: 20px;
  border: 1px solid #ccc;
  border-radius: 8px;
}

.flow-details h2 {
  margin-top: 0;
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

.no-results h2 {
  font-size: 1.2rem;
  color: #666;
}

.loading-indicator {
  text-align: center;
  font-size: 1.2rem;
  color: #666;
}

footer {
  display: flex;
  justify-content: center;
  gap: 15px;
  margin-top: 20px;
}

button {
  padding: 10px 20px;
  background-color: #283593;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

button:hover {
  background-color: #1a237e;
}
</style>
