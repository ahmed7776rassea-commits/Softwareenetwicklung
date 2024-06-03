<template>
  <table class="material-table">
    <thead>
      <tr>
        <th>ID</th>
        <th>Name</th>
        <th>Beschreibung</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="material in materials" :key="material.id">
        <td>{{ material.id }}</td>
        <td>{{ material.name }}</td>
        <td>{{ material.description }}</td>
      </tr>
    </tbody>
  </table>
</template>

<script setup>
import { defineProps } from 'vue';

const props = defineProps({
  materials: Array
});
</script>

<style scoped>
.material-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

.material-table th, .material-table td {
  border: 1px solid #ddd;
  padding: 12px;
  text-align: left;
}

.material-table th {
  background-color: #283593;
  color: white;
}

.material-table tr:nth-child(even) {
  background-color: #f2f2f2;
}

.material-table tr:hover {
  background-color: #ddd;
}
</style>
