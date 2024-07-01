<template>
    <div class="modal" v-if="flow">
        <div class="modal-content">
            <span class="close" @click="$emit('close')">&times;</span>
            <h2>Flow Details</h2>
            <p><strong>CAS-Nummer:</strong> {{ flow.FLOW_casnumber || 'Nicht verfügbar' }}</p>
            <p><strong>EC-Nummer:</strong> {{ flow.FLOW_ecnumber || 'Nicht verfügbar' }}</p>
            <p><strong>Kategorie 0:</strong> {{ flow.FLOW_class0 || 'Nicht verfügbar' }}</p>
            <p><strong>Kategorie 1:</strong> {{ flow.FLOW_class1 || 'Nicht verfügbar' }}</p>
            <p><strong>Kategorie 2:</strong> {{ flow.FLOW_class2 || 'Nicht verfügbar' }}</p>
            <p><strong>Eigenschaft:</strong> {{ flow.FLOW_property || 'Nicht verfügbar' }}</p>
            <p><strong>Eigenschaftseinheit:</strong> {{ flow.FLOW_propertyUnit || 'Nicht verfügbar' }}</p>
            <p><strong>Version:</strong> {{ flow.FLOW_version || 'Nicht verfügbar' }}</p>
        </div>
    </div>
</template>

<script>
export default {
    name: 'FlowDetailModal',
    props: {
        flow: {
            type: Object,
            required: true,
        },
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
    background-color: rgba(0, 0, 0, 0.5);
    display: flex;
    justify-content: center;
    align-items: center;
}

.modal-content {
    background-color: white;
    padding: 20px;
    border-radius: 8px;
    width: 300px;
    position: relative;
}

.close {
    position: absolute;
    top: 10px;
    right: 10px;
    font-size: 1.5rem;
    cursor: pointer;
}
</style>
