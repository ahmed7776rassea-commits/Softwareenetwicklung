<template>
  <div class="container">
    <header>
      <h1>Neuen Flow hinzufügen</h1>
    </header>
    <main>
      <form @submit.prevent="confirmSubmit">
        <div class="form-group" v-for="field in fields" :key="field.name">
          <label :for="field.name">{{ field.label }}</label>
          <input type="text" :id="field.name" v-model="flow[field.name]" :required="field.required" />
        </div>
        <div class="button-group">
          <button type="submit">Speichern</button>
          <button type="button" class="homepage-button" @click="goToHomepage">Zur Homepage</button>
        </div>
      </form>
    </main>
    <footer class="footer">
      <p>© 2024 Dein Unternehmen</p>
    </footer>

    <!-- Modal für Bestätigungsnachricht -->
    <div class="modal" v-if="showConfirmation">
      <div class="modal-content">
        <span class="close" @click="closeConfirmation">&times;</span>
        <p v-if="showSuccessMessage">{{ successMessage }}</p>
        <div v-else>
          <p>Möchten Sie wirklich fortfahren?</p>
          <div class="modal-buttons">
            <button @click="submitForm">Ja</button>
            <button @click="closeConfirmation">Abbrechen</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { useRouter } from 'vue-router';

export default {
  data() {
    return {
      fields: [
        { name: 'FLOW_name', label: 'Flow Name', required: true },
        { name: 'FLOW_casnumber', label: 'CAS-Nummer' },
        { name: 'FLOW_ecnumber', label: 'EC-Nummer' },
        { name: 'FLOW_class0', label: 'Klasse 0' },
        { name: 'FLOW_class1', label: 'Klasse 1' },
        { name: 'FLOW_class2', label: 'Klasse 2' },
        { name: 'FLOW_property', label: 'Eigenschaft' },
        { name: 'FLOW_propertyUnit', label: 'Einheit der Eigenschaft' },
        { name: 'FLOW_version', label: 'Version' }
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
  methods: {
    confirmSubmit() {
      this.showConfirmation = true;
    },
    async submitForm() {
      if (!this.flow.FLOW_name) {
        alert('Bitte geben Sie einen Flow Namen ein.');
        this.closeConfirmation();
        return;
      }

      try {
        const response = await fetch('http://localhost:5298/api/flows', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(this.flow)
        });
        if (!response.ok) {
          throw new Error(`Fehler: ${response.statusText}`);
        }
        const data = await response.json();
        console.log('Neuer Flow hinzugefügt:', data);

        this.successMessage = 'Der Flow wurde erfolgreich gespeichert.';
        this.showSuccessMessage = true;

        setTimeout(() => {
          this.closeConfirmation();
        }, 3000);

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

      } catch (error) {
        console.error('Fehler beim Hinzufügen des Flows:', error);
        alert(`Beim Speichern des Flows ist ein Fehler aufgetreten: ${error.message}`);
        this.closeConfirmation();
      }
    },
    closeConfirmation() {
      this.showConfirmation = false;
      this.showSuccessMessage = false;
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

.form-group {
  margin-bottom: 20px;
}

.form-group label {
  display: block;
  margin-bottom: 5px;
}

.form-group input {
  width: 100%;
  padding: 10px;
  border: 2px solid #283593;
  border-radius: 4px;
}

.button-group {
  margin-top: 10px;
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

.homepage-button {
  margin-left: 10px;
}

.footer {
  margin-top: 20px;
  font-size: 0.9em;
  color: #777;
}

/* Stile für das Modal */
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
