'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '@/contexts/AuthContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import TravelPlanCard from '@/app/components/TravelPlanCard';
import RouteFilter, { FilterState } from '@/app/components/RouteFilter';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';

export default function MyRoutesPage() {
  const { isAuthenticated, isLoading: authLoading, user } = useAuth();
  const router = useRouter();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [travelPlans, setTravelPlans] = useState<TravelPlanDto[]>([]);
  const [filteredPlans, setFilteredPlans] = useState<TravelPlanDto[]>([]);
  const [isLoadingPlans, setIsLoadingPlans] = useState(true);
  const [searchQuery, setSearchQuery] = useState('');
  const [filters, setFilters] = useState<FilterState>({
    location: '',
    minRating: 0,
    minDistance: null,
    maxDistance: null,
    difficulty: null,
  });
  const [isFilterExpanded, setIsFilterExpanded] = useState(false);

  // Auth kontrolü
  useEffect(() => {
    if (!authLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, authLoading, router]);

  // Kullanıcının rotalarını yükle
  useEffect(() => {
    if (isAuthenticated && user?.userId) {
      loadMyRoutes();
    }
  }, [isAuthenticated, user]);

  // Apply filters and search
  useEffect(() => {
    let filtered = [...travelPlans];

    // Apply search query
    if (searchQuery.trim()) {
      filtered = filtered.filter(
        (plan) =>
          plan.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
          plan.description?.toLowerCase().includes(searchQuery.toLowerCase())
      );
    }

    // Apply location filter
    if (filters.location.trim()) {
      const locationLower = filters.location.toLowerCase();
      filtered = filtered.filter(
        (plan) =>
          plan.title.toLowerCase().includes(locationLower) ||
          plan.description?.toLowerCase().includes(locationLower)
      );
    }

    // Apply rating filter
    if (filters.minRating > 0) {
      filtered = filtered.filter((plan) => plan.averageRating >= filters.minRating);
    }

    // Apply distance filter
    if (filters.minDistance !== null || filters.maxDistance !== null) {
      filtered = filtered.filter((plan) => {
        if (!plan.totalDistanceInMeters) return false;
        const distanceKm = plan.totalDistanceInMeters / 1000;
        if (filters.minDistance !== null && distanceKm < filters.minDistance) return false;
        if (filters.maxDistance !== null && distanceKm > filters.maxDistance) return false;
        return true;
      });
    }

    // Apply difficulty filter
    if (filters.difficulty !== null) {
      filtered = filtered.filter((plan) => plan.difficulty === filters.difficulty);
    }

    setFilteredPlans(filtered);
  }, [searchQuery, travelPlans, filters]);

  const loadMyRoutes = async () => {
    if (!user?.userId) return;
    
    try {
      setIsLoadingPlans(true);
      const allPlans = await travelPlansApi.getAll();
      // Filter for current user's routes
      const myPlans = allPlans.filter(plan => plan.creatorId === user.userId);
      setTravelPlans(myPlans);
      setFilteredPlans(myPlans);
    } catch (error) {
      console.error('Error loading my routes:', error);
      setTravelPlans([]);
      setFilteredPlans([]);
    } finally {
      setIsLoadingPlans(false);
    }
  };

  const handleSearch = (query: string) => {
    setSearchQuery(query);
  };

  const handleCreateNew = () => {
    router.push('/routes/create');
  };

  const handleFiltersChange = (newFilters: FilterState) => {
    setFilters(newFilters);
  };

  const handleResetFilters = () => {
    setFilters({
      location: '',
      minRating: 0,
      minDistance: null,
      maxDistance: null,
      difficulty: null,
    });
  };

  // Loading state
  if (authLoading || isLoadingPlans) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }

  if (!isAuthenticated) {
    return null; // Will redirect to login
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header onSearch={handleSearch} />

      <div className="flex flex-1 overflow-hidden">
        <Sidebar isOpen={sidebarOpen} onClose={() => setSidebarOpen(false)} />

        <main className="flex-1 lg:ml-64 transition-all duration-300 overflow-y-auto">
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            {/* Header */}
            <div className="mb-8">
              <div className="flex justify-between items-center mb-4">
                <h1 className="text-3xl font-bold text-[#1C4633]">My Routes</h1>
                <button
                  onClick={handleCreateNew}
                  className="px-6 py-2 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                >
                  Create New Route
                </button>
              </div>
              <p className="text-gray-600">
                Manage and view all your created routes
              </p>
            </div>

            {/* Filters */}
            <RouteFilter
              filters={filters}
              onFiltersChange={handleFiltersChange}
              onReset={handleResetFilters}
              isExpanded={isFilterExpanded}
              onToggleExpand={() => setIsFilterExpanded(!isFilterExpanded)}
            />

            {/* Search Results Count */}
            {filteredPlans.length > 0 && (
              <div className="mb-4 text-sm text-gray-600">
                Showing {filteredPlans.length} of {travelPlans.length} routes
              </div>
            )}

            {/* Routes Grid */}
            {filteredPlans.length === 0 ? (
              <div className="text-center py-12">
                <div className="mb-4">
                  <svg
                    className="mx-auto h-16 w-16 text-gray-400"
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
                </div>
                <h3 className="text-lg font-medium text-gray-900 mb-2">No routes found</h3>
                <p className="text-gray-600 mb-4">
                  {travelPlans.length === 0
                    ? "You haven't created any routes yet. Create your first route to get started!"
                    : 'No routes match your current filters. Try adjusting your search or filters.'}
                </p>
                {travelPlans.length === 0 && (
                  <button
                    onClick={handleCreateNew}
                    className="px-6 py-2 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                  >
                    Create Your First Route
                  </button>
                )}
              </div>
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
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

