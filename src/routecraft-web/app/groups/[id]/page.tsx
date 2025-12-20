'use client';

import { useState, useEffect } from 'react';
import { useRouter, useParams } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import { groupsApi, GroupDto, UserGroupDto } from '@/lib/api/groups';
import { followApi, UserProfileSummaryDto } from '@/lib/api/follow';
import { groupEventsApi, GroupEventDto, CreateGroupEventDto } from '@/lib/api/groupEvents';

export default function GroupDetailPage() {
  const { isAuthenticated, isLoading: authLoading, user } = useAuth();
  const { showToast } = useToast();
  const router = useRouter();
  const params = useParams();
  const groupId = parseInt(params.id as string);

  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [group, setGroup] = useState<GroupDto | null>(null);
  const [members, setMembers] = useState<UserGroupDto[]>([]);
  const [events, setEvents] = useState<GroupEventDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isAdmin, setIsAdmin] = useState(false);
  const [showAddMembersModal, setShowAddMembersModal] = useState(false);
  const [showCreateEventModal, setShowCreateEventModal] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [searchResults, setSearchResults] = useState<UserProfileSummaryDto[]>([]);
  const [isSearching, setIsSearching] = useState(false);
  
  // Create event form state
  const [eventForm, setEventForm] = useState<CreateGroupEventDto>({
    groupID: groupId,
    title: '',
    description: '',
    eventDate: '',
    endDate: null,
    location: null,
    latitude: null,
    longitude: null,
    maxParticipants: null,
  });
  const [isCreatingEvent, setIsCreatingEvent] = useState(false);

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
      setEventForm(prev => ({ ...prev, groupID: groupId }));
    }
  }, [isAuthenticated, groupId]);

  const loadGroupDetails = async () => {
    try {
      setIsLoading(true);
      const [groupData, membersData, eventsData] = await Promise.all([
        groupsApi.getById(groupId),
        groupsApi.getMembers(groupId),
        groupEventsApi.getGroupEvents(groupId).catch(() => []) // Load events, but don't fail if error
      ]);
      
      setGroup(groupData);
      setMembers(membersData);
      setEvents(eventsData);
      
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

  const handleCreateEvent = async () => {
    if (!eventForm.title.trim() || !eventForm.eventDate) {
      showToast('Please fill in all required fields', 'error');
      return;
    }

    try {
      setIsCreatingEvent(true);
      await groupEventsApi.createEvent({
        ...eventForm,
        groupID: groupId,
      });
      showToast('Event created successfully', 'success');
      setShowCreateEventModal(false);
      setEventForm({
        groupID: groupId,
        title: '',
        description: '',
        eventDate: '',
        endDate: null,
        location: null,
        latitude: null,
        longitude: null,
        maxParticipants: null,
      });
      loadGroupDetails();
    } catch (error: any) {
      console.error('Error creating event:', error);
      showToast(error.message || 'Error creating event', 'error');
    } finally {
      setIsCreatingEvent(false);
    }
  };

  const handleJoinEvent = async (eventId: number) => {
    try {
      await groupEventsApi.joinEvent(eventId);
      showToast('Successfully joined the event', 'success');
      loadGroupDetails();
    } catch (error: any) {
      console.error('Error joining event:', error);
      showToast(error.message || 'Error joining event', 'error');
    }
  };

  const handleLeaveEvent = async (eventId: number) => {
    try {
      await groupEventsApi.leaveEvent(eventId);
      showToast('Successfully left the event', 'success');
      loadGroupDetails();
    } catch (error: any) {
      console.error('Error leaving event:', error);
      showToast(error.message || 'Error leaving event', 'error');
    }
  };

  const formatDate = (dateString: string) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
      timeZone: 'Europe/Istanbul', // GMT+2
    });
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

            {/* Events Section */}
            <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-6 mb-6">
              <div className="flex justify-between items-center mb-4">
                <h2 className="text-2xl font-bold text-[#1C4633]">Events ({events.length})</h2>
                {isMember && (
                  <button
                    onClick={() => setShowCreateEventModal(true)}
                    className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 transition-colors font-medium flex items-center gap-2"
                  >
                    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
                    </svg>
                    Create Event
                  </button>
                )}
              </div>
              
              {events.length === 0 ? (
                <p className="text-gray-600">No events scheduled yet.</p>
              ) : (
                <div className="space-y-4">
                  {events.map((event) => (
                    <div
                      key={event.groupEventID}
                      className="border border-gray-200 rounded-lg p-4 hover:shadow-md transition-shadow"
                    >
                      <div className="flex justify-between items-start mb-2">
                        <div className="flex-1">
                          <h3 className="text-xl font-semibold text-[#1C4633] mb-1">{event.title}</h3>
                          {event.description && (
                            <p className="text-gray-600 mb-2">{event.description}</p>
                          )}
                          <div className="space-y-1 text-sm text-gray-600">
                            <div className="flex items-center gap-2">
                              <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                              </svg>
                              <span>{formatDate(event.eventDate)}</span>
                              {event.endDate && (
                                <span> - {formatDate(event.endDate)}</span>
                              )}
                            </div>
                            {event.location && (
                              <div className="flex items-center gap-2">
                                <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
                                </svg>
                                <span>{event.location}</span>
                              </div>
                            )}
                            <div className="flex items-center gap-2">
                              <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
                              </svg>
                              <span>
                                {event.currentParticipants}
                                {event.maxParticipants ? ` / ${event.maxParticipants}` : ''} participants
                              </span>
                            </div>
                            <div className="text-xs text-gray-500">
                              Created by {event.createdByUserName}
                            </div>
                          </div>
                        </div>
                        {isMember && (
                          <div className="ml-4">
                            {event.isUserParticipating ? (
                              <button
                                onClick={() => handleLeaveEvent(event.groupEventID)}
                                className="px-4 py-2 bg-red-500 text-white rounded-lg hover:bg-red-600 transition-colors text-sm font-medium"
                              >
                                Leave
                              </button>
                            ) : (
                              <button
                                onClick={() => handleJoinEvent(event.groupEventID)}
                                disabled={event.maxParticipants !== null && event.currentParticipants >= event.maxParticipants}
                                className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:opacity-50 disabled:cursor-not-allowed transition-colors text-sm font-medium"
                              >
                                Join
                              </button>
                            )}
                          </div>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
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

            {/* Create Event Modal */}
            {showCreateEventModal && (
              <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
                <div className="bg-white rounded-xl shadow-xl max-w-2xl w-full mx-4 max-h-[90vh] overflow-y-auto">
                  <div className="p-6">
                    <div className="flex justify-between items-center mb-4">
                      <h2 className="text-2xl font-bold text-[#1C4633]">Create Event</h2>
                      <button
                        onClick={() => {
                          setShowCreateEventModal(false);
                          setEventForm({
                            groupID: groupId,
                            title: '',
                            description: '',
                            eventDate: '',
                            endDate: null,
                            location: null,
                            latitude: null,
                            longitude: null,
                            maxParticipants: null,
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
                          Title <span className="text-red-500">*</span>
                        </label>
                        <input
                          type="text"
                          value={eventForm.title}
                          onChange={(e) => setEventForm({ ...eventForm, title: e.target.value })}
                          placeholder="Event title"
                          className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                          required
                        />
                      </div>

                      <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                          Description
                        </label>
                        <textarea
                          value={eventForm.description}
                          onChange={(e) => setEventForm({ ...eventForm, description: e.target.value })}
                          placeholder="Event description"
                          rows={4}
                          className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                        />
                      </div>

                      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                        <div>
                          <label className="block text-sm font-medium text-gray-700 mb-1">
                            Event Date <span className="text-red-500">*</span>
                          </label>
                          <input
                            type="datetime-local"
                            value={eventForm.eventDate}
                            onChange={(e) => setEventForm({ ...eventForm, eventDate: e.target.value })}
                            className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                            required
                          />
                        </div>

                        <div>
                          <label className="block text-sm font-medium text-gray-700 mb-1">
                            End Date (Optional)
                          </label>
                          <input
                            type="datetime-local"
                            value={eventForm.endDate || ''}
                            onChange={(e) => setEventForm({ ...eventForm, endDate: e.target.value || null })}
                            className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                          />
                        </div>
                      </div>

                      <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                          Location
                        </label>
                        <input
                          type="text"
                          value={eventForm.location || ''}
                          onChange={(e) => setEventForm({ ...eventForm, location: e.target.value || null })}
                          placeholder="Event location"
                          className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                        />
                      </div>

                      <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                          Max Participants (Optional)
                        </label>
                        <input
                          type="number"
                          value={eventForm.maxParticipants || ''}
                          onChange={(e) => setEventForm({ ...eventForm, maxParticipants: e.target.value ? parseInt(e.target.value) : null })}
                          placeholder="Leave empty for unlimited"
                          min="1"
                          className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
                        />
                      </div>

                      <div className="flex gap-4 pt-4">
                        <button
                          onClick={handleCreateEvent}
                          disabled={isCreatingEvent}
                          className="flex-1 px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:opacity-50 disabled:cursor-not-allowed transition-colors font-medium"
                        >
                          {isCreatingEvent ? 'Creating...' : 'Create Event'}
                        </button>
                        <button
                          onClick={() => {
                            setShowCreateEventModal(false);
                            setEventForm({
                              groupID: groupId,
                              title: '',
                              description: '',
                              eventDate: '',
                              endDate: null,
                              location: null,
                              latitude: null,
                              longitude: null,
                              maxParticipants: null,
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
        </main>
      </div>
    </div>
  );
}

