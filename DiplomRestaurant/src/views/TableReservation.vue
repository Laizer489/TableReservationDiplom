<script setup>
import {ref} from 'vue'
import axios from 'axios'
    
</script>

<script>
    const selected = ref("")
    const tme = ref('')
    const prs = ref()
    const dte = ref('')

        // 3 часа максиму. выбор времени.
    const tbls = ref([]);
    export default {
        data() {
            return {
                tableList: [],
            }
        },
        mounted() {
            this.fetchTables();

        },
        methods: {
            LogInLog(tblnum) {
                console.log(tblnum.tableId);
                
            },
            DisableTableOption(person_number){
                tbls.value.forEach((table) =>
                {
                    if (table.value.tableCapacity < person_number){
                        table.props.disabled = true
                    }
                    else table.props.disabled = false
                })
            },
            newReservation(){
                if (selected.value == '' || tme.value == '' || prs.value == ''|| dte.value =='')
                axios.post('https://localhost:7212/api/TableReservationMain/Добавить бровь', {
                    tableId: selected.value,
                    startTime: tme.value,
                    date: dte.value
                })
                .catch(error => console.error('Error adding User:', error));
            },
            
            fetchTables() {
                axios.get('https://localhost:7212/api/TableReservationMain/Получить столы')
                    .then(response => {
                    this.tableList = response.data; // Сохраняем сырые данные
                    this.buildTableDictionary();   // Вызываем функцию для построения словаря
                    })
                    .catch(error => {
                    console.error("Ошибка при получении данных о столах:", error);
                });
            },
            buildTableDictionary() {
            tbls.value = this.tableList.map(table => {
                const tableNumber = table.tableId;
                return {
                    text: `стол ${tableNumber}`,
                    value: table,
                    props: { disabled: false }
                };
            });

            console.log("Построенный словарь столов:", this.tbls); // Для отладки
            },
            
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
        
        <input type="time" placeholder="00:00" name="timeInput" id="timeInput" v-model="tme">
        <input type="date" name="dateInput" id="dateInput" v-model="dte">
        
        <button @click="newReservation">Зарезервировать</button>

    </body>
</template>

<style scoped>

    .table_div button{
        width: 100px;
        height: 40px;
        font-size: 14pt;
    }

    .Reservation {
        display: flex;
        flex-direction: row;
        justify-content: space-around;
        padding: 10px 450px;
    }

</style>