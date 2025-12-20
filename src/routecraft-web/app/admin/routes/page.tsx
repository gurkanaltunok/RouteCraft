'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '@/contexts/AuthContext';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';
import { useToast } from '@/contexts/ToastContext';
import Header from '@/app/components/Header';
import AdminSidebar from '@/app/components/AdminSidebar';
import DeleteConfirmationModal from '@/app/components/DeleteConfirmationModal';

export default function AdminRoutesPage() {
  const { isAuthenticated, isLoading: authLoading, isAdmin } = useAuth();
  const router = useRouter();
  const { showToast } = useToast();
  const [routes, setRoutes] = useState<TravelPlanDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [typeFilter, setTypeFilter] = useState<number | null>(null);
  const [difficultyFilter, setDifficultyFilter] = useState<number | null>(null);
  const [searchQuery, setSearchQuery] = useState('');
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [routeToDelete, setRouteToDelete] = useState<TravelPlanDto | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  useEffect(() => {
    if (authLoading) return;

    if (!isAuthenticated || !isAdmin) {
      router.push('/login');
      return;
    }

    loadRoutes();
  }, [isAuthenticated, authLoading, isAdmin, router, typeFilter, difficultyFilter]);

  const loadRoutes = async () => {
    try {
      setIsLoading(true);
      setError(null);
      let routesData: TravelPlanDto[];
      
      if (typeFilter !== null) {
        routesData = await travelPlansApi.getByType(typeFilter, searchQuery || undefined);
      } else {
        routesData = await travelPlansApi.getAll();
      }

      // Apply difficulty filter if set
      if (difficultyFilter !== null) {
        routesData = routesData.filter(route => route.difficulty === difficultyFilter);
      }

      // Apply search filter if set (client-side for better UX)
      if (searchQuery && typeFilter === null) {
        routesData = routesData.filter(route =>
          route.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
          route.description.toLowerCase().includes(searchQuery.toLowerCase())
        );
      }

      setRoutes(routesData);
    } catch (err: any) {
      console.error('Error loading routes:', err);
      if (err.status === 403 || err.status === 401) {
        setError('You do not have permission to access this page.');
      } else {
        setError('Failed to load routes. Please try again.');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    loadRoutes();
  };

  const getTypeLabel = (type: number) => {
    switch (type) {
      case 1:
        return 'Trip';
      case 2:
        return 'Hiking';
      default:
        return 'Unknown';
    }
  };

  const getTypeColor = (type: number) => {
    switch (type) {
      case 1:
        return 'bg-blue-100 text-blue-800';
      case 2:
        return 'bg-green-100 text-green-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  const getDifficultyLabel = (difficulty: number) => {
    switch (difficulty) {
      case 1:
        return 'Easy';
      case 2:
        return 'Medium';
      case 3:
        return 'Hard';
      default:
        return 'Unknown';
    }
  };

  const getDifficultyColor = (difficulty: number) => {
    switch (difficulty) {
      case 1:
        return 'bg-green-100 text-green-800';
      case 2:
        return 'bg-yellow-100 text-yellow-800';
      case 3:
        return 'bg-red-100 text-red-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  const formatDistance = (meters: number | null) => {
    if (!meters) return 'N/A';
    if (meters < 1000) return `${Math.round(meters)}m`;
    return `${(meters / 1000).toFixed(2)}km`;
  };

  const formatElevation = (meters: number | null) => {
    if (!meters) return 'N/A';
    return `${Math.round(meters)}m`;
  };

  const handleDeleteClick = (route: TravelPlanDto) => {
    setRouteToDelete(route);
    setDeleteModalOpen(true);
  };

  const handleConfirmDelete = async () => {
    if (!routeToDelete) return;

    try {
      setIsDeleting(true);
      await travelPlansApi.delete(routeToDelete.travelPlanID);
      setRoutes(routes.filter(r => r.travelPlanID !== routeToDelete.travelPlanID));
      showToast('Route deleted successfully', 'success');
      setDeleteModalOpen(false);
      setRouteToDelete(null);
    } catch (err: any) {
      console.error('Error deleting route:', err);
      showToast(err.message || 'Failed to delete route', 'error');
    } finally {
      setIsDeleting(false);
    }
  };

  if (authLoading || isLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
        <Header onSearch={() => {}} />
        <div className="flex flex-1 overflow-hidden">
          <AdminSidebar className="w-64 flex-shrink-0" />
          <div className="flex-1 flex items-center justify-center">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633]"></div>
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
        <Header onSearch={() => {}} />
        <div className="flex flex-1 overflow-hidden">
          <AdminSidebar className="w-64 flex-shrink-0" />
          <div className="flex-1 flex items-center justify-center">
            <div className="bg-white rounded-lg border border-red-200 p-6 max-w-md text-center">
              <p className="text-red-800 mb-4">{error}</p>
              <button
                onClick={() => router.push('/admin')}
                className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors"
              >
                Back to Admin Panel
              </button>
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header onSearch={() => {}} />
      
      <div className="flex flex-1" style={{ minHeight: 'calc(100vh - 4rem)' }}>
        <AdminSidebar className="w-64 flex-shrink-0" style={{ minHeight: 'calc(100vh - 4rem)' }} />
        
          <div className="flex-1">
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Page Header */}
        <div className="mb-6 flex items-center justify-between">
          <div>
            <Link
              href="/admin"
              className="text-[#1C4633] hover:text-[#DA922B] transition-colors text-sm flex items-center gap-2 mb-2"
            >
              <svg
                className="w-4 h-4"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M15 19l-7-7 7-7"
                />
              </svg>
              Back to Admin Panel
            </Link>
            <h1 className="text-4xl font-bold text-[#1C4633]">Route Control</h1>
            <p className="text-gray-600 mt-2">View and manage travel routes</p>
          </div>
        </div>

        {/* Statistics */}
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6 mb-6">
          <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Total Routes</p>
                <p className="text-3xl font-bold text-[#1C4633]">{routes.length}</p>
              </div>
              <div className="p-3 bg-green-100 rounded-lg">
                <svg
                  className="w-8 h-8 text-green-600"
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
            </div>
          </div>
          
          <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Trips</p>
                <p className="text-3xl font-bold text-blue-600">
                  {routes.filter(r => r.type === 1).length}
                </p>
              </div>
              <div className="p-3 bg-blue-100 rounded-lg">
                <svg
                  className="w-8 h-8 text-blue-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"
                  />
                </svg>
              </div>
            </div>
          </div>

          <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Hiking Routes</p>
                <p className="text-3xl font-bold text-green-600">
                  {routes.filter(r => r.type === 2).length}
                </p>
              </div>
              <div className="p-3 bg-green-100 rounded-lg">
                <svg
                  className="w-8 h-8 text-green-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M5 3v4M3 5h4M6 17v4m-2-2h4m5-16l2.286 6.857L21 12l-5.714 2.143L13 21l-2.286-6.857L5 12l5.714-2.143L13 3z"
                  />
                </svg>
              </div>
            </div>
          </div>

          <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Total Ratings</p>
                <p className="text-3xl font-bold text-[#DA922B]">
                  {routes.reduce((sum, route) => sum + route.totalRatings, 0)}
                </p>
              </div>
              <div className="p-3 bg-yellow-100 rounded-lg">
                <svg
                  className="w-8 h-8 text-yellow-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M11.049 2.927c.3-.921 1.603-.921 1.902 0l1.519 4.674a1 1 0 00.95.69h4.915c.969 0 1.371 1.24.588 1.81l-3.976 2.888a1 1 0 00-.363 1.118l1.518 4.674c.3.922-.755 1.688-1.538 1.118l-3.976-2.888a1 1 0 00-1.176 0l-3.976 2.888c-.783.57-1.838-.197-1.538-1.118l1.518-4.674a1 1 0 00-.363-1.118l-3.976-2.888c-.784-.57-.38-1.81.588-1.81h4.914a1 1 0 00.951-.69l1.519-4.674z"
                  />
                </svg>
              </div>
            </div>
          </div>
        </div>

        {/* Filters */}
        <div className="bg-white rounded-lg border border-[#1C4633]/20 p-4 mb-6 shadow-sm">
          <form onSubmit={handleSearch} className="flex flex-wrap gap-4">
            <div className="flex-1 min-w-[200px]">
              <input
                type="text"
                placeholder="Search routes..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
              />
            </div>
            <select
              value={typeFilter === null ? 'all' : typeFilter.toString()}
              onChange={(e) => setTypeFilter(e.target.value === 'all' ? null : parseInt(e.target.value))}
              className="px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
            >
              <option value="all">All Types</option>
              <option value="1">Trips</option>
              <option value="2">Hiking</option>
            </select>
            <select
              value={difficultyFilter === null ? 'all' : difficultyFilter.toString()}
              onChange={(e) => setDifficultyFilter(e.target.value === 'all' ? null : parseInt(e.target.value))}
              className="px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
            >
              <option value="all">All Difficulties</option>
              <option value="1">Easy</option>
              <option value="2">Medium</option>
              <option value="3">Hard</option>
            </select>
            <button
              type="submit"
              className="px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors font-medium"
            >
              Search
            </button>
            {(typeFilter !== null || difficultyFilter !== null || searchQuery) && (
              <button
                type="button"
                onClick={() => {
                  setTypeFilter(null);
                  setDifficultyFilter(null);
                  setSearchQuery('');
                  loadRoutes();
                }}
                className="px-6 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition-colors font-medium"
              >
                Clear
              </button>
            )}
          </form>
        </div>

        {/* Routes Table */}
        <div className="bg-white rounded-lg border border-[#1C4633]/20 shadow-sm overflow-hidden">
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-50">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Route
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Type
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Difficulty
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Creator
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Statistics
                  </th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Distance / Elevation
                  </th>
                  <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-200">
                {routes.length === 0 ? (
                  <tr>
                    <td colSpan={7} className="px-6 py-12 text-center text-gray-500">
                      No routes found
                    </td>
                  </tr>
                ) : (
                  routes.map((route) => (
                    <tr key={route.travelPlanID} className="hover:bg-gray-50 transition-colors">
                      <td className="px-6 py-4">
                        <div>
                          <div className="text-sm font-medium text-gray-900">{route.title}</div>
                          <div className="text-sm text-gray-500 line-clamp-2">{route.description}</div>
                        </div>
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap">
                        <span className={`px-2 py-1 inline-flex text-xs leading-5 font-semibold rounded-full ${getTypeColor(route.type)}`}>
                          {getTypeLabel(route.type)}
                        </span>
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap">
                        <span className={`px-2 py-1 inline-flex text-xs leading-5 font-semibold rounded-full ${getDifficultyColor(route.difficulty)}`}>
                          {getDifficultyLabel(route.difficulty)}
                        </span>
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap">
                        <div className="text-sm text-gray-900">{route.creatorName || 'Unknown'}</div>
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                        <div className="flex flex-col gap-1">
                          <div className="flex items-center gap-1">
                            <svg className="w-4 h-4 text-yellow-500" fill="currentColor" viewBox="0 0 20 20">
                              <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                            </svg>
                            <span>{route.averageRating.toFixed(1)} ({route.totalRatings})</span>
                          </div>
                        </div>
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                        <div className="flex flex-col gap-1">
                          <div>{formatDistance(route.totalDistanceInMeters)}</div>
                          <div>{formatElevation(route.totalElevationGainInMeters)}</div>
                        </div>
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                        <button
                          onClick={() => handleDeleteClick(route)}
                          className="text-red-600 hover:text-red-800 transition-colors font-medium flex items-center gap-2 ml-auto"
                          disabled={isDeleting}
                        >
                          <svg
                            className="w-5 h-5"
                            fill="none"
                            stroke="currentColor"
                            viewBox="0 0 24 24"
                          >
                            <path
                              strokeLinecap="round"
                              strokeLinejoin="round"
                              strokeWidth={2}
                              d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"
                            />
                          </svg>
                          Delete
                        </button>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </div>
          </div>
        </div>
      </div>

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
