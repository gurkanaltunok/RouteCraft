'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '@/contexts/AuthContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import TravelPlanCard from '@/app/components/TravelPlanCard';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';

export default function TripsPage() {
  const { isAuthenticated, isLoading } = useAuth();
  const router = useRouter();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [travelPlans, setTravelPlans] = useState<TravelPlanDto[]>([]);
  const [filteredPlans, setFilteredPlans] = useState<TravelPlanDto[]>([]);
  const [isLoadingPlans, setIsLoadingPlans] = useState(true);
  const [searchQuery, setSearchQuery] = useState('');

  // Auth kontrolü
  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, isLoading, router]);

  // Trip routes yükle (RouteType.Trip = 1)
  useEffect(() => {
    if (isAuthenticated) {
      loadTrips();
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

  const loadTrips = async () => {
    try {
      setIsLoadingPlans(true);
      
      // Verify token exists before making request
      if (typeof window !== 'undefined') {
        const token = localStorage.getItem('auth_token');
        console.log('TripsPage: Loading trips. Token exists?', !!token);
        if (!token) {
          console.error('TripsPage: No token found! Redirecting to login...');
          router.push('/login');
          return;
        }
      }
      
      const plans = await travelPlansApi.getByType(1); // RouteType.Trip = 1
      setTravelPlans(plans);
      setFilteredPlans(plans);
    } catch (error: any) {
      console.error('Error loading trips:', error);
      
      // Handle 401 Unauthorized
      if (error?.status === 401) {
        console.error('TripsPage: 401 Unauthorized - redirecting to login');
        if (typeof window !== 'undefined') {
          localStorage.removeItem('auth_token');
          router.push('/login');
        }
      }
    } finally {
      setIsLoadingPlans(false);
    }
  };

  const handleSearch = (query: string) => {
    setSearchQuery(query);
  };

  const handleCreateNew = () => {
    router.push('/routes/create?type=1'); // RouteType.Trip = 1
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

  // Auth kontrolü geçtiyse sayfayı göster
  if (!isAuthenticated) {
    return null;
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
            {/* Page Header with Search and Create Button */}
            <div className="mb-6">
              <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4 mb-4">
                <div>
                  <h1 className="text-3xl font-bold text-[#1C4633] mb-2">Trips</h1>
                  <p className="text-gray-600">
                    {filteredPlans.length} trip{filteredPlans.length !== 1 ? 's' : ''} found
                  </p>
                </div>
                
                {/* Search and Create Button */}
                <div className="flex items-center gap-3">
                  <div className="relative flex-1 md:flex-initial md:w-64">
                    <input
                      type="text"
                      value={searchQuery}
                      onChange={(e) => setSearchQuery(e.target.value)}
                      placeholder="Search trips..."
                      className="w-full px-4 pl-10 py-2 bg-white border border-[#1C4633]/30 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] text-gray-900 placeholder-gray-400"
                    />
                    <svg
                      className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-[#1C4633]"
                      fill="none"
                      stroke="currentColor"
                      viewBox="0 0 24 24"
                    >
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        strokeWidth={2}
                        d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
                      />
                    </svg>
                  </div>
                  <button
                    onClick={handleCreateNew}
                    className="flex items-center justify-center w-10 h-10 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                    title="Create New Trip"
                  >
                    <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
                    </svg>
                  </button>
                </div>
              </div>
            </div>

            {/* Loading State */}
            {isLoadingPlans ? (
              <div className="flex items-center justify-center py-20">
                <div className="text-center">
                  <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
                  <p className="text-gray-600">Loading trips...</p>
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
                    d="M8 7h12m0 0l-4-4m4 4l-4 4m0 6H4m0 0l4 4m-4-4l4-4"
                  />
                </svg>
                <h3 className="text-xl font-semibold text-gray-700 mb-2">
                  No trips yet
                </h3>
                <p className="text-gray-500 mb-6">
                  {searchQuery ? 'No search results found.' : 'Create your first trip!'}
                </p>
                <button
                  onClick={handleCreateNew}
                  className="inline-block px-6 py-3 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                >
                  Create New Trip
                </button>
              </div>
            ) : (
              /* Trip Cards Grid */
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

