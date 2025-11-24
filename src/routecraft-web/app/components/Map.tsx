// src/routecraft-web/app/components/Map.tsx
'use client';

import * as React from 'react';
import Map, { Marker, Source, Layer } from 'react-map-gl';
import 'mapbox-gl/dist/mapbox-gl.css';

// Rota çizgisinin stili (Mavi ve kalın)
const routeLayerStyle: any = {
  id: 'route',
  type: 'line',
  paint: {
    'line-color': '#0074D9', // Mavi renk
    'line-width': 6,
    'line-opacity': 0.8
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
  const [routeGeoJSON, setRouteGeoJSON] = React.useState<any>(null);
  
  // YENİ: Mesafe ve Süre bilgisini tutacak state
  const [routeInfo, setRouteInfo] = React.useState<{distance: number, duration: number} | null>(null);

  // Saniyeyi "Saat dk" formatına çeviren fonksiyon
  const formatDuration = (seconds: number) => {
    const minutes = Math.floor(seconds / 60);
    if (minutes > 60) {
        const hours = Math.floor(minutes / 60);
        const mins = minutes % 60;
        return `${hours} sa ${mins} dk`;
    }
    return `${minutes} dk`;
  };

  const getRoute = async (start: {lng: number, lat: number}, end: {lng: number, lat: number}) => {
    const token = process.env.NEXT_PUBLIC_MAPBOX_TOKEN;
    const url = `https://api.mapbox.com/directions/v5/mapbox/driving/${start.lng},${start.lat};${end.lng},${end.lat}?steps=true&geometries=geojson&access_token=${token}`;

    try {
      const response = await fetch(url);
      const json = await response.json();
      
      if (json.routes && json.routes.length > 0) {
        const data = json.routes[0];
        const routeLine = {
          type: 'Feature',
          properties: {},
          geometry: data.geometry
        };
        setRouteGeoJSON(routeLine);
        
        // YENİ: API'den gelen veriyi state'e kaydediyoruz
        setRouteInfo({
            distance: data.distance, // Metre
            duration: data.duration  // Saniye
        });
      }
    } catch (error) {
      console.error("Rota alınırken hata:", error);
    }
  };

  const handleMapClick = (e: any) => {
    const coords = { lat: e.lngLat.lat, lng: e.lngLat.lng };

    if (!startPoint) {
      setStartPoint(coords);
      setRouteGeoJSON(null);
      setRouteInfo(null); // Yeni seçimde eski bilgiyi sil
    } else if (!endPoint) {
      setEndPoint(coords);
      getRoute(startPoint, coords);
    } else {
      // Sıfırla
      setStartPoint(coords);
      setEndPoint(null);
      setRouteGeoJSON(null);
      setRouteInfo(null);
    }
  };

  return (
    // Haritayı ve Bilgi Kutusunu kapsayan ana div
    <div style={{ position: 'relative', width: '100vw', height: '100vh' }}>
      
      {/* YENİ: Bilgi Kutusu (Sadece rota varsa görünür) */}
      {routeInfo && (
        <div style={{
            position: 'absolute',
            top: 20,
            left: 20,
            zIndex: 10, // Haritanın üstünde dursun diye
            backgroundColor: 'white',
            padding: '20px',
            borderRadius: '12px',
            boxShadow: '0 4px 12px rgba(0,0,0,0.15)',
            minWidth: '200px',
            color: '#333',
            fontFamily: 'sans-serif'
        }}>
            <h3 style={{margin: '0 0 10px 0', fontSize: '18px', fontWeight: 'bold'}}>Rota Özeti</h3>
            <div style={{marginBottom: '8px', fontSize: '16px'}}>
                🚗 <strong>Mesafe:</strong> {(routeInfo.distance / 1000).toFixed(1)} km
            </div>
            <div style={{fontSize: '16px'}}>
                ⏱️ <strong>Süre:</strong> {formatDuration(routeInfo.duration)}
            </div>
        </div>
      )}

      <Map
        {...viewState}
        onMove={evt => setViewState(evt.viewState)}
        style={{width: '100%', height: '100%'}}
        mapStyle="mapbox://styles/mapbox/streets-v12"
        mapboxAccessToken={process.env.NEXT_PUBLIC_MAPBOX_TOKEN}
        onClick={handleMapClick}
      >
        {startPoint && <Marker longitude={startPoint.lng} latitude={startPoint.lat} color="green" anchor="bottom" />}
        {endPoint && <Marker longitude={endPoint.lng} latitude={endPoint.lat} color="red" anchor="bottom" />}
        
        {routeGeoJSON && (
          <Source id="route-source" type="geojson" data={routeGeoJSON}>
            <Layer {...routeLayerStyle} />
          </Source>
        )}
      </Map>
    </div>
  );
}

export default AppMap;