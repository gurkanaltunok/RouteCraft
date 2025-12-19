'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import { groupsApi, GroupDto, CreateGroupDto, activityTypesApi, ActivityTypeDto } from '@/lib/api/groups';

export default function GroupsPage() {
  const { isAuthenticated, isLoading: authLoading, user } = useAuth();
  const { showToast } = useToast();
  const router = useRouter();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [groups, setGroups] = useState<GroupDto[]>([]);
  const [userGroups, setUserGroups] = useState<GroupDto[]>([]);
  const [activityTypes, setActivityTypes] = useState<ActivityTypeDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [showCreateGroupModal, setShowCreateGroupModal] = useState(false);
  const [groupForm, setGroupForm] = useState<CreateGroupDto>({
    name: '',
    description: '',
    activityTypeID: 0,
  });
  const [isCreatingGroup, setIsCreatingGroup] = useState(false);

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
      
      // Load user's groups (groups where user is a member)
      await loadUserGroups();
      
      // Load activity types
      await loadActivityTypes();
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

  const loadUserGroups = async () => {
    try {
      const userGroupsList = await groupsApi.getMyGroups();
      setUserGroups(userGroupsList);
    } catch (error) {
      console.error('Error loading user groups:', error);
      setUserGroups([]);
    }
  };

  const loadActivityTypes = async () => {
    try {
      const types = await activityTypesApi.getAll();
      console.log('Activity types loaded:', types);
      setActivityTypes(types);
      if (types.length === 0) {
        showToast('No activity types available. Please contact administrator.', 'warning');
      }
    } catch (error) {
      console.error('Error loading activity types:', error);
      showToast('Failed to load activity types. Please try again.', 'error');
      setActivityTypes([]);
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

  const handleCreateGroup = async () => {
    if (!groupForm.name.trim() || !groupForm.activityTypeID) {
      showToast('Please fill in all required fields', 'error');
      return;
    }

    try {
      setIsCreatingGroup(true);
      const newGroup = await groupsApi.create(groupForm);
      showToast('Group created successfully', 'success');
      setShowCreateGroupModal(false);
      setGroupForm({
        name: '',
        description: '',
        activityTypeID: 0,
      });
      // Reload groups (creator is automatically added as member)
      await loadGroups();
    } catch (error: any) {
      console.error('Error creating group:', error);
      showToast(error.message || 'Error creating group', 'error');
    } finally {
      setIsCreatingGroup(false);
    }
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
            {/* Header */}
            <div className="mb-8">
              <div className="flex justify-between items-center mb-4">
                <h1 className="text-3xl font-bold text-[#1C4633]">Explore Groups</h1>
                <button
                  onClick={() => setShowCreateGroupModal(true)}
                  className="px-6 py-2 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                >
                  Create Group
                </button>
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

      {/* Create Group Modal */}
      {showCreateGroupModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-xl shadow-xl max-w-2xl w-full mx-4 max-h-[90vh] overflow-y-auto">
            <div className="p-6">
              <div className="flex justify-between items-center mb-4">
                <h2 className="text-2xl font-bold text-[#1C4633]">Create Group</h2>
                <button
                  onClick={() => {
                    setShowCreateGroupModal(false);
                    setGroupForm({
                      name: '',
                      description: '',
                      activityTypeID: 0,
                    });
                  }}
                  className="text-gray-500 hover:text-gray-700"
                >
                  <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
                  </svg>
                </button>
              </div>

              <div className="space-y-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Group Name <span className="text-red-500">*</span>
                  </label>
                  <input
                    type="text"
                    value={groupForm.name}
                    onChange={(e) => setGroupForm({ ...groupForm, name: e.target.value })}
                    placeholder="Enter group name"
                    className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                    required
                  />
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Description
                  </label>
                  <textarea
                    value={groupForm.description}
                    onChange={(e) => setGroupForm({ ...groupForm, description: e.target.value })}
                    placeholder="Enter group description"
                    rows={4}
                    className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                  />
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-1">
                    Activity Type <span className="text-red-500">*</span>
                  </label>
                  {activityTypes.length === 0 ? (
                    <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-3">
                      <p className="text-yellow-800 text-sm">
                        Loading activity types... If this persists, please refresh the page.
                      </p>
                    </div>
                  ) : (
                    <select
                      value={groupForm.activityTypeID}
                      onChange={(e) => setGroupForm({ ...groupForm, activityTypeID: parseInt(e.target.value) })}
                      className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                      required
                    >
                      <option value={0}>Select an activity type...</option>
                      {activityTypes.map((type) => (
                        <option key={type.activityTypeID} value={type.activityTypeID}>
                          {type.name}
                        </option>
                      ))}
                    </select>
                  )}
                </div>

                <div className="flex gap-4 pt-4">
                  <button
                    onClick={handleCreateGroup}
                    disabled={isCreatingGroup}
                    className="flex-1 px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:opacity-50 disabled:cursor-not-allowed transition-colors font-medium"
                  >
                    {isCreatingGroup ? 'Creating...' : 'Create Group'}
                  </button>
                  <button
                    onClick={() => {
                      setShowCreateGroupModal(false);
                      setGroupForm({
                        name: '',
                        description: '',
                        activityTypeID: 0,
                      });
                    }}
                    className="px-6 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition-colors font-medium"
                  >
                    Cancel
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

