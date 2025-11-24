// app/components/Map.tsx
'use client';

import * as React from 'react';
// v7 sürümünde Map default export, Marker named export olarak gelir.
import Map, { Marker } from 'react-map-gl';

// Mapbox CSS dosyasını import et
import 'mapbox-gl/dist/mapbox-gl.css';

function AppMap() {
  // Başlangıçta haritanın neresi gösterilsin? (Senin istediğin koordinatlar)
  const [viewState, setViewState] = React.useState({
    longitude: 33.0,    // Boylam (Kıbrıs)
    latitude: 35.0,     // Enlem (Kıbrıs)
    zoom: 8             // Yakınlaştırma
  });

  // Tıklanan yerin koordinatlarını tutacak state (Başlangıçta boş)
  const [marker, setMarker] = React.useState<{lat: number, lng: number} | null>(null);

  return (
    <Map
      {...viewState}
      onMove={evt => setViewState(evt.viewState)} // Haritayı hareket ettirince state güncellensin
      style={{width: '100vw', height: '100vh'}} // Şimdilik tüm ekranı kaplasın
      mapStyle="mapbox://styles/mapbox/streets-v12" // Harita stili
      mapboxAccessToken={process.env.NEXT_PUBLIC_MAPBOX_TOKEN} // Token
      
      // Haritaya tıklayınca koordinatı alıp marker state'ine atıyoruz
      onClick={(e) => {
        setMarker({ lat: e.lngLat.lat, lng: e.lngLat.lng });
        console.log("Seçilen Konum:", e.lngLat); // Konsoldan da görebilirsin
      }}
    >
      
      {/* Eğer marker state'i doluysa haritaya o noktada kırmızı pin koy */}
      {marker && (
        <Marker 
            longitude={marker.lng} 
            latitude={marker.lat} 
            color="red"
            anchor="bottom" // Pin'in ucu tam tıkladığın yere gelsin
        />
      )}

    </Map>
  );
}

export default AppMap;