'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '@/contexts/AuthContext';
import Header from './components/Header';
import Sidebar from './components/Sidebar';
import CitySlider from './components/CitySlider';

export default function Home() {
  const { isAuthenticated, isLoading } = useAuth();
  const router = useRouter();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const handleSearch = (query: string) => {
    // Search functionality can be added later if needed
  };

  const handleCTAClick = () => {
    if (isAuthenticated) {
      router.push('/trips');
    } else {
      router.push('/register');
    }
  };

  // Loading state
  if (isLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header onSearch={handleSearch} />

      <div className="flex flex-1 overflow-hidden">
        {/* Sidebar */}
        <Sidebar isOpen={sidebarOpen} onClose={() => setSidebarOpen(false)} />

        {/* Main Content */}
        <main className="flex-1 lg:ml-64 transition-all duration-300 overflow-y-auto">
          {/* Mobile menu button */}
          <button
            onClick={() => setSidebarOpen(!sidebarOpen)}
            className="lg:hidden fixed top-20 left-4 z-50 p-2 bg-white rounded-lg shadow-md hover:bg-[#F4F4F2] transition-colors border border-[#1C4633]/20"
            aria-label="Toggle menu"
          >
            <svg
              className="w-6 h-6 text-[#1C4633]"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              {sidebarOpen ? (
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M6 18L18 6M6 6l12 12"
                />
              ) : (
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M4 6h16M4 12h16M4 18h16"
                />
              )}
            </svg>
          </button>

          {/* Split-Screen Landing Page Content */}
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12 lg:py-20">
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-12 items-center">
              {/* Left Column - Content */}
              <div className="space-y-8">
                <div>
                  <h1 className="text-5xl font-bold text-[#1C4633] mb-4 leading-tight">
                    RouteCraft
                  </h1>
                  <p className="text-2xl font-bold tracking-widest text-[#DA922B] mb-6 uppercase">
                    PLAN. DISCOVER. SHARE.
                  </p>
                  <p className="text-lg text-gray-600 leading-relaxed">
                    Discover hidden trails, plan detailed city trips, and share your adventures with a global community. Start exploring today.
                  </p>
                </div>

                {/* CTA Button */}
                <button
                  onClick={handleCTAClick}
                  className="px-8 py-4 bg-[#DA922B] text-white text-lg font-semibold rounded-lg hover:bg-[#DA922B]/90 transition-all transform hover:scale-105 shadow-lg"
                >
                  Start Exploring Now
                </button>
              </div>

              {/* Right Column - Slider */}
              <div className="flex justify-center lg:justify-end">
                <div className="w-full max-w-2xl">
                  <CitySlider />
                </div>
              </div>
            </div>
          </div>
        </main>
      </div>
    </div>
  );
}
