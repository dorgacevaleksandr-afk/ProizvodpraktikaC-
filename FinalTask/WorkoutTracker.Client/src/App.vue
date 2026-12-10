<template>
  <div class="app-wrapper">
    <header class="header">
      <h1>Мои тренировки</h1>
      <p>Учёт программ, упражнений и активности</p>
    </header>

    <main class="grid">
      <!-- Блок Программы -->
      <section class="card">
        <h2>Программы</h2>
        <form @submit.prevent="addProgram" class="form-group">
          <input v-model="programForm.name" placeholder="Название" required />
          <input v-model="programForm.type" placeholder="Тип" required />
          <label class="checkbox">
            <input type="checkbox" v-model="programForm.isActive" /> Активна
          </label>
          <button type="submit">Добавить</button>
        </form>
        <ul class="item-list">
          <li v-for="p in programs" :key="p.id">
            <div>
              <strong>{{ p.name }}</strong>
              <span class="badge">{{ p.type }}</span>
            </div>
            <button @click="deleteProgram(p.id)" class="btn-delete">Удалить</button>
          </li>
          <li v-if="programs.length === 0" class="empty">Нет программ</li>
        </ul>
      </section>

      <!-- Блок Упражнения -->
      <section class="card">
        <h2>Упражнения</h2>
        <form @submit.prevent="addExercise" class="form-group">
          <input v-model="exerciseForm.name" placeholder="Название упражнения" required />
          <select v-model="exerciseForm.programId" required>
            <option disabled value="">Выбери программу</option>
            <option v-for="p in programs" :key="p.id" :value="p.id">{{ p.name }}</option>
          </select>
          <label class="checkbox">
            <input type="checkbox" v-model="exerciseForm.isActive" /> Активно
          </label>
          <button type="submit">Добавить</button>
        </form>
        <ul class="item-list">
          <li v-for="e in exercises" :key="e.id">
            <span>{{ e.name }}</span>
            <button @click="deleteExercise(e.id)" class="btn-delete">Удалить</button>
          </li>
          <li v-if="exercises.length === 0" class="empty">Нет упражнений</li>
        </ul>
      </section>

      <!-- Блок Активности -->
      <section class="card">
        <h2>Активности</h2>

        <div class="date-row">
          <input type="date" v-model="date" @change="loadActivities" />
          <div class="sticker" :class="stickerClass">
            {{ totalMinutes }} мин — {{ stickerText }}
          </div>
        </div>

        <form @submit.prevent="addActivity" class="form-group">
          <input type="date" v-model="activityForm.date" required />
          <input type="number" min="1" max="1440" v-model.number="activityForm.minutes" placeholder="Минуты" required />
          <select v-model="activityForm.exerciseId" required>
            <option disabled value="">Упражнение</option>
            <option v-for="e in activeExercises" :key="e.id" :value="e.id">{{ e.name }}</option>
          </select>
          <input v-model="activityForm.notes" placeholder="Примечания" />
          <button type="submit">Добавить</button>
        </form>

        <ul class="item-list">
          <li v-for="a in activities" :key="a.id">
            <div>
              <strong>{{ a.exerciseName }}</strong> — {{ a.minutes }} мин
              <div class="sub-text">{{ a.date }} | {{ a.notes }}</div>
            </div>
            <button @click="deleteActivity(a.id)" class="btn-delete">Удалить</button>
          </li>
          <li v-if="activities.length === 0" class="empty">За этот день нет тренировок</li>
        </ul>
      </section>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'

const API = 'http://localhost:5122/api'

const programs = ref<any[]>([])
const exercises = ref<any[]>([])
const activities = ref<any[]>([])
const date = ref(new Date().toISOString().slice(0, 10))
const totalMinutes = ref(0)

const programForm = ref({ name: '', type: '', isActive: true })
const exerciseForm = ref({ name: '', programId: '', isActive: true })
const activityForm = ref({ date: date.value, minutes: 30, notes: '', exerciseId: '' })

const activeExercises = computed(() => exercises.value.filter(e => e.isActive))

const stickerClass = computed(() => {
  if (totalMinutes.value < 30) return 'yellow'
  if (totalMinutes.value <= 90) return 'green'
  return 'red'
})

const stickerText = computed(() => {
  if (totalMinutes.value < 30) return 'низкая'
  if (totalMinutes.value <= 90) return 'норма'
  return 'высокая'
})

async function loadPrograms () {
  programs.value = await (await fetch(`${API}/programs`)).json()
}

async function loadExercises () {
  exercises.value = await (await fetch(`${API}/exercises`)).json()
}

async function loadActivities () {
  activities.value = await (await fetch(`${API}/activities/by-date?date=${date.value}`)).json()
  const summary = await (await fetch(`${API}/activities/daily-summary?date=${date.value}`)).json()
  totalMinutes.value = summary.totalMinutes
}

async function addProgram () {
  await fetch(`${API}/programs`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(programForm.value)
  })
  programForm.value = { name: '', type: '', isActive: true }
  await loadPrograms()
}

async function deleteProgram (id: number) {
  await fetch(`${API}/programs/${id}`, { method: 'DELETE' })
  await loadPrograms()
  await loadExercises()
  await loadActivities()
}

async function addExercise () {
  await fetch(`${API}/exercises`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(exerciseForm.value)
  })
  exerciseForm.value = { name: '', programId: '', isActive: true }
  await loadExercises()
}

async function deleteExercise (id: number) {
  await fetch(`${API}/exercises/${id}`, { method: 'DELETE' })
  await loadExercises()
}

async function addActivity () {
  const resp = await fetch(`${API}/activities`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(activityForm.value)
  })
  if (!resp.ok) {
    alert(await resp.text())
    return
  }
  activityForm.value = { date: date.value, minutes: 30, notes: '', exerciseId: '' }
  await loadActivities()
}

async function deleteActivity (id: number) {
  await fetch(`${API}/activities/${id}`, { method: 'DELETE' })
  await loadActivities()
}

onMounted(async () => {
  await loadPrograms()
  await loadExercises()
  await loadActivities()
})
</script>

<style>
* {
  box-sizing: border-box;
  margin: 0;
  padding: 0;
}

/* Сбрасываем центрирование из шаблона Vite. */
body {
  display: block;
  min-height: 100vh;
  font-family: Arial, sans-serif;
  background-color: #f6f5fb;
  color: #2d3436;
}

#app {
  display: block;
  width: 100%;
  max-width: none;
  margin: 0;
  padding: 0;
}

.app-wrapper {
  width: 100%;
  max-width: 1200px;
  margin: 0 auto;
  padding: 30px 15px;
}

.header {
  text-align: center;
  margin-bottom: 30px;
}

.header h1 {
  color: #4a3f8f;
  font-size: 32px;
  margin-bottom: 8px;
}

.header p {
  color: #8e8aa8;
}

/* Сетка: три одинаковые колонки. */
.grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 20px;
  align-items: stretch;
}

@media (max-width: 900px) {
  .grid {
    grid-template-columns: 1fr;
  }
}

/* Карточки */
.card {
  background: #ffffff;
  border-radius: 12px;
  border-top: 4px solid #7c6cf0;
  padding: 20px;
  box-shadow: 0 4px 12px rgba(124, 108, 240, 0.12);
  display: flex;
  flex-direction: column;
}

.card h2 {
  font-size: 20px;
  color: #4a3f8f;
  margin-bottom: 15px;
  border-bottom: 2px solid #eeebfb;
  padding-bottom: 10px;
}

/* Формы */
.form-group {
  display: flex;
  flex-direction: column;
  gap: 10px;
  margin-bottom: 20px;
}

input, select {
  padding: 8px 12px;
  border: 1px solid #d5d1ec;
  border-radius: 6px;
  font-size: 14px;
  outline: none;
  width: 100%;
}

input:focus, select:focus {
  border-color: #7c6cf0;
}

.checkbox {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 14px;
  cursor: pointer;
}

/* Чекбокс не должен растягиваться на всю ширину. */
.checkbox input {
  width: auto;
}

button {
  padding: 8px 16px;
  background-color: #7c6cf0;
  color: white;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 14px;
  width: 100%;
}

button:hover {
  background-color: #6254d4;
}

.btn-delete {
  background-color: #ff7675;
  padding: 4px 8px;
  font-size: 12px;
  width: auto;
}

.btn-delete:hover {
  background-color: #e55f5e;
}

/* Списки */
.item-list {
  list-style: none;
  display: flex;
  flex-direction: column;
  gap: 8px;
  flex-grow: 1;
}

.item-list li {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 10px;
  background-color: #faf9ff;
  border: 1px solid #eeebfb;
  border-radius: 6px;
}

.item-list li.empty {
  justify-content: center;
  color: #a9a5c4;
  font-style: italic;
  background: transparent;
  border: 1px dashed #d5d1ec;
  height: 100%;
  min-height: 50px;
}

.badge {
  background-color: #eeebfb;
  color: #6254d4;
  padding: 2px 8px;
  border-radius: 10px;
  font-size: 12px;
  margin-left: 8px;
}

.sub-text {
  font-size: 12px;
  color: #8e8aa8;
  margin-top: 4px;
}

/* Стикеры */
.date-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 15px;
  background: #faf9ff;
  padding: 10px;
  border-radius: 6px;
  border: 1px solid #eeebfb;
  gap: 10px;
}

.date-row input {
  width: auto;
}

.sticker {
  padding: 4px 12px;
  border-radius: 12px;
  color: white;
  font-size: 13px;
  font-weight: bold;
  white-space: nowrap;
}

.sticker.yellow { background-color: #fdcb6e; color: #5f4b00; }
.sticker.green { background-color: #00b894; }
.sticker.red { background-color: #d63031; }
</style>
