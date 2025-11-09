// app/page.tsx
'use client'; // Bu dosya da Client Component olmalı

import dynamic from 'next/dynamic';
import { useMemo } from 'react';

export default function Home() {

  // Bu dosya SADECE Map.tsx component'ini "dynamic" olarak yükler.
  // Başka hiçbir harita import'u veya kodu içermez.
  const AppMap = useMemo(() => dynamic(
    () => import('./components/Map'), // Düzellttiğimiz Map component'inin yolu
    { 
      loading: () => <p>Harita yükleniyor...</p>, 
      ssr: false // Hata almamak için (window is not defined)
    }
  ), []);

  return (
    <main>
      <AppMap />
    </main>
  );
}