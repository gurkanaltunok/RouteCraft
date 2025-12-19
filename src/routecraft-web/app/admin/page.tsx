'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { adminApi } from '@/lib/api/admin';
import Header from '@/app/components/Header';
import Link from 'next/link';

export default function AdminDashboardPage() {
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const router = useRouter();
  const [stats, setStats] = useState({
    pendingComments: 0,
    totalUsers: 0,
    totalRoutes: 0,
    totalGroups: 0,
    activeUsers: 0,
    totalComments: 0
  });
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    if (authLoading) return;

    const token = typeof window !== 'undefined' ? localStorage.getItem('auth_token') : null;
    if (!token || !isAuthenticated) {
      router.push('/login');
      return;
    }

    // Check admin role
    try {
      const parts = token.split('.');
      if (parts.length === 3) {
        let payload = parts[1];
        payload = payload.replace(/-/g, '+').replace(/_/g, '/');
        while (payload.length % 4) {
          payload += '=';
        }
        const decoded = JSON.parse(atob(payload));
        const roleClaim = decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
                         decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role'] ||
                         decoded.role;
        
        const hasAdminRole = Array.isArray(roleClaim) 
          ? roleClaim.includes('Admin') 
          : roleClaim === 'Admin';

        if (!hasAdminRole) {
          router.push('/');
          return;
        }
      }
    } catch (err) {
      console.error('Error checking admin role:', err);
      router.push('/');
      return;
    }

    // Load statistics
    loadStats();
  }, [isAuthenticated, authLoading, router]);

  const loadStats = async () => {
    try {
      setIsLoading(true);
      const statsData = await adminApi.getStats();
      setStats(statsData);
    } catch (err) {
      console.error('Error loading stats:', err);
    } finally {
      setIsLoading(false);
    }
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

  const adminMenuItems = [
    {
      title: 'Comment Moderation',
      description: 'Review and moderate pending comments',
      href: '/admin/comments',
      icon: '💬',
      color: 'bg-blue-500 hover:bg-blue-600'
    },
    {
      title: 'All Comments',
      description: 'View all comments (pending, approved, rejected)',
      href: '/admin/comments/all',
      icon: '📝',
      color: 'bg-purple-500 hover:bg-purple-600'
    },
    {
      title: 'User Management',
      description: 'Manage users, activate/deactivate accounts',
      href: '/admin/users',
      icon: '👥',
      color: 'bg-green-500 hover:bg-green-600'
    },
    {
      title: 'Route Management',
      description: 'View, edit, and delete travel routes',
      href: '/admin/routes',
      icon: '🗺️',
      color: 'bg-orange-500 hover:bg-orange-600'
    },
    {
      title: 'Group Management',
      description: 'Manage activity groups',
      href: '/admin/groups',
      icon: '👤',
      color: 'bg-pink-500 hover:bg-pink-600'
    }
  ];

  return (
    <div className="min-h-screen bg-[#F4F4F2]">
      <Header onSearch={() => {}} />
      
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="mb-8">
          <h1 className="text-4xl font-bold text-[#1C4633] mb-2">Admin Dashboard</h1>
          <p className="text-gray-600">Manage and moderate RouteCraft platform</p>
        </div>

        {/* Statistics Cards */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
          <div className="bg-white rounded-lg shadow-md p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium">Pending Comments</p>
                <p className="text-3xl font-bold text-[#1C4633] mt-2">{stats.pendingComments}</p>
              </div>
              <div className="text-4xl">💬</div>
            </div>
          </div>
          
          <div className="bg-white rounded-lg shadow-md p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium">Total Users</p>
                <p className="text-3xl font-bold text-[#1C4633] mt-2">{stats.totalUsers}</p>
                <p className="text-xs text-gray-500 mt-1">{stats.activeUsers} active</p>
              </div>
              <div className="text-4xl">👥</div>
            </div>
          </div>
          
          <div className="bg-white rounded-lg shadow-md p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium">Total Routes</p>
                <p className="text-3xl font-bold text-[#1C4633] mt-2">{stats.totalRoutes}</p>
              </div>
              <div className="text-4xl">🗺️</div>
            </div>
          </div>
          
          <div className="bg-white rounded-lg shadow-md p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium">Total Groups</p>
                <p className="text-3xl font-bold text-[#1C4633] mt-2">{stats.totalGroups}</p>
              </div>
              <div className="text-4xl">👤</div>
            </div>
          </div>
        </div>

        {/* Admin Menu */}
        <div className="bg-white rounded-lg shadow-md p-6">
          <h2 className="text-2xl font-bold text-[#1C4633] mb-6">Admin Tools</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {adminMenuItems.map((item) => (
              <Link
                key={item.href}
                href={item.href}
                className="block p-6 border-2 border-gray-200 rounded-lg hover:border-[#1C4633] transition-all hover:shadow-lg"
              >
                <div className="text-4xl mb-4">{item.icon}</div>
                <h3 className="text-xl font-semibold text-gray-800 mb-2">{item.title}</h3>
                <p className="text-gray-600 text-sm">{item.description}</p>
              </Link>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

