// app/components/Map.tsx
'use client'; // Bu satır ÇOK ÖNEMLİ! Harita, 'client' bileşeni olmalıdır.

import * as React from 'react';
// Süslü parantezi kaldırıyoruz, çünkü v7'de default export çalışır.
import Map from 'react-map-gl';

// Mapbox CSS dosyasını import et (Bu olmazsa harita bozuk görünür)
import 'mapbox-gl/dist/mapbox-gl.css';

function AppMap() {
  // Başlangıçta haritanın neresi gösterilsin? (Kıbrıs)
  const [viewState, setViewState] = React.useState({
    longitude: 33.0,    // Boylam (Kıbrıs)
    latitude: 35.0,     // Enlem (Kıbrıs)
    zoom: 8             // Yakınlaştırma
  });

  return (
    <Map
      {...viewState}
      onMove={evt => setViewState(evt.viewState)} // Haritayı hareket ettirince state güncellensin
      style={{width: '100vw', height: '100vh'}} // Şimdilik tüm ekranı kaplasın
      mapStyle="mapbox://styles/mapbox/streets-v12" // Harita stili (sokak görünümü)
      mapboxAccessToken={process.env.NEXT_PUBLIC_MAPBOX_TOKEN} // .env.local dosyasından token'ı al
    />
  );
}

export default AppMap;