'use client';

import { useState, useEffect } from 'react';
import { useRouter, useParams } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import { groupsApi, GroupDto, UserGroupDto } from '@/lib/api/groups';
import { followApi, UserProfileSummaryDto } from '@/lib/api/follow';

export default function GroupDetailPage() {
  const { isAuthenticated, isLoading: authLoading, user } = useAuth();
  const { showToast } = useToast();
  const router = useRouter();
  const params = useParams();
  const groupId = parseInt(params.id as string);

  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [group, setGroup] = useState<GroupDto | null>(null);
  const [members, setMembers] = useState<UserGroupDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isAdmin, setIsAdmin] = useState(false);
  const [showAddMembersModal, setShowAddMembersModal] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [searchResults, setSearchResults] = useState<UserProfileSummaryDto[]>([]);
  const [isSearching, setIsSearching] = useState(false);

  // Auth check
  useEffect(() => {
    if (!authLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, authLoading, router]);

  // Load group details
  useEffect(() => {
    if (isAuthenticated && groupId) {
      loadGroupDetails();
    }
  }, [isAuthenticated, groupId]);

  const loadGroupDetails = async () => {
    try {
      setIsLoading(true);
      const [groupData, membersData] = await Promise.all([
        groupsApi.getById(groupId),
        groupsApi.getMembers(groupId)
      ]);
      
      setGroup(groupData);
      setMembers(membersData);
      
      // Check if current user is admin (first member is admin)
      if (membersData.length > 0 && user?.userId) {
        const firstMember = membersData[0];
        setIsAdmin(firstMember.userID === user.userId);
      }
    } catch (error: any) {
      console.error('Error loading group details:', error);
      showToast('An error occurred while loading group details', 'error');
      router.push('/groups');
    } finally {
      setIsLoading(false);
    }
  };

  const handleSearch = (query: string) => {
    // Search functionality can be added later
  };

  const handleBack = () => {
    router.push('/groups');
  };

  const handleLeaveGroup = async () => {
    try {
      await groupsApi.leave(groupId);
      showToast('Successfully left the group', 'success');
      router.push('/groups');
    } catch (error: any) {
      console.error('Error leaving group:', error);
      showToast(error.message || 'An error occurred while leaving the group', 'error');
    }
  };

  const handleJoinGroup = async () => {
    try {
      await groupsApi.join(groupId);
      showToast('Successfully joined the group', 'success');
      loadGroupDetails();
    } catch (error: any) {
      console.error('Error joining group:', error);
      showToast(error.message || 'An error occurred while joining the group', 'error');
    }
  };

  const handleSearchUsers = async () => {
    if (searchQuery.trim().length < 1) {
      showToast('Please enter at least 1 character to search', 'info');
      return;
    }
    
    setIsSearching(true);
    try {
      console.log('Searching for users with query:', searchQuery.trim());
      const results = await followApi.searchUsers(searchQuery.trim());
      console.log('Search results:', results);
      setSearchResults(results);
      
      if (results.length === 0) {
        showToast('No users found', 'info');
      }
    } catch (error: any) {
      console.error('Error searching users:', error);
      console.error('Error details:', JSON.stringify(error, null, 2));
      showToast(error.message || 'Error searching users', 'error');
      setSearchResults([]);
    } finally {
      setIsSearching(false);
    }
  };

  const handleInviteUser = async (userId: string) => {
    try {
      await groupsApi.invite(groupId, userId);
      showToast('Invitation sent successfully', 'success');
      setSearchQuery('');
      setSearchResults([]);
    } catch (error: any) {
      console.error('Error inviting user:', error);
      showToast(error.message || 'Error sending invitation', 'error');
    }
  };

  const isMember = members.some(m => m.userID === user?.userId);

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

  if (!isAuthenticated || !group) {
    return null;
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header onSearch={handleSearch} />

      <div className="flex flex-1 overflow-hidden">
        <Sidebar isOpen={sidebarOpen} onClose={() => setSidebarOpen(false)} />

        <main className="flex-1 lg:ml-64 transition-all duration-300 overflow-y-auto">
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            {/* Header with Back Button */}
            <div className="mb-8">
              <div className="flex items-center gap-4 mb-4">
                <button
                  onClick={handleBack}
                  className="flex items-center gap-2 px-4 py-2 text-[#1C4633] hover:bg-[#1C4633]/10 rounded-lg transition-colors"
                  aria-label="Go back"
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
                      d="M15 19l-7-7 7-7"
                    />
                  </svg>
                  <span className="font-medium">Back</span>
                </button>
              </div>
              <h1 className="text-3xl font-bold text-[#1C4633] mb-2">{group.name}</h1>
              {group.description && (
                <p className="text-gray-600 mb-4">{group.description}</p>
              )}
              <div className="flex items-center gap-4 text-sm text-gray-500">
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
                {group.activityTypeName && (
                  <span className="px-3 py-1 bg-[#1C4633]/10 text-[#1C4633] rounded-full">
                    {group.activityTypeName}
                  </span>
                )}
              </div>
            </div>

            {/* Admin Badge */}
            {isAdmin && (
              <div className="mb-6 p-4 bg-[#DA922B]/10 border border-[#DA922B] rounded-lg">
                <div className="flex items-center gap-2">
                  <svg
                    className="w-5 h-5 text-[#DA922B]"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M9 12l2 2 4-4M7.835 4.697a3.42 3.42 0 001.946-.806 3.42 3.42 0 014.438 0 3.42 3.42 0 001.946.806 3.42 3.42 0 013.138 3.138 3.42 3.42 0 00.806 1.946 3.42 3.42 0 010 4.438 3.42 3.42 0 00-.806 1.946 3.42 3.42 0 01-3.138 3.138 3.42 3.42 0 00-1.946.806 3.42 3.42 0 01-4.438 0 3.42 3.42 0 00-1.946-.806 3.42 3.42 0 01-3.138-3.138 3.42 3.42 0 00-.806-1.946 3.42 3.42 0 010-4.438 3.42 3.42 0 00.806-1.946 3.42 3.42 0 013.138-3.138z"
                    />
                  </svg>
                  <span className="font-semibold text-[#DA922B]">You are the administrator of this group</span>
                </div>
              </div>
            )}

            {/* Action Buttons */}
            <div className="mb-6 flex gap-4">
              {isAdmin && (
                <button
                  onClick={() => setShowAddMembersModal(true)}
                  className="px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 transition-colors font-medium"
                >
                  Add Members
                </button>
              )}
              {isMember ? (
                <button
                  onClick={handleLeaveGroup}
                  className="px-6 py-2 bg-red-500 text-white rounded-lg hover:bg-red-600 transition-colors font-medium"
                >
                  Leave Group
                </button>
              ) : (
                <button
                  onClick={handleJoinGroup}
                  className="px-6 py-2 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                >
                  Join Group
                </button>
              )}
            </div>

            {/* Members Section */}
            <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-6">
              <h2 className="text-2xl font-bold text-[#1C4633] mb-4">Members ({members.length})</h2>
              {members.length === 0 ? (
                <p className="text-gray-600">No members in this group yet.</p>
              ) : (
                <div className="space-y-4">
                  {members.map((member, index) => {
                    const isCurrentUser = member.userID === user?.userId;
                    const isMemberAdmin = index === 0; // First member is admin
                    
                    return (
                      <div
                        key={member.userID}
                        className={`flex items-center gap-4 p-4 rounded-lg ${
                          isCurrentUser ? 'bg-[#1C4633]/5 border-2 border-[#1C4633]' : 'bg-gray-50'
                        }`}
                      >
                        {/* Avatar */}
                        <div className="w-12 h-12 rounded-full bg-[#1C4633]/20 flex items-center justify-center overflow-hidden flex-shrink-0">
                          <span className="text-[#1C4633] text-lg font-bold">
                            {member.userName?.[0]?.toUpperCase() || 'U'}
                          </span>
                        </div>

                        {/* User Info */}
                        <div className="flex-1 min-w-0">
                          <div className="flex items-center gap-2">
                            <h3 className="font-semibold text-lg text-[#1C4633] truncate">
                              {member.userName}
                              {isCurrentUser && (
                                <span className="ml-2 text-sm text-gray-500">(You)</span>
                              )}
                            </h3>
                            {isMemberAdmin && (
                              <span className="px-2 py-1 bg-[#DA922B] text-white text-xs font-semibold rounded">
                                Admin
                              </span>
                            )}
                          </div>
                          {member.userEmail && (
                            <p className="text-sm text-gray-600 truncate">{member.userEmail}</p>
                          )}
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}
            </div>

            {/* Add Members Modal */}
            {showAddMembersModal && (
              <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
                <div className="bg-white rounded-xl shadow-xl max-w-2xl w-full mx-4 max-h-[80vh] overflow-y-auto">
                  <div className="p-6">
                    <div className="flex justify-between items-center mb-4">
                      <h2 className="text-2xl font-bold text-[#1C4633]">Add Members</h2>
                      <button
                        onClick={() => {
                          setShowAddMembersModal(false);
                          setSearchQuery('');
                          setSearchResults([]);
                        }}
                        className="text-gray-500 hover:text-gray-700"
                      >
                        <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
                        </svg>
                      </button>
                    </div>

                    {/* Search Bar */}
                    <div className="mb-4">
                      <input
                        type="text"
                        value={searchQuery}
                        onChange={(e) => setSearchQuery(e.target.value)}
                        onKeyDown={async (e) => {
                          if (e.key === 'Enter' && searchQuery.trim().length >= 1) {
                            await handleSearchUsers();
                          }
                        }}
                        placeholder="Search by username or email..."
                        className="w-full px-4 py-3 border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none"
                      />
                      <button
                        onClick={handleSearchUsers}
                        disabled={searchQuery.trim().length < 1 || isSearching}
                        className="mt-2 w-full px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:opacity-50 disabled:cursor-not-allowed"
                      >
                        {isSearching ? 'Searching...' : 'Search'}
                      </button>
                    </div>

                    {/* Search Results */}
                    {searchResults.length > 0 && (
                      <div className="space-y-2">
                        <h3 className="font-semibold text-gray-700">Search Results:</h3>
                        {searchResults
                          .filter(u => !members.some(m => m.userID === u.userId))
                          .map((user) => (
                            <div
                              key={user.userId}
                              className="flex items-center justify-between p-3 bg-gray-50 rounded-lg"
                            >
                              <div className="flex items-center gap-3">
                                <div className="w-10 h-10 rounded-full bg-[#1C4633]/20 flex items-center justify-center">
                                  <span className="text-[#1C4633] font-bold">
                                    {user.userName[0]?.toUpperCase() || 'U'}
                                  </span>
                                </div>
                                <div>
                                  <p className="font-medium text-gray-900">{user.userName}</p>
                                  <p className="text-sm text-gray-500">{user.email}</p>
                                </div>
                              </div>
                              <button
                                onClick={() => handleInviteUser(user.userId)}
                                className="px-4 py-2 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 text-sm font-medium"
                              >
                                Invite
                              </button>
                            </div>
                          ))}
                      </div>
                    )}

                    {searchQuery.trim().length >= 1 && searchResults.length === 0 && !isSearching && (
                      <p className="text-gray-500 text-center py-4">No users found. Try a different search term.</p>
                    )}
                  </div>
                </div>
              </div>
            )}
          </div>
        </main>
      </div>
    </div>
  );
}

