// Create the root Vue application instance
import { createApp } from 'vue'
// Pinia state management library
import { createPinia } from 'pinia'
// Global CSS styles
import './style.css'
// Root component containing the full page layout
import App from './App.vue'

const app = createApp(App)   // Initialise Vue with App as the root component
app.use(createPinia())       // Register Pinia so stores (bookingStore) are available
app.mount('#app')            // Attach Vue to the <div id="app"> in index.html
