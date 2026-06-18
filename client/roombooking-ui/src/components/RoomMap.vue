<script setup lang="ts">
// OpenStreetMap map: room pins at seeded coordinates; highlighted pin tracks selection/filter.
import L from 'leaflet'                              // Leaflet map library
import 'leaflet/dist/leaflet.css'                    // Default marker/tile styles
import { onMounted, onUnmounted, ref, watch } from 'vue'
import { OFFICE_CENTER, type MapRoom } from '../constants/office'

const props = withDefaults(
  defineProps<{
    rooms: MapRoom[]                  // All rooms with lat/lng for pins
    highlightedRoomId?: string | null // Selected room id — pin is larger/purple
    height?: string                   // CSS height of the map container
    showAllRooms?: boolean            // false = only show the highlighted room
  }>(),
  {
    highlightedRoomId: null,
    height: '220px',
    showAllRooms: true,
  },
)

const mapContainer = ref<HTMLElement | null>(null)  // DOM element Leaflet attaches to
let map: L.Map | null = null                        // Leaflet map instance (not reactive)
let markers: L.CircleMarker[] = []                  // Room pin markers on the map
let officeMarker: L.CircleMarker | null = null      // Blue pin for office center

// Removes all markers from the map before re-rendering
function clearMarkers() {
  markers.forEach((marker) => marker.remove())
  markers = []
  officeMarker?.remove()
  officeMarker = null
}

// Draws office pin and room pins; fits map bounds to visible points
function renderMap() {
  if (!map) return

  const activeMap = map  // Local ref so TypeScript knows map is non-null
  clearMarkers()

  // Blue circle at DVT Sandton office center
  officeMarker = L.circleMarker([OFFICE_CENTER.latitude, OFFICE_CENTER.longitude], {
    radius: 7,
    color: '#1e3a8a',
    fillColor: '#3b82f6',
    fillOpacity: 0.9,
    weight: 2,
  })
    .addTo(activeMap)
    .bindPopup(`<strong>${OFFICE_CENTER.label}</strong>`)

  // Show all rooms or only the one matching highlightedRoomId
  const roomsToShow = props.showAllRooms
    ? props.rooms
    : props.rooms.filter((room) => room.id === props.highlightedRoomId)

  roomsToShow.forEach((room) => {
    if (!room.latitude || !room.longitude) return  // Skip rooms without coordinates

    const isHighlighted = room.id === props.highlightedRoomId
    const marker = L.circleMarker([room.latitude, room.longitude], {
      radius: isHighlighted ? 10 : 7,
      color: isHighlighted ? '#7c3aed' : '#4f46e5',
      fillColor: isHighlighted ? '#8b5cf6' : '#6366f1',
      fillOpacity: 0.95,
      weight: isHighlighted ? 3 : 2,
    })
      .addTo(activeMap)
      .bindPopup(
        `<strong>${room.name}</strong><br/><span>${room.location}</span>`,
      )

    markers.push(marker)
  })

  // Collect lat/lng points for auto-zoom
  const points: L.LatLngExpression[] = [
    [OFFICE_CENTER.latitude, OFFICE_CENTER.longitude],
    ...roomsToShow
      .filter((room) => room.latitude && room.longitude)
      .map((room) => [room.latitude, room.longitude] as L.LatLngExpression),
  ]

  if (points.length === 1) {
    activeMap.setView(points[0], 17)  // Single point — fixed zoom level
  } else if (points.length > 1) {
    activeMap.fitBounds(L.latLngBounds(points), { padding: [24, 24], maxZoom: 18 })
  }
}

onMounted(() => {
  if (!mapContainer.value) return

  // Create map centered on office; disable scroll zoom to avoid page scroll conflicts
  map = L.map(mapContainer.value, {
    scrollWheelZoom: false,
  }).setView([OFFICE_CENTER.latitude, OFFICE_CENTER.longitude], 17)

  // Load OpenStreetMap raster tiles
  L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
    maxZoom: 19,
  }).addTo(map)

  renderMap()
})

// Re-draw pins when rooms, selection, or showAllRooms changes
watch(
  () => [props.rooms, props.highlightedRoomId, props.showAllRooms],
  () => renderMap(),
  { deep: true },
)

onUnmounted(() => {
  clearMarkers()
  map?.remove()  // Destroy Leaflet instance to prevent memory leaks
  map = null
})
</script>

<template>
  <div class="map-wrapper">
    <div ref="mapContainer" class="map-container" :style="{ height }" />
    <p class="map-caption">OpenStreetMap · DVT Sandton campus</p>
  </div>
</template>

<style scoped>
.map-wrapper {
  border-radius: 12px;
  overflow: hidden;
  border: 1px solid #c7d2fe;
  background: #f8fafc;
}

.map-container {
  width: 100%;
  z-index: 0;
}

.map-caption {
  margin: 0;
  padding: 0.45rem 0.75rem;
  font-size: 0.75rem;
  color: #64748b;
  background: #f1f5f9;
  border-top: 1px solid #e2e8f0;
}
</style>
