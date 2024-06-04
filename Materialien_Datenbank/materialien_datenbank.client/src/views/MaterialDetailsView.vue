<template>
  <div class="details-container">
    <header>
      <h1>Material Details</h1>
    </header>
    <div class="material-info" v-if="material">
      <h2>{{ material.name }}</h2>
    </div>
    <div class="metrics" v-if="material">
      <div class="metric" v-for="(value, key) in metrics" :key="key">
        <label>{{ key }}</label>
        <span>{{ value }}</span>
      </div>
      <div class="metric" v-for="(value, key) in lciaValues" :key="key">
        <label>{{ key }}</label>
        <span>{{ value }}</span>
      </div>
    </div>
    <div class="buttons" v-if="material">
      <button @click="exportData">Export</button>
      <button @click="compareData">Compare</button>
      <button @click="goToHomepage">To the homepage</button>
    </div>
    <div v-else>
      <p>Loading...</p>
    </div>
  </div>
</template>

<script>
export default {
  name: 'MaterialDetailsView',
  data() {
    return {
      material: null,
      materials: [
        { id: 1, name: 'Holz' },
        { id: 2, name: 'Metall' },
        { id: 3, name: 'Kunststoff' }
      ],
      metrics: {
        'Greenhouse gas emissions': '10-20 kg CO2-Äquivalent',
        'Energy consumption': '150-200 kWh',
        'Air pollution': '0.5-2 kg sulphur dioxide equivalent',
        'Water consumption': '5-20 cubicmeters',
        'Resources': '100-200 kg Erz'
      },
      lciaValues: {
        'Elementary flows/Emission to air/low population density': 289.221513,
        'Elementary flows/Emission to air/unspecified': 176.222100,
        'Elementary flows/Emission to water/fresh water': 8.378054,
        'Elementary flows/Emission to soil/unspecified': 3.646779,
        'Elementary flows/Emission to air/high population density': 1.607696,
        'Elementary flows/Emission to water/ocean': 1.336596,
        'Materials production/Inorganic chemicals': 1.000000,
        'Elementary flows/Emission to water/unspecified': 0.697861,
        'Elementary flows/Emission to water/ground water': 0.185978,
        'Elementary flows/Emission to water/fresh water': 0.121516,
        'Wastes/Mining waste': 0.013841,
        'Wastes/Production residues': 0.001843,
        'Wastes/Construction waste': 0.000966,
        'Elementary flows/Emission to soil/agricultural': 0.000215
      }
    };
  },
  created() {
    const materialId = this.$route.query.materialId;
    this.loadMaterialDetails(materialId);
  },
  methods: {
    loadMaterialDetails(materialId) {
      this.material = this.materials.find(material => material.id === parseInt(materialId));
    },
    exportData() {
      // Export logic
      alert('Exporting data...');
    },
    compareData() {
      // Compare logic
      alert('Comparing data...');
    },
    goToHomepage() {
      this.$router.push('/');
    }
  }
};
</script>

<style scoped>
.details-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 40px 20px;
  background-color: #ffffff;
  font-family: 'Roboto', sans-serif;
  min-height: 100vh;
  box-sizing: border-box;
  transition: background-color 0.3s;
}

.details-container:hover {
  background-color: #f9f9f9;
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

.material-info h2 {
  font-size: 2rem;
  margin: 10px 0;
  color: #283593;
}

.metrics {
  width: 100%;
  max-width: 800px;
  margin: 20px 0;
}

.metric {
  display: flex;
  justify-content: space-between;
  padding: 10px;
  border-bottom: 1px solid #ddd;
  transition: background-color 0.3s;
}

.metric:hover {
  background-color: #e0e0e0;
}

.metric label {
  font-weight: bold;
}

.metric span {
  color: #555;
}

.buttons {
  display: flex;
  gap: 10px;
  margin-top: 20px;
}

button {
  padding: 10px 20px;
  font-size: 1rem;
  background-color: #283593;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.3s, transform 0.3s;
}

button:hover {
  background-color: #3f51b5;
  transform: scale(1.05);
}
</style>
