'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { groupsApi, GroupDto } from '@/lib/api/groups';
import Header from '@/app/components/Header';
import Link from 'next/link';

export default function GroupsManagementPage() {
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const router = useRouter();
  const [groups, setGroups] = useState<GroupDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (authLoading) return;

    const token = typeof window !== 'undefined' ? localStorage.getItem('auth_token') : null;
    if (!token || !isAuthenticated) {
      router.push('/login');
      return;
    }

    loadGroups();
  }, [isAuthenticated, authLoading, router]);

  const loadGroups = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const data = await groupsApi.getAll();
      setGroups(data);
    } catch (err: any) {
      console.error('Error loading groups:', err);
      setError('Failed to load groups. Please try again.');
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

  return (
    <div className="min-h-screen bg-[#F4F4F2]">
      <Header onSearch={() => {}} />
      
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="mb-6">
          <Link href="/admin" className="text-[#1C4633] hover:underline mb-4 inline-block">
            ← Back to Dashboard
          </Link>
          <h1 className="text-3xl font-bold text-[#1C4633] mb-2">Group Management</h1>
          <p className="text-gray-600">View and manage all activity groups</p>
        </div>

        {error && (
          <div className="bg-red-50 border border-red-200 rounded-lg p-4 mb-6">
            <p className="text-red-800">{error}</p>
          </div>
        )}

        {/* Groups Grid */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {groups.length === 0 ? (
            <div className="col-span-full text-center py-12 bg-white rounded-lg shadow-md">
              <p className="text-gray-600">No groups found.</p>
            </div>
          ) : (
            groups.map((group) => (
              <div
                key={group.groupID}
                className="bg-white rounded-lg shadow-md p-6 hover:shadow-lg transition-shadow"
              >
                <h3 className="text-xl font-semibold text-gray-900 mb-2">{group.name}</h3>
                <p className="text-gray-600 text-sm mb-4 line-clamp-2">{group.description}</p>
                
                <div className="space-y-2 mb-4">
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-500">Activity Type:</span>
                    <span className="text-gray-900">{group.activityTypeName || 'N/A'}</span>
                  </div>
                  <div className="flex justify-between text-sm">
                    <span className="text-gray-500">Members:</span>
                    <span className="text-gray-900">{group.memberCount}</span>
                  </div>
                </div>

                <Link
                  href={`/groups/${group.groupID}`}
                  className="block w-full text-center px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors"
                >
                  View Group
                </Link>
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
}

