<template>
  <div class="container">
    <header>
      <h1>Add New Flow with LCIA Method CF</h1>
    </header>
    <main>
      <form @submit.prevent="confirmSubmit">
        <!-- Step 1: Flow Details -->
        <section v-if="currentStep === 1">
          <h2>Step 1: Flow Details</h2>
          <div class="form-group" v-for="field in flowFields" :key="field.name">
            <label :for="field.name">{{ field.label }}</label>
            <input type="text" :id="field.name" v-model="flow[field.name]" :required="field.required" 
              @invalid="handleInvalid($event)" @input="clearInvalid($event)" />
          </div>
          <button type="button" @click="nextStep" :disabled="!flow.FLOW_name">Next</button>
        </section>
        
        <!-- Step 2: Select LCIA Method -->
        <section v-if="currentStep === 2">
          <h2>Step 2: Select LCIA Method</h2>
          <div class="form-group">
            <label for="selectedLciaMethod">LCIA Method</label>
            <select id="selectedLciaMethod" v-model="selectedLciaMethod" required>
              <option v-for="method in lciaMethods" :key="method.lciaMethod_uuid_EF31" :value="method.lciaMethod_uuid_EF31">
                {{ method.lciaMethod_name }}
              </option>
            </select>
          </div>
          <button type="button" @click="previousStep">Previous</button>
          <button type="button" @click="nextStep" :disabled="!selectedLciaMethod">Next</button>
        </section>

        <!-- Step 3: LCIA Method CF Details -->
        <section v-if="currentStep === 3">
          <h2>Step 3: LCIA Method CF Details</h2>
          <div class="form-group" v-for="field in lciaMethodCfFields" :key="field.name">
            <label :for="field.name">{{ field.label }}</label>
            <input type="text" :id="field.name" v-model="lciaMethodCf[field.name]" :required="field.required"
              @invalid="handleInvalid($event)" @input="clearInvalid($event)" />
          </div>
          <button type="button" @click="previousStep">Previous</button>
          <button type="submit">Save</button>
        </section>
      </form>
    </main>
    <footer class="footer">
      <p>© 2024 HTW TEAM 12</p>
    </footer>

    <!-- Modal for Confirmation Message -->
    <div class="modal" v-if="showConfirmation">
      <div class="modal-content">
        <span class="close" @click="closeConfirmation">&times;</span>
        <p v-if="showSuccessMessage">{{ successMessage }}</p>
        <div v-else>
          <p>Do you really want to proceed?</p>
          <div class="modal-buttons">
            <button @click="submitForm">Yes</button>
            <button @click="closeConfirmation">Cancel</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { useRouter } from 'vue-router';
import apiService from '../api/apiService';

export default {
  data() {
    return {
      currentStep: 1,
      flowFields: [
        { name: 'FLOW_name', label: 'Flow Name', required: true },
        { name: 'FLOW_casnumber', label: 'CAS Number', required: false },
        { name: 'FLOW_ecnumber', label: 'EC Number', required: false },
        { name: 'FLOW_class0', label: 'Category 0', required: false },
        { name: 'FLOW_class1', label: 'Category 1', required: false },
        { name: 'FLOW_class2', label: 'Category 2', required: false },
        { name: 'FLOW_property', label: 'Property', required: false },
        { name: 'FLOW_propertyUnit', label: 'Property Unit', required: false },
        { name: 'FLOW_version', label: 'Version', required: false }
      ],
      flow: {
        FLOW_name: '',
        FLOW_casnumber: '',
        FLOW_ecnumber: '',
        FLOW_class0: '',
        FLOW_class1: '',
        FLOW_class2: '',
        FLOW_property: '',
        FLOW_propertyUnit: '',
        FLOW_version: ''
      },
      lciaMethods: [],
      selectedLciaMethod: null,
      lciaMethodCfFields: [
        { name: 'CF_EF31', label: 'CF EF31', required: true },
        { name: 'LCIAMethod_location', label: 'LCIA Method Location', required: true },
        { name: 'FLOW_class0', label: 'Flow Class 0', required: true },
        { name: 'FLOW_class1', label: 'Flow Class 1', required: true },
        { name: 'FLOW_class2', label: 'Flow Class 2', required: true },
        { name: 'LCIAMethod_derivation', label: 'LCIA Method Derivation', required: true },
        { name: 'LCIAMethod_direction', label: 'LCIA Method Direction', required: true }
      ],
      lciaMethodCf: {
        CF_EF31: '',
        LCIAMethod_location: '',
        FLOW_class0: '',
        FLOW_class1: '',
        FLOW_class2: '',
        LCIAMethod_derivation: '',
        LCIAMethod_direction: ''
      },
      showConfirmation: false,
      showSuccessMessage: false,
      successMessage: ''
    };
  },
  setup() {
    const router = useRouter();
    const goToHomepage = () => {
      router.push({ name: 'FlowsList' });
    };
    return {
      goToHomepage
    };
  },
  mounted() {
    this.fetchLciaMethods();
  },
  methods: {
    fetchLciaMethods() {
      apiService.getLciaMethods()
        .then(response => {
          this.lciaMethods = response.data;
        })
        .catch(error => {
          console.error('Error fetching LCIA methods:', error);
        });
    },
    nextStep() {
      this.currentStep++;
    },
    previousStep() {
      this.currentStep--;
    },
    confirmSubmit() {
      this.showConfirmation = true;
    },
    async submitForm() {
      try {
        if (this.currentStep === 3 && (!this.lciaMethodCf.CF_EF31 || !this.lciaMethodCf.LCIAMethod_location)) {
          alert('Please fill out all required fields.');
          this.closeConfirmation();
          return;
        }

        // First, create the Flow
        const flowResponse = await apiService.createFlow(this.flow);

        if (flowResponse.status !== 200 && flowResponse.status !== 201) {
          throw new Error(`Error creating flow: ${flowResponse.statusText}`);
        }

        const flowData = flowResponse.data;
        const flowUuid = flowData.FLOW_uuid;

        // Ensure FLOW_uuid is not null
        if (!flowUuid) {
          throw new Error('Error: FLOW_uuid is null');
        }

        // Then, create the LCIA Method CF
        this.lciaMethodCf.FLOW_uuid = flowUuid;
        this.lciaMethodCf.LCIAMethod_uuid_EF31 = this.selectedLciaMethod;

        const lciaMethodCfResponse = await apiService.createLciaMethodsCf(this.lciaMethodCf);

        if (lciaMethodCfResponse.status !== 200 && lciaMethodCfResponse.status !== 201) {
          throw new Error(`Error creating LCIA Method CF: ${lciaMethodCfResponse.statusText}`);
        }

        this.successMessage = 'The flow and associated LCIA Method CF have been successfully saved.';
        this.showSuccessMessage = true;

        setTimeout(() => {
          this.closeConfirmation();
        }, 3000);

        // Reset form fields
        this.flow = {
          FLOW_name: '',
          FLOW_casnumber: '',
          FLOW_ecnumber: '',
          FLOW_class0: '',
          FLOW_class1: '',
          FLOW_class2: '',
          FLOW_property: '',
          FLOW_propertyUnit: '',
          FLOW_version: ''
        };

        this.lciaMethodCf = {
          CF_EF31: '',
          LCIAMethod_location: '',
          FLOW_class0: '',
          FLOW_class1: '',
          FLOW_class2: '',
          LCIAMethod_derivation: '',
          LCIAMethod_direction: ''
        };
        this.selectedLciaMethod = null;

      } catch (error) {
        console.error('Error adding the flow or LCIA Method CF:', error);
        alert(`An error occurred while saving the flow or LCIA Method CF: ${error.message}`);
        this.closeConfirmation();
      }
    },
    closeConfirmation() {
      this.showConfirmation = false;
      this.showSuccessMessage = false;
    },
    handleInvalid(event) {
      event.target.setCustomValidity('Please fill out this field.');
    },
    clearInvalid(event) {
      event.target.setCustomValidity('');
    }
  }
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
  max-width: 800px;
}

section {
  margin-bottom: 20px;
}

.form-group {
  margin-bottom: 20px;
}

.form-group label {
  display: block;
  margin-bottom: 5px;
}

.form-group input, .form-group select {
  width: 100%;
  padding: 10px;
  border: 2px solid #283593;
  border-radius: 4px;
}

button {
  padding: 10px 20px;
  font-size: 1rem;
  color: white;
  background-color: #283593;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

button:hover {
  background-color: #1a237e;
}

.footer {
  margin-top: 20px;
  font-size: 0.9em;
  color: #777;
}

/* Styles for the Modal */
.modal {
  display: flex;
  justify-content: center;
  align-items: center;
  position: fixed;
  z-index: 1;
  left: 0;
  top: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
}

.modal-content {
  background-color: white;
  padding: 20px;
  border-radius: 8px;
  width: 300px;
  text-align: center;
}

.close {
  position: absolute;
  top: 10px;
  right: 15px;
  font-size: 20px;
  cursor: pointer;
}

.modal-buttons {
  display: flex;
  justify-content: center;
  margin-top: 20px;
}

.modal-buttons button {
  margin: 0 10px;
}

.toast-message {
  font-size: 16px;
  font-weight: bold;
}
</style>
