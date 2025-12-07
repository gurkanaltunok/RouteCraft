'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';

export default function LoginPage() {
  const router = useRouter();
  const [formData, setFormData] = useState({
    email: '',
    password: '',
  });
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      // TODO: API entegrasyonu buraya eklenecek
      // const response = await fetch('/api/auth/login', {
      //   method: 'POST',
      //   headers: { 'Content-Type': 'application/json' },
      //   body: JSON.stringify(formData),
      // });
      
      // Şimdilik simüle edilmiş giriş
      await new Promise(resolve => setTimeout(resolve, 1000));
      
      // Başarılı giriş sonrası ana sayfaya yönlendir
      router.push('/');
    } catch (err) {
      setError('Giriş başarısız. Lütfen bilgilerinizi kontrol edin.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-blue-50 via-white to-purple-50 px-4 relative overflow-hidden">
      {/* Arka Plan Dağ Yolu ve Kamp Alanı */}
      <div className="absolute inset-0 opacity-20">
        <svg
          className="w-full h-full"
          viewBox="0 0 1200 800"
          preserveAspectRatio="xMidYMid slice"
          xmlns="http://www.w3.org/2000/svg"
        >
          {/* Dağlar (arka plan) */}
          <path d="M 0 500 L 200 300 L 400 350 L 600 280 L 800 320 L 1000 250 L 1200 300 L 1200 800 L 0 800 Z" fill="#718096" opacity="0.3" />
          <path d="M 0 450 L 150 280 L 350 320 L 550 250 L 750 290 L 950 220 L 1200 270 L 1200 800 L 0 800 Z" fill="#4a5568" opacity="0.4" />
          
          {/* Dağ Yolu - Daha engebeli ve virajlı */}
          <path
            d="M 0 500 Q 150 450, 300 480 Q 450 500, 600 470 Q 750 440, 900 460 Q 1050 480, 1200 450"
            fill="#5a6268"
            stroke="#3d4145"
            strokeWidth="3"
          />
          
          {/* Yol çizgileri (kesikli) */}
          <path
            d="M 0 500 Q 150 450, 300 480 Q 450 500, 600 470 Q 750 440, 900 460 Q 1050 480, 1200 450"
            fill="none"
            stroke="#fbbf24"
            strokeWidth="2.5"
            strokeDasharray="15 12"
            opacity="0.7"
          />
          
          {/* Yol kenarları ve taşlar */}
          <path
            d="M 0 495 Q 150 445, 300 475 Q 450 495, 600 465 Q 750 435, 900 455 Q 1050 475, 1200 445"
            fill="none"
            stroke="#718096"
            strokeWidth="2"
          />
          <path
            d="M 0 505 Q 150 455, 300 485 Q 450 505, 600 475 Q 750 445, 900 465 Q 1050 485, 1200 455"
            fill="none"
            stroke="#718096"
            strokeWidth="2"
          />
          
          {/* Yol kenarı taşları */}
          <circle cx="200" cy="460" r="3" fill="#9ca3af" />
          <circle cx="400" cy="475" r="3" fill="#9ca3af" />
          <circle cx="600" cy="465" r="3" fill="#9ca3af" />
          <circle cx="800" cy="455" r="3" fill="#9ca3af" />
          <circle cx="1000" cy="470" r="3" fill="#9ca3af" />
          
          {/* Yol Tabelaları */}
          <g transform="translate(350, 420)">
            <rect x="0" y="0" width="35" height="55" fill="#fbbf24" rx="2" />
            <rect x="4" y="4" width="27" height="47" fill="#ffffff" rx="1" />
            <text x="17.5" y="32" fontSize="14" fontWeight="bold" textAnchor="middle" fill="#1a202c">5km</text>
            <line x1="17.5" y1="55" x2="17.5" y2="75" stroke="#4a5568" strokeWidth="2.5" />
          </g>
          
          <g transform="translate(750, 390)">
            <rect x="0" y="0" width="35" height="55" fill="#fbbf24" rx="2" />
            <rect x="4" y="4" width="27" height="47" fill="#ffffff" rx="1" />
            <text x="17.5" y="32" fontSize="14" fontWeight="bold" textAnchor="middle" fill="#1a202c">Kamp</text>
            <line x1="17.5" y1="55" x2="17.5" y2="75" stroke="#4a5568" strokeWidth="2.5" />
          </g>
          
          {/* Kamp Alanı */}
          <g transform="translate(850, 500)">
            {/* Çadır 1 */}
            <polygon points="0,30 20,0 40,30" fill="#16a34a" stroke="#15803d" strokeWidth="1.5" />
            <rect x="5" y="30" width="30" height="25" fill="#ea580c" stroke="#dc2626" strokeWidth="1" />
            <line x1="20" y1="0" x2="20" y2="30" stroke="#1a202c" strokeWidth="1" />
            
            {/* Çadır 2 */}
            <polygon points="50,30 70,0 90,30" fill="#16a34a" stroke="#15803d" strokeWidth="1.5" />
            <rect x="55" y="30" width="30" height="25" fill="#ea580c" stroke="#dc2626" strokeWidth="1" />
            <line x1="70" y1="0" x2="70" y2="30" stroke="#1a202c" strokeWidth="1" />
            
            {/* Kamp ateşi */}
            <circle cx="45" cy="70" r="8" fill="#f97316" />
            <circle cx="45" cy="70" r="5" fill="#fbbf24" />
            <path d="M 40 70 L 50 65 M 50 70 L 45 60 M 45 70 L 50 75 M 40 70 L 45 80" stroke="#fbbf24" strokeWidth="1.5" />
            
            {/* Ağaçlar */}
            <circle cx="10" cy="50" r="8" fill="#16a34a" />
            <rect x="8" y="50" width="4" height="15" fill="#78350f" />
            
            <circle cx="100" cy="50" r="8" fill="#16a34a" />
            <rect x="98" y="50" width="4" height="15" fill="#78350f" />
          </g>
          
          {/* Gerçekçi İnsan Figürleri - Grup 1 */}
          <g transform="translate(150, 470)">
            {/* İnsan 1 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#16a34a" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            {/* Sırt çantası */}
            <rect x="-8" y="-18" width="6" height="8" fill="#ea580c" rx="1" />
          </g>
          
          <g transform="translate(180, 475)">
            {/* İnsan 2 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#ea580c" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <rect x="-8" y="-18" width="6" height="8" fill="#16a34a" rx="1" />
          </g>
          
          <g transform="translate(210, 472)">
            {/* İnsan 3 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#16a34a" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <rect x="-8" y="-18" width="6" height="8" fill="#ea580c" rx="1" />
          </g>
          
          {/* Gerçekçi İnsan Figürleri - Grup 2 */}
          <g transform="translate(450, 460)">
            {/* İnsan 4 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#ea580c" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <rect x="-8" y="-18" width="6" height="8" fill="#16a34a" rx="1" />
          </g>
          
          <g transform="translate(480, 465)">
            {/* İnsan 5 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#16a34a" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <rect x="-8" y="-18" width="6" height="8" fill="#ea580c" rx="1" />
          </g>
          
          <g transform="translate(510, 462)">
            {/* İnsan 6 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#ea580c" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <rect x="-8" y="-18" width="6" height="8" fill="#16a34a" rx="1" />
          </g>
          
          {/* Gerçekçi İnsan Figürleri - Grup 3 */}
          <g transform="translate(650, 450)">
            {/* İnsan 7 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#16a34a" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <rect x="-8" y="-18" width="6" height="8" fill="#ea580c" rx="1" />
          </g>
          
          <g transform="translate(680, 455)">
            {/* İnsan 8 */}
            <circle cx="0" cy="-25" r="6" fill="#fbbf24" />
            <ellipse cx="0" cy="-15" rx="5" ry="8" fill="#ea580c" />
            <path d="M -5 -15 L -8 -5 M 5 -15 L 8 -5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <path d="M -3 -7 L -3 5 M 3 -7 L 3 5" stroke="#1a202c" strokeWidth="2.5" strokeLinecap="round" />
            <rect x="-8" y="-18" width="6" height="8" fill="#16a34a" rx="1" />
          </g>
        </svg>
      </div>
      
      <div className="max-w-md w-full space-y-8 relative z-10">
        {/* Logo ve Başlık - Üstte merkezi konum */}
        <div className="text-center mb-8">
          {/* R Logosu - Büyük ve merkezi */}
          <div className="flex justify-center mb-6">
            <div className="relative">
              <svg width="120" height="120" viewBox="0 0 120 120" className="drop-shadow-xl">
                {/* R harfi - Koyu orman yeşili ana gövde */}
                <path
                  d="M 20 10 L 20 100 L 50 100 Q 70 100, 70 80 Q 70 64, 56 60 L 70 10 Z M 20 10 L 50 10 L 50 50 L 56 50 Q 64 50, 64 40 Q 64 30, 56 30 L 20 30 Z"
                  fill="#1e3a2e"
                />
                {/* Açık yeşil vurgu - Kıvrımlı kısımda */}
                <path
                  d="M 50 50 Q 60 48, 64 52 Q 68 56, 70 60"
                  fill="none"
                  stroke="#7cb342"
                  strokeWidth="4"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  opacity="0.9"
                />
                <path
                  d="M 50 50 Q 58 48, 62 52 Q 66 56, 68 60"
                  fill="none"
                  stroke="#aed581"
                  strokeWidth="3"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  opacity="0.7"
                />
                {/* Turuncu daire - Sol altta */}
                <circle cx="15" cy="90" r="8" fill="#ff6f00" />
                <circle cx="15" cy="90" r="5" fill="#ff8f00" opacity="0.8" />
              </svg>
            </div>
          </div>
          
          {/* Marka Adı */}
          <h1 className="text-5xl font-bold mb-3 tracking-tight">
            <span className="text-[#1e3a2e]">Route</span><span className="text-[#ff6f00]">Craft</span>
          </h1>
          <p className="text-gray-600 text-lg">Yolculuğunuzu planlayın, keşfedin</p>
        </div>

        {/* Giriş Formu */}
        <div className="bg-white rounded-2xl shadow-xl p-8 border border-gray-100">
          <h2 className="text-2xl font-semibold text-gray-900 mb-6 text-center">
            Hesabınıza Giriş Yapın
          </h2>

          {error && (
            <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">
              {error}
            </div>
          )}

          <form onSubmit={handleSubmit} className="space-y-6">
            {/* Email Input */}
            <div>
              <label htmlFor="email" className="block text-sm font-medium text-gray-700 mb-2">
                E-posta Adresi
              </label>
              <input
                id="email"
                name="email"
                type="email"
                autoComplete="email"
                required
                value={formData.email}
                onChange={handleChange}
                className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1e3a2e] focus:border-transparent outline-none transition-all"
                placeholder="ornek@email.com"
              />
            </div>

            {/* Password Input */}
            <div>
              <label htmlFor="password" className="block text-sm font-medium text-gray-700 mb-2">
                Şifre
              </label>
              <input
                id="password"
                name="password"
                type="password"
                autoComplete="current-password"
                required
                value={formData.password}
                onChange={handleChange}
                className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1e3a2e] focus:border-transparent outline-none transition-all"
                placeholder="••••••••"
              />
            </div>

            {/* Şifremi Unuttum */}
            <div className="flex items-center justify-between">
              <div className="flex items-center">
                <input
                  id="remember-me"
                  name="remember-me"
                  type="checkbox"
                  className="h-4 w-4 text-[#1e3a2e] focus:ring-[#1e3a2e] border-gray-300 rounded"
                />
                <label htmlFor="remember-me" className="ml-2 block text-sm text-gray-700">
                  Beni hatırla
                </label>
              </div>
              <div className="text-sm">
                <a href="#" className="font-medium text-[#1e3a2e] hover:text-[#2d5a3d]">
                  Şifremi unuttum
                </a>
              </div>
            </div>

            {/* Submit Button */}
            <button
              type="submit"
              disabled={isLoading}
              className="w-full flex justify-center py-3 px-4 border border-transparent rounded-lg shadow-sm text-sm font-medium text-white bg-[#1e3a2e] hover:bg-[#2d5a3d] focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-[#1e3a2e] disabled:opacity-50 disabled:cursor-not-allowed transition-all"
            >
              {isLoading ? (
                <span className="flex items-center">
                  <svg className="animate-spin -ml-1 mr-3 h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                  </svg>
                  Giriş yapılıyor...
                </span>
              ) : (
                'Giriş Yap'
              )}
            </button>
          </form>

          {/* Kayıt Ol Linki */}
          <div className="mt-6 text-center">
            <p className="text-sm text-gray-600">
              Hesabınız yok mu?{' '}
              <a href="/register" className="font-medium text-[#1e3a2e] hover:text-[#2d5a3d]">
                Kayıt olun
              </a>
            </p>
          </div>
        </div>

        {/* Footer */}
        <p className="text-center text-sm text-gray-500">
          © 2025 RouteCraft. Tüm hakları saklıdır.
        </p>
      </div>
    </div>
  );
}

