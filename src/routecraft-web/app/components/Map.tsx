// app/components/Map.tsx
'use client';

import * as React from 'react';
// Source ve Layer ekledik (Çizgi çizmek için gerekli)
import Map, { Marker, Source, Layer } from 'react-map-gl';
import 'mapbox-gl/dist/mapbox-gl.css';

// Rota çizgisinin tasarımı (Mavi kalın çizgi)
const routeLayerStyle: any = {
  id: 'route',
  type: 'line',
  paint: {
    'line-color': '#0074D9', // Mavi renk
    'line-width': 5,         // Çizgi kalınlığı
    'line-opacity': 0.75     // Hafif şeffaflık
  }
};

function AppMap() {
  const [viewState, setViewState] = React.useState({
    longitude: 33.3823,
    latitude: 35.1856,
    zoom: 9
  });

  const [startPoint, setStartPoint] = React.useState<{lat: number, lng: number} | null>(null);
  const [endPoint, setEndPoint] = React.useState<{lat: number, lng: number} | null>(null);
  
  // Rota verisini (çizgiyi) tutacak state
  const [routeGeoJSON, setRouteGeoJSON] = React.useState<any>(null);

  // Mapbox API'den rota bilgisini çeken fonksiyon
  const getRoute = async (start: {lng: number, lat: number}, end: {lng: number, lat: number}) => {
    const token = process.env.NEXT_PUBLIC_MAPBOX_TOKEN;
    // API İsteği: Başlangıç ve Bitiş koordinatlarını yolluyoruz
    const url = `https://api.mapbox.com/directions/v5/mapbox/driving/${start.lng},${start.lat};${end.lng},${end.lat}?steps=true&geometries=geojson&access_token=${token}`;

    try {
      const response = await fetch(url);
      const json = await response.json();
      
      if (json.routes && json.routes.length > 0) {
        const data = json.routes[0];
        // Haritaya çizdirmek için GeoJSON formatına çeviriyoruz
        const routeLine = {
          type: 'Feature',
          properties: {},
          geometry: data.geometry
        };
        setRouteGeoJSON(routeLine);
        console.log("Rota Bulundu! Mesafe:", (data.distance / 1000).toFixed(2), "km");
      }
    } catch (error) {
      console.error("Rota alınırken hata oluştu:", error);
    }
  };

  const handleMapClick = (e: any) => {
    const coords = { lat: e.lngLat.lat, lng: e.lngLat.lng };

    if (!startPoint) {
      setStartPoint(coords);
      setRouteGeoJSON(null); // Yeni başlangıç seçilince eski rotayı temizle
    } else if (!endPoint) {
      setEndPoint(coords);
      // İkinci nokta seçildiği an rotayı hesapla!
      getRoute(startPoint, coords);
    } else {
      // Sıfırla
      setStartPoint(coords);
      setEndPoint(null);
      setRouteGeoJSON(null);
    }
  };

  return (
    <Map
      {...viewState}
      onMove={evt => setViewState(evt.viewState)}
      style={{width: '100vw', height: '100vh'}}
      mapStyle="mapbox://styles/mapbox/streets-v12"
      mapboxAccessToken={process.env.NEXT_PUBLIC_MAPBOX_TOKEN}
      onClick={handleMapClick}
    >
      {/* Başlangıç Noktası */}
      {startPoint && (
        <Marker longitude={startPoint.lng} latitude={startPoint.lat} color="green" anchor="bottom" />
      )}

      {/* Varış Noktası */}
      {endPoint && (
        <Marker longitude={endPoint.lng} latitude={endPoint.lat} color="red" anchor="bottom" />
      )}

      {/* Rota Çizgisi (Eğer rota hesaplandıysa görünür) */}
      {routeGeoJSON && (
        <Source id="route-source" type="geojson" data={routeGeoJSON}>
          <Layer {...routeLayerStyle} />
        </Source>
      )}
    </Map>
  );
}

export default AppMap;