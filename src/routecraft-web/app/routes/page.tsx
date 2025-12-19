'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import TravelPlanCard from '@/app/components/TravelPlanCard';
import RouteFilter, { FilterState } from '@/app/components/RouteFilter';
import DeleteConfirmationModal from '@/app/components/DeleteConfirmationModal';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';

export default function MyRoutesPage() {
  const { isAuthenticated, isLoading: authLoading, user } = useAuth();
  const { showToast } = useToast();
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
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [routeToDelete, setRouteToDelete] = useState<{ id: number; title: string } | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  // Auth kontrolü
  useEffect(() => {
    if (!authLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, authLoading, router]);

  // Load user's routes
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

  const handleDeleteClick = (travelPlanId: number) => {
    const plan = travelPlans.find(p => p.travelPlanID === travelPlanId);
    if (plan) {
      setRouteToDelete({ id: travelPlanId, title: plan.title });
      setDeleteModalOpen(true);
    }
  };

  const handleConfirmDelete = async () => {
    if (!routeToDelete || isDeleting) {
      console.log('handleConfirmDelete: early return', { routeToDelete, isDeleting });
      return;
    }

    console.log('handleConfirmDelete: starting delete for route', routeToDelete.id);
    try {
      setIsDeleting(true);
      console.log('handleConfirmDelete: calling API delete');
      await travelPlansApi.delete(routeToDelete.id);
      console.log('handleConfirmDelete: API delete successful');
      
      // Remove from state
      setTravelPlans(prev => prev.filter(p => p.travelPlanID !== routeToDelete.id));
      setFilteredPlans(prev => prev.filter(p => p.travelPlanID !== routeToDelete.id));
      
      showToast('Route deleted successfully', 'success');
      setRouteToDelete(null);
      setDeleteModalOpen(false);
      console.log('handleConfirmDelete: state updated and modal closed');
    } catch (error: any) {
      console.error('Error deleting route:', error);
      showToast(error.message || 'Failed to delete route', 'error');
      setDeleteModalOpen(false);
    } finally {
      setIsDeleting(false);
    }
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
              onToggle={() => setIsFilterExpanded(!isFilterExpanded)}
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
                    ? "You haven't created any routes yet."
                    : 'No routes match your current filters. Try adjusting your search or filters.'}
                </p>
              </div>
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                {filteredPlans.map((plan) => (
                  <TravelPlanCard
                    key={plan.travelPlanID}
                    travelPlan={plan}
                    showDeleteButton={true}
                    onDelete={handleDeleteClick}
                  />
                ))}
              </div>
            )}
          </div>
        </main>
      </div>

      {/* Delete Confirmation Modal */}
      <DeleteConfirmationModal
        isOpen={deleteModalOpen}
        onClose={() => {
          setDeleteModalOpen(false);
          setRouteToDelete(null);
        }}
        onConfirm={handleConfirmDelete}
        title="Delete Route"
        message="Are you sure you want to delete this route? This action cannot be undone."
        itemName={routeToDelete?.title}
      />
    </div>
  );
}

