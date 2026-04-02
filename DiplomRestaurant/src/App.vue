<script>

</script>

<template>
  <!-- Header -->
  <div class="page-wrapper">

    <header class="NavPanel" >
      <div class="MainPanel">
        
        <button>Меню</button>
        <button>Столы</button>
        
        <img>
        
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
    vertical-align:auto;
    display: flex;
    flex-direction: row;
    padding: 10px;
    justify-content: space-evenly;
    width: 100%;
    left: 0px;
    top: 0px;
    position: absolute;
  }

  .MainPanel button {
    background-color: transparent;
    border: 0px;
    font-size: 18pt;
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
