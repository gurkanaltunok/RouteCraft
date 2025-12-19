'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';
import Header from '@/app/components/Header';
import Link from 'next/link';

export default function RoutesManagementPage() {
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const router = useRouter();
  const [routes, setRoutes] = useState<TravelPlanDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (authLoading) return;

    const token = typeof window !== 'undefined' ? localStorage.getItem('auth_token') : null;
    if (!token || !isAuthenticated) {
      router.push('/login');
      return;
    }

    loadRoutes();
  }, [isAuthenticated, authLoading, router]);

  const loadRoutes = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const data = await travelPlansApi.getAll();
      setRoutes(data);
    } catch (err: any) {
      console.error('Error loading routes:', err);
      setError('Failed to load routes. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  const formatDistance = (meters: number | null) => {
    if (!meters) return 'N/A';
    if (meters < 1000) return `${meters.toFixed(0)} m`;
    return `${(meters / 1000).toFixed(2)} km`;
  };

  const formatElevation = (meters: number | null) => {
    if (!meters) return 'N/A';
    return `${meters.toFixed(0)} m`;
  };

  if (authLoading || isLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2]">
        <Header onSearch={() => {}} />
        <div className="flex items-center justify-center min-h-[80vh]">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633]"></div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2]">
      <Header onSearch={() => {}} />
      
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="mb-6">
          <Link href="/admin" className="text-[#1C4633] hover:underline mb-4 inline-block">
            ← Back to Dashboard
          </Link>
          <h1 className="text-3xl font-bold text-[#1C4633] mb-2">Route Management</h1>
          <p className="text-gray-600">View and manage all travel routes</p>
        </div>

        {error && (
          <div className="bg-red-50 border border-red-200 rounded-lg p-4 mb-6">
            <p className="text-red-800">{error}</p>
          </div>
        )}

        {/* Routes Grid */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {routes.length === 0 ? (
            <div className="col-span-full text-center py-12 bg-white rounded-lg shadow-md">
              <p className="text-gray-600">No routes found.</p>
            </div>
          ) : (
            routes.map((route) => (
              <div
                key={route.travelPlanID}
                className="bg-white rounded-lg shadow-md p-6 hover:shadow-lg transition-shadow"
              >
                <h3 className="text-xl font-semibold text-gray-900 mb-2">{route.title}</h3>
                <p className="text-gray-600 text-sm mb-4 line-clamp-2">{route.description}</p>
                
                <div className="space-y-2 mb-4">
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-500">Creator:</span>
                    <span className="text-gray-900">{route.creatorName}</span>
                  </div>
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-500">Distance:</span>
                    <span className="text-gray-900">{formatDistance(route.totalDistanceInMeters)}</span>
                  </div>
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-500">Elevation:</span>
                    <span className="text-gray-900">{formatElevation(route.totalElevationGainInMeters)}</span>
                  </div>
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-500">Rating:</span>
                    <span className="text-gray-900">
                      {route.averageRating > 0 
                        ? `${route.averageRating.toFixed(1)} (${route.totalRatings})` 
                        : 'No ratings'}
                    </span>
                  </div>
                </div>

                <Link
                  href={`/routes/${route.travelPlanID}`}
                  className="block w-full text-center px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors"
                >
                  View Route
                </Link>
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
}

