<script setup>
import { ref, onMounted } from 'vue';
import axios from 'axios';
</script>

<script>
    export default {
  name: 'MenuManagement',
  setup() {
    const newDishName = ref('');
    const newDishPrice = ref(0);
    const selectedDishtypeId = ref();
    const newImageName = ref('');
    const dishTypes = ref([]); // To hold list of dishtypes from API


    onMounted(() => {
      fetchDishTypes();
    });

    // Fetch available Dishtypes from the API
    function fetchDishTypes() {
      axios.get('/api/dishtypes') // Replace with your actual endpoint for dishtypes
        .then(response => {
          dishTypes.value = response.data;
        })
        .catch(error => console.error('Error fetching dishtypes:', error));
    }

    // Add a new dish to the database via API
    function addDish() {
      if (newDishName.value && newDishPrice.value && selectedDishtypeId.value && newImageName.value) {
        axios.post('/api/dishes', { 
            name: newDishName.value,
            price: newDishPrice.value,
            dishtypeId: selectedDishtypeId.value,
            imageName: newImageName.value
        })
        .then(() => {
           console.log("New Dish Added!"); // Or trigger redraw existing dishes if needed.
           clearDishForm();   // Clear form inputs
        })
        .catch(error => console.error('Error adding Dish:', error));
      }
    }

     //Clear input fields after addition
    function clearDishForm(){
       newDishName.value = '';
       newDishPrice.value = 0;
       selectedDishtypeId.value = undefined;
       newImageName.value = "";
    }



    return {
      newDishName,
      newDishPrice,
      selectedDishtypeId,
      newImageName,
      dishTypes,
      addDish,
      clearDishForm
    };
  },
};
</script>

<template>
  <div>
    <h2>Menu Management</h2>

    <!-- Add New Dish -->
    <h3>Add New Dish</h3>
    <label for="name">Name:</label>
    <input type="text" id="name" v-model="newDishName">

    <label for="price">Price:</label>
    <input type="number" id="price" v-model="newDishPrice">

    <label for="dishtype">Dish Type:</label>
    <select id="dishtype" v-model="selectedDishtypeId">
      <option :value="type.id" v-for="type in dishTypes" :key="type.id">{{ type.name }}</option>
    </select>

    <label for="imageName">Image Name:</label>
    <input type="text" id="imageName" v-model="newImageName">

    <button @click="addDish">Add Dish</button>

    </div>
</template>

<style scoped>
label{
  display: block;
  margin-bottom: 5px;
}
input[type="number"]{
  width: 70px;
}
select{
  padding: 5px;
}
</style>