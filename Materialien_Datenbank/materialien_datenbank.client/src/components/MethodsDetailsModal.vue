<template>
  <div class="modal" v-if="isVisible">
    <div class="modal-content">
      <span class="close" @click="closeModal">&times;</span>
      <h2 class="modal-title">LCIA Method Details</h2>
      <div v-if="lciaMethod" class="flow-details">
        <div class="flow-column">
          <div class="detail-item">
            <p><strong>Name:</strong></p>
            <p>{{ lciaMethod.lciaMethod_name || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Type:</strong></p>
            <p>{{ lciaMethod.lciaMethod_type || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Impact Indicator:</strong></p>
            <p>{{ lciaMethod.lciaMethod_impactIndicator || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Impact Category:</strong></p>
            <p>{{ lciaMethod.lciaMethod_impactCategory || 'Nicht verfügbar' }}</p>
          </div>
        </div>
        <div class="flow-column">
          <div class="detail-item">
            <p><strong>Methodology:</strong></p>
            <p>{{ lciaMethod.lciaMethod_methodology || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Duration:</strong></p>
            <p>{{ lciaMethod.lciaMethod_duration || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Year:</strong></p>
            <p>{{ lciaMethod.lciaMethod_year || 'Nicht verfügbar' }}</p>
          </div>
          <div class="detail-item">
            <p><strong>Version:</strong></p>
            <p>{{ lciaMethod.lciaMethod_version || 'Nicht verfügbar' }}</p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: {
    isVisible: {
      type: Boolean,
      required: true,
    },
    lciaMethod: {
      type: Object,
      required: false,
      default: () => ({}),
    },
  },
  methods: {
    closeModal() {
      this.$emit('close');
    },
  },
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
  width: 700px; 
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
  justify-content: space-between;
  margin-top: 20px;
}

.flow-column {
  display: flex;
  flex-direction: column;
  gap: 20px; 
  flex: 1;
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
