<script setup>
import {ref} from 'vue'
import axios from 'axios'
    
</script>

<script>
    const selected = ref("")
    const tme = ref('')
    const prs = ref()
        
        // 3 часа максиму. выбор времени.
    const tbls = ref([]);
    export default {
        data() {
            return {
                tableList: [],
                userList: [],
                dishList: [],
                // tbls: []
            }
        },
        mounted() {
            this.fetchTables();

            axios.get('https://localhost:7212/api/TableReservationMain/Получить пользователей')
            .then(response => {
                this.userList = response.data;
            });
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
                // Предполагаем, что в каждом объекте `table` есть свойство `number` для номера стола.
                // Если номер стола находится в другом свойстве, замените `table.number` на нужное.
                const tableNumber = table.tableId; // Или table.id, table.name и т.д.
                return {
                    text: `стол ${tableNumber}`, // Формируем строку для отображения
                    value: table,                 // Сохраняем весь объект стола
                    props: { disabled: false }    // Устанавливаем props, как требовалось
                };
            });
            console.log("Построенный словарь столов:", this.tbls); // Для отладки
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
        
        <input type="time" placeholder="00:00" name="timeInput" id="timeInput" v-model="tme">
        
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