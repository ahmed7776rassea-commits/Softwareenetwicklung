<template>
  <div class="modal" v-if="flow">
    <div class="modal-content">
      <span class="close" @click="$emit('close')">&times;</span>
      <h2 class="modal-title">Flow Details</h2>
      <div class="flow-details">
        <div class="flow-column">
          <div class="detail-item">
            <p><strong>Name:</strong></p>
            <p>{{ flow.floW_name || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>CAS-Number:</strong></p>
            <p>{{ flow.floW_casnumber || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>EC-Number:</strong></p>
            <p>{{ flow.floW_ecnumber || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Category 0:</strong></p>
            <p>{{ flow.floW_class0 || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Category 1:</strong></p>
            <p>{{ flow.floW_class1 || 'Nicht verfügbar' }}</p>
          </div>
        </div>
        <div class="flow-column">
          <div class="detail-item">
            <p><strong>Category 2:</strong></p>
            <p>{{ flow.floW_class2 || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Property:</strong></p>
            <p>{{ flow.floW_property || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Property Unit:</strong></p>
            <p>{{ flow.floW_propertyUnit || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Version:</strong></p>
            <p>{{ flow.floW_version || 'Nicht verfügbar' }}</p>
          </div>
        </div>
      </div>
      <div class="button-container">
        <button class="lcia-button" @click="navigateToLciaWerte">zur LCIAWerte</button>
      </div>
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
  width: 80%;
  max-width: 700px;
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
}

.flow-details {
  display: flex;
  flex-wrap: wrap;
  justify-content: space-between;
  margin-top: 20px;
}

.flow-column {
  display: flex;
  flex-direction: column;
  flex: 1;
  min-width: 250px;
  margin-right: 20px;
  box-sizing: border-box;
  gap: 20px; /* Adding gap for vertical spacing between detail items */
}

.detail-item {
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.detail-item p {
  margin: 0;
  font-size: 1rem;
  color: #555;
  text-align: left;
  word-wrap: break-word;
}

.button-container {
  display: flex;
  justify-content: flex-end;
  margin-top: 20px;
}

.lcia-button {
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
