/** @type {import('next').NextConfig} */

const nextConfig = {
  transpilePackages: ['react-map-gl', 'mapbox-gl'],
  
  // Amplify genellikle kendi build sürecini yönetir, standalone olması sorun yaratmaz 
  // ama zorunlu da değildir.
  output: process.env.NODE_ENV === 'production' ? 'standalone' : undefined,

  env: {
    // BURAYI DÜZELTTİK: Fallback artık API adresini gösteriyor
    // Production'da environment variable kullanılır, development'ta .env.local veya fallback
    NEXT_PUBLIC_API_URL: process.env.NEXT_PUBLIC_API_URL || (process.env.NODE_ENV === 'production' ? 'https://api.routecraft.com.tr' : 'http://localhost:5007'),
    // Mapbox token: Production'da environment variable zorunlu, development'ta .env.local veya fallback token
    NEXT_PUBLIC_MAPBOX_TOKEN: process.env.NEXT_PUBLIC_MAPBOX_TOKEN || (process.env.NODE_ENV === 'production' ? '' : 'pk.eyJ1IjoiYWxpY2FuYWx0dW5uIiwiYSI6ImNtaG5ldXhoZTAyODAyanM5N2JucThkN3kifQ.Q1KB-LIY9o2vFzuQCL5txw'),
  },

  typescript: {
    ignoreBuildErrors: true,
  },
  eslint: {
    ignoreDuringBuilds: true,
  },
  images: {
    // Eğer backend'den gelen resimleri (profil resmi vb.) domain üzerinden 
    // çekiyorsanız bu ayar hata almanızı önler.
    unoptimized: true,
  },
};

export default nextConfig;
