/** @type {import('next').NextConfig} */

const nextConfig = {
  transpilePackages: ['react-map-gl', 'mapbox-gl'],
  
  // Standalone ayarını Amplify için kaldırdık, çünkü Amplify standart yapıyı tercih eder.
  // output: 'standalone', 

  // env bloğunu kaldırdık. 
  // Next.js build sırasında NEXT_PUBLIC_ değişkenlerini otomatik olarak içine gömer.

  typescript: {
    ignoreBuildErrors: true,
  },
  eslint: {
    ignoreDuringBuilds: true,
  },
  images: {
    unoptimized: true,
  },
};

export default nextConfig;