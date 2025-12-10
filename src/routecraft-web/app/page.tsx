'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '@/contexts/AuthContext';
import Header from './components/Header';
import Sidebar from './components/Sidebar';
import TravelPlanCard from './components/TravelPlanCard';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';

export default function Home() {
  const { isAuthenticated, isLoading } = useAuth();
  const router = useRouter();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [travelPlans, setTravelPlans] = useState<TravelPlanDto[]>([]);
  const [filteredPlans, setFilteredPlans] = useState<TravelPlanDto[]>([]);
  const [isLoadingPlans, setIsLoadingPlans] = useState(true);
  const [searchQuery, setSearchQuery] = useState('');

  // Auth kontrolü - ilk açılışta login'e yönlendir
  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, isLoading, router]);

  // Travel plans yükle
  useEffect(() => {
    if (isAuthenticated) {
      loadTravelPlans();
    }
  }, [isAuthenticated]);

  // Arama filtresi
  useEffect(() => {
    if (searchQuery.trim()) {
      const filtered = travelPlans.filter(
        (plan) =>
          plan.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
          plan.description?.toLowerCase().includes(searchQuery.toLowerCase())
      );
      setFilteredPlans(filtered);
    } else {
      setFilteredPlans(travelPlans);
    }
  }, [searchQuery, travelPlans]);

  const loadTravelPlans = async () => {
    try {
      setIsLoadingPlans(true);
      const plans = await travelPlansApi.getAll();
      setTravelPlans(plans);
      setFilteredPlans(plans);
    } catch (error) {
      console.error('Error loading routes:', error);
    } finally {
      setIsLoadingPlans(false);
    }
  };

  const handleSearch = (query: string) => {
    setSearchQuery(query);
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

  // Auth kontrolü geçtiyse ana sayfayı göster
  if (!isAuthenticated) {
    return null; // Router yönlendirmesi yapılacak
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

          {/* Content Area */}
          <div className="p-4 md:p-6">
            {/* Page Header */}
            <div className="mb-6">
              <h1 className="text-3xl font-bold text-[#1C4633] mb-2">Routes</h1>
              <p className="text-gray-600">
                {filteredPlans.length} route{filteredPlans.length !== 1 ? 's' : ''} found
              </p>
            </div>

            {/* Loading State */}
            {isLoadingPlans ? (
              <div className="flex items-center justify-center py-20">
                <div className="text-center">
                  <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
                  <p className="text-gray-600">Loading routes...</p>
                </div>
              </div>
            ) : filteredPlans.length === 0 ? (
              <div className="text-center py-20">
                <svg
                  className="w-24 h-24 text-gray-300 mx-auto mb-4"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7"
                  />
                </svg>
                <h3 className="text-xl font-semibold text-gray-700 mb-2">
                  No routes yet
                </h3>
                <p className="text-gray-500 mb-6">
                  {searchQuery ? 'No search results found.' : 'Create your first route!'}
                </p>
                <Link
                  href="/routes/create"
                  className="inline-block px-6 py-3 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                >
                  Create New Route
                </Link>
              </div>
            ) : (
              /* Travel Plan Cards Grid */
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
                {filteredPlans.map((plan) => (
                  <TravelPlanCard key={plan.travelPlanID} travelPlan={plan} />
                ))}
              </div>
            )}
          </div>
        </main>
      </div>
    </div>
  );
}
