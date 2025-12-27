/** @type {import('next').NextConfig} */

const nextConfig = {
  transpilePackages: ['react-map-gl', 'mapbox-gl'],
  
  // Amplify genellikle kendi build sürecini yönetir, standalone olması sorun yaratmaz 
  // ama zorunlu da değildir.
  output: process.env.NODE_ENV === 'production' ? 'standalone' : undefined,

  env: {
    // BURAYI DÜZELTTİK: Fallback artık API adresini gösteriyor
    NEXT_PUBLIC_API_URL: process.env.NEXT_PUBLIC_API_URL || 'https://api.routecraft.com.tr',
    NEXT_PUBLIC_MAPBOX_TOKEN: process.env.NEXT_PUBLIC_MAPBOX_TOKEN,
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
