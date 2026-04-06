<script setup>

</script>

<template>
    <body>
        <p>Резервирование столов</p>
        <img src="../../Resources/imgs/plan.png" alt="floo_plan_image">
        <div class="table_div">    
            <button class="table-1">1</button>
            <button class="table-2">2</button>
            <button class="table-3">3</button>
            <button class="table-4">4</button>
        </div>
    </body>
</template>

<style scoped>

    .table_div button{
        width: 100px;
        height: 40px;
        font-family: 'Gill Sans', 'Gill Sans MT', Calibri, 'Trebuchet MS', sans-serif;
    }

    .table-1 {
        position: absolute;
        margin-top: -535px;
        margin-left: 100px;
    }

    .table-2 {
        position: absolute;
        margin-top: -290px;
        margin-left: 100px;
    }

    .table-3 {
        position: absolute;
        margin-top: -90px;
        margin-left: 625px;
    }

    .table-4 {
        position: absolute;
        margin-top: -90px;
        margin-left: 860px;
    }

</style>