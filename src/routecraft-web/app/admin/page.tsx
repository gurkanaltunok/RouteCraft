'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { adminApi, AdminStatsDto } from '@/lib/api/admin';
import Header from '@/app/components/Header';
import AdminSidebar from '@/app/components/AdminSidebar';

export default function AdminDashboardPage() {
  const { isAuthenticated, isLoading: authLoading, isAdmin } = useAuth();
  const router = useRouter();
  const [stats, setStats] = useState<AdminStatsDto>({
    pendingComments: 0,
    totalUsers: 0,
    totalRoutes: 0,
    totalGroups: 0,
    activeUsers: 0,
    totalComments: 0,
    verifiedUsers: 0,
    inactiveUsers: 0,
    approvedComments: 0,
    rejectedComments: 0,
    tripRoutes: 0,
    hikingRoutes: 0,
    totalRatings: 0,
    averageRating: 0,
    totalGroupMembers: 0,
  });
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (authLoading) return;

    if (!isAuthenticated) {
      router.push('/login');
      return;
    }

    if (!isAdmin) {
      setError('You do not have permission to access this page.');
      return;
    }

    loadStats();
  }, [isAuthenticated, authLoading, isAdmin, router]);

  const loadStats = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const statsData = await adminApi.getStats();
      setStats(statsData);
    } catch (err: any) {
      console.error('Error loading stats:', err);
      if (err.status === 403) {
        setError('You do not have permission to access the admin panel.');
      } else {
        setError('Failed to load admin statistics. Please try again.');
      }
    } finally {
      setIsLoading(false);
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
                onClick={() => router.push('/')}
                className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors"
              >
                Go to Home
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
        <div className="mb-8">
          <h1 className="text-4xl font-bold text-[#1C4633] mb-2">Statistics Dashboard</h1>
          <p className="text-gray-600">Overview of RouteCraft platform statistics</p>
        </div>

        {/* Statistics Cards - User Statistics */}
        <div className="mb-8">
          <h2 className="text-2xl font-bold text-[#1C4633] mb-4">User Statistics</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
                      d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Total Users</p>
                <p className="text-3xl font-bold text-[#1C4633]">{stats.totalUsers ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
                      d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Active Users</p>
                <p className="text-3xl font-bold text-green-600">{stats.activeUsers ?? 0}</p>
                <p className="text-xs text-gray-500 mt-1">{stats.inactiveUsers ?? 0} inactive</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
                      d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Verified Users</p>
                <p className="text-3xl font-bold text-blue-600">{stats.verifiedUsers}</p>
                <p className="text-xs text-gray-500 mt-1">{stats.totalUsers - stats.verifiedUsers} unverified</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
                <div className="p-3 bg-red-100 rounded-lg">
                  <svg
                    className="w-8 h-8 text-red-600"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Inactive Users</p>
                <p className="text-3xl font-bold text-red-600">{stats.inactiveUsers ?? 0}</p>
              </div>
            </div>
          </div>
        </div>

        {/* Statistics Cards - Route Statistics */}
        <div className="mb-8">
          <h2 className="text-2xl font-bold text-[#1C4633] mb-4">Route Statistics</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Total Routes</p>
                <p className="text-3xl font-bold text-[#1C4633]">{stats.totalRoutes ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Trip Routes</p>
                <p className="text-3xl font-bold text-blue-600">{stats.tripRoutes ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Hiking Routes</p>
                <p className="text-3xl font-bold text-green-600">{stats.hikingRoutes ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Average Rating</p>
                <p className="text-3xl font-bold text-[#DA922B]">{(stats.averageRating ?? 0).toFixed(1)}</p>
                <p className="text-xs text-gray-500 mt-1">{stats.totalRatings ?? 0} total ratings</p>
              </div>
            </div>
          </div>
        </div>

        {/* Statistics Cards - Comment Statistics */}
        <div className="mb-8">
          <h2 className="text-2xl font-bold text-[#1C4633] mb-4">Comment Statistics</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
                <div className="p-3 bg-gray-100 rounded-lg">
                  <svg
                    className="w-8 h-8 text-gray-600"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M8 10h.01M12 10h.01M16 10h.01M9 16H5a2 2 0 01-2-2V6a2 2 0 012-2h14a2 2 0 012 2v8a2 2 0 01-2 2h-5l-5 5v-5z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Total Comments</p>
                <p className="text-3xl font-bold text-[#1C4633]">{stats.totalComments ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
                      d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Pending Comments</p>
                <p className="text-3xl font-bold text-yellow-600">{stats.pendingComments ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
                      d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Approved Comments</p>
                <p className="text-3xl font-bold text-green-600">{stats.approvedComments ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
                <div className="p-3 bg-red-100 rounded-lg">
                  <svg
                    className="w-8 h-8 text-red-600"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Rejected Comments</p>
                <p className="text-3xl font-bold text-red-600">{stats.rejectedComments ?? 0}</p>
              </div>
            </div>
          </div>
        </div>

        {/* Statistics Cards - Group Statistics */}
        <div>
          <h2 className="text-2xl font-bold text-[#1C4633] mb-4">Group Statistics</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
                <div className="p-3 bg-purple-100 rounded-lg">
                  <svg
                    className="w-8 h-8 text-purple-600"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Total Groups</p>
                <p className="text-3xl font-bold text-[#1C4633]">{stats.totalGroups ?? 0}</p>
              </div>
            </div>

            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow">
              <div className="flex items-center justify-between mb-4">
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
                      d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z"
                    />
                  </svg>
                </div>
              </div>
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Total Group Members</p>
                <p className="text-3xl font-bold text-blue-600">{stats.totalGroupMembers ?? 0}</p>
                <p className="text-xs text-gray-500 mt-1">
                  {(stats.totalGroups ?? 0) > 0 ? ((stats.totalGroupMembers ?? 0) / (stats.totalGroups ?? 1)).toFixed(1) : 0} avg per group
                </p>
              </div>
            </div>
          </div>
        </div>

          </div>
        </div>
      </div>
    </div>
  );
}
