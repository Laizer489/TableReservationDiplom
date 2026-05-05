<script setup>
import {ref} from 'vue'
import axios from 'axios'
import cookies from 'vue-cookies';

</script>

<script>
    const selected = ref(""); //selected table id
    const tme = ref(''); // time
    const prs = ref(); // person quantity
    const dte = ref(''); // date

    const pne = ref('') // phone

        // 3 часа максиму. выбор времени.
    const tbls = ref([]);
    export default {
        data() {
            return {
                tableList: [],
                unavailableMessage: '',
                tableDictionary: {},
                messageColor: '',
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
            async getType(typeId){
              try {
                const response = await axios.get(`https://localhost:7212/api/TableReservationMain/Получить тип по идентификатору?id=${typeId}`);
                const data = response.data;
                const name = data.TypeName;
                return name;
              } 
              catch (e) {
                   console.error("Ошибка при получении Типа стола:", e);}
            },
           async newReservation(){
                if (selected.value == '' || tme.value == '' || prs.value == ''|| dte.value =='', pne.value == '') {
                    this.messageColor = "red";
                    this.unavailableMessage = ('Пожалуйста, заполните все поля');
                    return;
                }

                const userId = cookies.get('user_id');
                if (userId == null){
                  userId = ''
                }

                let reservationTime = new Date(`${dte.value} ${tme.value}`);

                const existingReservations = await this.fetchExistingReservations(selected.value, dte.value);

                let isAvailable = true;

                existingReservations.forEach(reservation => {
                   let existingEndTime = new Date(`${dte.value} ${reservation.ReservationStartTime}`);
                   existingEndTime.setHours(existingEndTime.getHours() + 3);
                   let differenceInMinutes = (existingEndTime.getHours() - reservationTime.getHours() );

                   if (reservationTime.getHours() < existingEndTime.getHours()) { 
                       isAvailable = false;
                   }
                });
                let endsTime = new Date(`${dte.value} ${tme.value}`);
                endsTime.setHours(endsTime.getHours() + 3);
                

                if (!isAvailable) {
                    this.messageColor = "red";
                    this.unavailableMessage = "Этот стол будет использоваться в это время.";
                    return;
                }

                axios.post('https://localhost:7212/api/Reservation/Добавить бронь', {
                    tableId: selected.value.tableId,
                    userId: userId,
                    startTime: tme.value,
                    date: dte.value,
                    peoples: prs.value,
                    endTime: `${endsTime.getHours()}:${endsTime.getMinutes()}`,
                    status: "В ожидании"
                })
                .then(() => {
                  this.messageColor = 'green'
                    this.unavailableMessage = "Бронирование успешно!";
                })
                .catch(error => console.error('Error adding User:', error));
            },
            async fetchExistingReservations(tableId, date){
                try{
                   const response  = await axios.get(`https://localhost:7212/api/Reservation/Получить бронь по дате и времени?tableId=${tableId.tableId}&date=${date}`);
                    return response.data;
                 } catch (e) {
                   console.error("Ошибка при получении списка резерваций:", e);
                   return [];
              }
             },
            async fetchTables() {
              try
              {
                const response = await axios.get('https://localhost:7212/api/TableReservationMain/Получить столы'); // Замените URL на ваш реальный
                    this.tableList = response.data;
                    await this.buildTableDictionary();
                    console.log("Словарь построен:", this.tableDictionary)
             }
              catch (e){
                console.error("Ошибка при получении данных о столах:", error);
                
              }
            },
            buildTableDictionary() {
              tbls.value = this.tableList.map(table => {
                  const tableNumber = table.tableId;
                  const tablePersons = table.tableCapacity;
                  const tableType = table.tableTypeId;
                  const typeNmae = this.getType(tableType);
                  const tablePlce = table.tablePlace;
                  return {
                      text: `стол ${tableNumber}, Место: ${tablePlce}, до ${tablePersons} персон`,
                      value: table,
                      props: { disabled: false }
                  };
              });

              console.log("Построенный словарь столов:", this.tbls);
            },
        }
    }
</script>


<template>
  <div class="reservation-form-container">
    <p class="form-title">Резервирование столов</p>

    <div class="form-group">
      <label for="personinp">Ожидаемое кол-во человек</label>
      <input
        type="number"
        @change="DisableTableOption(prs)"
        v-model.number="prs"
        id="personinp"
        class="form-input"
        name="personinp"
        placeholder="Введите количество"
      />
    </div>

    <div class="form-group">
      <label for="tableselect">Выберите стол</label>
      <select
        v-model="selected"
        name="tableselect"
        id="tableselect"
        class="form-select"
      >
        <option disabled value="">Пожалуйста, выберите стол</option>
        <option
          v-for="option in tbls"
          :value="option.value"
          :disabled="option.props.disabled"
        >
          {{ option.text }}
        </option>
      </select>
    </div>

    <div class="form-group">
      <label for="timeInput">Выберите время</label>
      <input
        type="time"
        placeholder="00:00"
        name="timeInput"
        id="timeInput"
        v-model="tme"
        class="form-input"
      />
    </div>

    <div class="form-group">
      <label for="dateInput">Выберите дату</label>
      <input
        type="date"
        name="dateInput"
        id="dateInput"
        v-model="dte"
        class="form-input"
      />
    </div>

    <div class="form-group">
      <label for="phoneInput">Введите телефон</label>
      <input
      type="phone"
      name="phoneInput"
      id="phoneInput"
      v-model="pne"
      class="form-input"
      />
    </div>

    <button @click="newReservation" class="submit-button">Зарезервировать</button>

    <label v-if="unavailableMessage" class="error-message">{{ unavailableMessage }}</label>
  </div>
</template>

<style scoped>
.reservation-form-container {
  display: flex;
  flex-direction: column;
  align-items: center; 
  padding: 30px;
  border: 1px solid #ccc;
  border-radius: 8px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
  max-width: 400px; 
  margin: 40px auto; 
  font-family: sans-serif;
}

.form-title {
  font-size: 24px;
  font-weight: bold;
  margin-bottom: 25px;
  color: #333;
}

.form-group {
  display: flex;
  flex-direction: column;
  width: 100%; 
  margin-bottom: 20px; 
}

.form-group label {
  margin-bottom: 8px; 
  font-size: 16px;
  color: #555;
  font-weight: 500;
}

.form-input,
.form-select {
  padding: 12px 15px;
  border: 1px solid #ddd;
  border-radius: 5px;
  font-size: 16px;
  width: 100%; 
  box-sizing: border-box; 
}

.form-select {
  appearance: none; 
  background-image: url('data:image/svg+xml;charset=utf-8,<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24"><path d="M7 10l5 5 5-5z" fill="%236c757d"/></svg>'); /* Добавляем стрелку */
  background-repeat: no-repeat;
  background-position: right 15px top 50%;
  background-size: 16px auto;
}

.form-input::placeholder {
  color: #aaa;
}

.submit-button {
  width: 100%;
  padding: 12px 20px;
  background-color: #007bff;
  color: white;
  border: none;
  border-radius: 5px;
  font-size: 18px;
  font-weight: bold;
  cursor: pointer;
  transition: background-color 0.3s ease;
  margin-top: 10px;
}

.submit-button:hover {
  background-color: #0056b3;
}

.error-message {
  color: v-bind(messageColor);
  margin-top: 15px;
  font-size: 14px;
  text-align: center;
}
</style>

