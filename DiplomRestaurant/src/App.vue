<script>

</script>

<template>
  <!-- Header -->
  <div class="page-wrapper">

    <header class="NavPanel" >
      <div class="MainPanel">
        
        <button>Меню</button>
        <button>Столы</button>
        
        <img alt="Restaurant Logo" width="50px" src="">
        
        <button>О ресторане</button>
        <button>Работа</button>
        
      </div>
      <p>underHeader</p>
    </header>

  <!-- MainPage -->
    <div class="content">
      <RouterView class="RouterView"/>
    </div>
  
    <!-- Footer -->
    <footer class="footer">

    </footer>
  </div>
</template>

<style scoped>
  .MainPanel {
    background-color: skyblue;
    height: 40px;
    display: flex;
    flex-direction: row;
    padding: 10px;
    justify-content: space-evenly;
    width: 100%;
    vertical-align: top;
     /* Remove absolute positioning */
  }

  .MainPanel button {
    background-color: transparent;
    border: 0px;
    font-size: 18pt;
    padding: 5px 10px; /* Add some padding to buttons */
  }

  .MainPanel button:hover {
    color: red;
    -webkit-text-stroke: 0.5px black;
    font-weight: bold;
  }

  body {
    margin-top: 40px;
  }
</style>