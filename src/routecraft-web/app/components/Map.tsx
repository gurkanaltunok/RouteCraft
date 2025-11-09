// app/components/Map.tsx
'use client'; // Bu satır ÇOK ÖNEMLİ! Harita, 'client' bileşeni olmalıdır.

import * as React from 'react';
import Map from 'react-map-gl';

// Mapbox CSS dosyasını import et (Bu olmazsa harita bozuk görünür)
import 'mapbox-gl/dist/mapbox-gl.css';

function AppMap() {
  // Başlangıçta haritanın neresi gösterilsin? (Örn: İstanbul)
  const [viewState, setViewState] = React.useState({
    longitude: 28.9784, // Boylam
    latitude: 41.0082,  // Enlem
    zoom: 9             // Yakınlaştırma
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