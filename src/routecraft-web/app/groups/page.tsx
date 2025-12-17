'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import { groupsApi, GroupDto } from '@/lib/api/groups';

export default function GroupsPage() {
  const { isAuthenticated, isLoading: authLoading, user } = useAuth();
  const { showToast } = useToast();
  const router = useRouter();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [groups, setGroups] = useState<GroupDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  // Auth check
  useEffect(() => {
    if (!authLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, authLoading, router]);

  // Load groups
  useEffect(() => {
    if (isAuthenticated) {
      loadGroups();
    }
  }, [isAuthenticated]);

  const loadGroups = async () => {
    try {
      setIsLoading(true);
      console.log('Loading groups...');
      const allGroups = await groupsApi.getAll();
      console.log('Groups loaded successfully:', allGroups);
      setGroups(allGroups);
    } catch (error: any) {
      console.error('=== ERROR LOADING GROUPS ===');
      console.error('Error object:', error);
      console.error('Error message:', error.message);
      console.error('Error status:', error.status);
      console.error('Error response:', error.response);
      console.error('Full error:', JSON.stringify(error, Object.getOwnPropertyNames(error), 2));
      
      let errorMessage = 'An error occurred while loading groups';
      if (error.message) {
        errorMessage = error.message;
      } else if (error.response?.data?.message) {
        errorMessage = error.response.data.message;
      } else if (error.response?.data?.error) {
        errorMessage = error.response.data.error;
      }
      
      showToast(errorMessage, 'error');
      setGroups([]);
    } finally {
      setIsLoading(false);
    }
  };

  const handleSearch = (query: string) => {
    // Search functionality can be added later
  };

  const handleJoinGroup = async (groupId: number) => {
    try {
      await groupsApi.join(groupId);
      showToast('Successfully joined the group', 'success');
      loadGroups(); // Refresh groups to update member count
    } catch (error: any) {
      console.error('Error joining group:', error);
      showToast(error.message || 'An error occurred while joining the group', 'error');
    }
  };

  const handleLeaveGroup = async (groupId: number) => {
    try {
      await groupsApi.leave(groupId);
      showToast('Successfully left the group', 'success');
      loadGroups(); // Refresh groups to update member count
    } catch (error: any) {
      console.error('Error leaving group:', error);
      showToast(error.message || 'An error occurred while leaving the group', 'error');
    }
  };

  const handleViewGroup = (groupId: number) => {
    router.push(`/groups/${groupId}`);
  };

  // Loading state
  if (authLoading || isLoading) {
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
          <div className="p-4 md:p-6">
            {/* Page Header / Toolbar */}
            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-4 md:p-6 mb-6 shadow-sm">
              <div className="flex flex-col gap-6">
                {/* Page Title */}
                <h1 className="text-3xl font-bold text-[#1C4633]">Explore Groups</h1>
              </div>
            </div>

            {/* Groups Grid */}
            {groups.length === 0 ? (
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
                    d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"
                  />
                </svg>
                <h3 className="text-xl font-semibold text-gray-700 mb-2">No groups found</h3>
                <p className="text-gray-500">There are no groups available at the moment.</p>
              </div>
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
                {groups.map((group) => (
                  <div
                    key={group.groupID}
                    className="bg-white rounded-lg border border-[#1C4633]/20 overflow-hidden hover:shadow-lg transition-all duration-200 cursor-pointer group"
                    onClick={() => handleViewGroup(group.groupID)}
                  >
                    {/* Group Image/Icon Placeholder */}
                    <div className="relative w-full h-40 bg-[#F4F4F2] overflow-hidden">
                      <div className="w-full h-full flex items-center justify-center">
                        <svg
                          width="60"
                          height="60"
                          viewBox="0 0 24 24"
                          fill="none"
                          stroke="#1C4633"
                          strokeWidth="2"
                          className="opacity-60"
                        >
                          <path
                            strokeLinecap="round"
                            strokeLinejoin="round"
                            d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"
                          />
                        </svg>
                      </div>
                    </div>

                    {/* Group Info */}
                    <div className="p-4">
                      <h3 className="text-lg font-bold text-gray-900 mb-2 line-clamp-1">{group.name}</h3>
                      {group.description && (
                        <p className="text-gray-600 text-sm mb-3 line-clamp-2">
                          {group.description}
                        </p>
                      )}
                      
                      {/* Tags */}
                      <div className="flex flex-wrap gap-2 mb-3">
                        {group.activityTypeName && (
                          <span className="px-2 py-1 bg-gray-100 text-gray-700 rounded-full text-xs font-medium">
                            {group.activityTypeName}
                          </span>
                        )}
                      </div>

                      {/* Details */}
                      <div className="flex items-center justify-between text-sm text-gray-500">
                        <span className="flex items-center gap-1">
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
                              d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"
                            />
                          </svg>
                          {group.memberCount} members
                        </span>
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        </main>
      </div>
    </div>
  );
}

