<template>
  <div class="container">
    <header>
      <h1>MaterialDatenbank</h1>
    </header>
    <div class="search-section">
      <input type="text" v-model="searchQuery" placeholder="Suche nach Materialien..." class="search-bar" />
    </div>
    <main>
      <section class="results" v-if="filteredMaterials.length">
        <h2>Suchergebnisse</h2>
        <table class="materials-table">
          <thead>
            <tr>
              <th>Name</th>
              <th>Beschreibung</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="material in filteredMaterials" :key="material.id" @click="goToHello(material.id)">
              <td>{{ material.name }}</td>
              <td>{{ material.description }}</td>
            </tr>
          </tbody>
        </table>
      </section>
      <section v-else class="no-results">
        <p>Keine Ergebnisse gefunden</p>
      </section>
    </main>
  </div>
</template>

<script>
export default {
  name: 'MaterialDatenbankView',
  data() {
    return {
      searchQuery: '',
      materials: [
        { id: 1, name: 'Material A', description: 'Beschreibung von Material A' },
        { id: 2, name: 'Material B', description: 'Beschreibung von Material B' },
        { id: 3, name: 'Material C', description: 'Beschreibung von Material C' }
      ]
    };
  },
  computed: {
    filteredMaterials() {
      return this.materials.filter(material =>
        material.name.toLowerCase().includes(this.searchQuery.toLowerCase())
      );
    }
  },
  methods: {
    goToHello(materialId) {
      this.$router.push(`/hello?materialId=${materialId}`);
    }
  }
};
</script>

<style scoped>
.container {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 40px 20px;
  background-color: #ffffff;
  font-family: 'Roboto', sans-serif;
  min-height: 100vh;
  box-sizing: border-box;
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
  box-shadow: 0 2px 4px rgba(255, 255, 255, 0.1);
}

main {
  width: 100%;
  max-width: 800px;
}

.results {
  padding: 20px;
  border-radius: 8px;
}

.results h2 {
  margin-top: 0;
  font-size: 1.5rem;
  border-bottom: 2px solid #283593;
  padding-bottom: 10px;
  margin-bottom: 20px;
}

.materials-table {
  width: 100%;
  border-collapse: collapse;
}

.materials-table th,
.materials-table td {
  padding: 10px;
  text-align: left;
  border-bottom: 1px solid #ddd;
}

.materials-table tr:hover {
  background-color: #f9f9f9;
  cursor: pointer;
}

.no-results p {
  text-align: center;
  font-size: 1.2rem;
  color: #666;
}
</style>
