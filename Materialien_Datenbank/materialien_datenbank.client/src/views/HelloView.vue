<template>
  <div class="hello-container">
    <h1>Hello</h1>
    <p>Sie haben auf ein Material geklickt.</p>
  </div>
</template>

<script>
export default {
  name: 'HelloView'
};
</script>

<style scoped>
.hello-container {
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  height: 100vh;
  background-color: #f0f0f0;
  font-family: 'Roboto', sans-serif;
}

.hello-container h1 {
  font-size: 3rem;
  color: #283593;
}

.hello-container p {
  font-size: 1.5rem;
  color: #666;
}
</style>
