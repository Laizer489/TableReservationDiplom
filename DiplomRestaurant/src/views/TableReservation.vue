<script setup>
import {ref} from 'vue'
    
</script>

<script>
    const selected = ref("")
    const tme = ref('')
    const prs = ref()

    const tbls = ref([
        {text: 'стол 1', value: ["обычный", 2], props: {disabled: false}},
        {text: 'стол 2', value: ["обычный", 4], props: {disabled: false}},
        {text: 'стол 3', value: ["обычный", 6], props: {disabled: false}},
        {text: 'стол 4', value: ["праздничный", 8], props: {disabled: false}},
    ])

    const tmes = ref([
        {text: '8:00', value: '8:00'},
        {text: '12:00', value: '12:00'},
        {text: '16:00', value: '16:00'},
        {text: '20:00', value: '20:00'},
    ])

    export default {
        data() {
            return {

            }
        },
        methods: {
            LogInLog(tblnum) {
                console.log(tblnum[0]);
                
            },
            DisableTableOption(person_number){
                tbls.value.forEach((table) =>
                {
                    if (table.value[1] < person_number){
                        table.props.disabled = true
                    }
                    else table.props.disabled = false
                })
            }
        }
    }
</script>

<template>
    <body>
        <p>Резервирование столов</p>
        
        <label for="personinp">Ожидаемое кол-во человек</label>
        <input type="number" @change="DisableTableOption(prs)" v-model.number="prs" id="personinp" class="person_number_input" name="personinp">
        
        <select v-model="selected" name="tableselect" class="table_select">
            <option disabled value="">Пожалуйста, выберите стол</option>
            <option v-for="option in tbls" :value="option.value" :disabled="option.props.disabled">
                {{ option.text }}
            </option>
        </select>
        
        
        <select name="time-chose" v-model="tme" id="time-chose">
            <option v-for="option in tmes" :value="option.value">
                {{ option.text }}
            </option>
        </select>
        
        <button @click="LogInLog(selected)">Зарезервировать</button>

    </body>
</template>

<style scoped>

    .table_div button{
        width: 100px;
        height: 40px;
        font-size: 14pt;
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

    .Reservation {
        display: flex;
        flex-direction: row;
        justify-content: space-around;
        padding: 10px 450px;
    }

</style>