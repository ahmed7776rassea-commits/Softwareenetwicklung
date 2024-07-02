<template>
  <div class="modal" v-if="flow">
    <div class="modal-content">
      <span class="close" @click="$emit('close')">&times;</span>
      <h2>{{ flow.floW_name }}</h2>
      <p><strong>CAS-Number:</strong> {{ flow.floW_casnumber || 'Nicht verfügbar' }}</p>
      <p><strong>EC-Number:</strong> {{ flow.floW_ecnumber || 'Nicht verfügbar' }}</p>
      <p><strong>Category 0:</strong> {{ flow.floW_class0 || 'Nicht verfügbar' }}</p>
      <p><strong>Category 1:</strong> {{ flow.floW_class1 || 'Nicht verfügbar' }}</p>
      <p><strong>Category 2:</strong> {{ flow.floW_class2 || 'Nicht verfügbar' }}</p>
      <p><strong>Property:</strong> {{ flow.floW_property || 'Nicht verfügbar' }}</p>
      <p><strong>PropertyUnit:</strong> {{ flow.floW_propertyUnit || 'Nicht verfügbar' }}</p>
      <p><strong>Version:</strong> {{ flow.floW_version || 'Nicht verfügbar' }}</p>
      <button class="lcia-button" @click="navigateToLciaWerte">zur LCIAWerte</button>
    </div>
  </div>
</template>

<script>
import { useRouter } from 'vue-router';

export default {
  name: 'FlowDetailModal',
  props: {
    flow: {
      type: Object,
      required: true,
    },
  },
  setup(props) {
    const router = useRouter();

    const navigateToLciaWerte = () => {
      router.push({ name: 'LciaWerte', params: { flowUuid: props.flow.floW_uuid } });
    };

    return {
      navigateToLciaWerte,
    };
  },
  watch: {
    flow(newFlow) {
      console.log("Flow in Modal updated:", newFlow);
    }
  },
  mounted() {
    console.log('Flow in Modal:', this.flow);
  }
};
</script>

<style scoped>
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
  padding: 30px;
  border-radius: 12px;
  width: 500px;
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

h2 {
  margin-top: 0;
  font-size: 1.5rem;
  color: #333;
}

p {
  margin: 10px 0;
  font-size: 1rem;
  color: #555;
}

.lcia-button {
  margin-top: 20px;
  padding: 10px 20px;
  background-color: #007bff;
  color: white;
  border: none;
  border-radius: 5px;
  font-size: 1rem;
  cursor: pointer;
  transition: background-color 0.3s ease;
}

.lcia-button:hover {
  background-color: #0056b3;
}
</style>
