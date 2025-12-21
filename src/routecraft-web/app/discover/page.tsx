'use client';

import React, { useState, useEffect, useCallback } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { followApi, UserProfileSummaryDto } from '@/lib/api/follow';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import TravelPlanCard from '@/app/components/TravelPlanCard';

export default function DiscoverPage() {
  const router = useRouter();
  const { user: currentUser, isAuthenticated, isLoading: authLoading } = useAuth();
  const { showToast } = useToast();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  
  // User search state
  const [searchTerm, setSearchTerm] = useState('');
  const [users, setUsers] = useState<UserProfileSummaryDto[]>([]);
  const [isLoadingUsers, setIsLoadingUsers] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [searchTimeout, setSearchTimeout] = useState<NodeJS.Timeout | null>(null);
  
  // Feed state
  const [travelPlans, setTravelPlans] = useState<TravelPlanDto[]>([]);
  const [isLoadingFeed, setIsLoadingFeed] = useState(true);
  const [hasMore, setHasMore] = useState(true);
  const [skip, setSkip] = useState(0);
  const take = 20;

  const loadFeed = useCallback(async (currentSkip: number = 0) => {
    if (!isAuthenticated) return;

    setIsLoadingFeed(true);
    try {
      const plans = await travelPlansApi.getFeed(currentSkip, take);
      if (plans.length < take) {
        setHasMore(false);
      }
      if (currentSkip === 0) {
        setTravelPlans(plans);
      } else {
        setTravelPlans((prev) => [...prev, ...plans]);
      }
    } catch (error: any) {
      console.error('Error loading feed:', error);
      // Don't show error toast for 401 - user might not be authenticated
      if (error?.status !== 401) {
        showToast('An error occurred while loading feed', 'error');
      }
    } finally {
      setIsLoadingFeed(false);
    }
  }, [isAuthenticated, showToast]);

  const searchUsers = useCallback(async (term: string) => {
    if (term.trim().length < 2) return;

    setIsLoadingUsers(true);
    setError(null);
    try {
      const results = await followApi.searchUsers(term.trim());
      setUsers(results);
      if (results.length === 0) {
        setError('No users found matching your search.');
      }
    } catch (error: any) {
      console.error('Error searching users:', error);
      const errorMessage = error?.message || 'Failed to search users. Please try again.';
      setError(errorMessage);
      // Don't show toast for anonymous users searching
      if (isAuthenticated) {
        showToast(errorMessage, 'error');
      }
      setUsers([]);
    } finally {
      setIsLoadingUsers(false);
    }
  }, [isAuthenticated, showToast]);

  useEffect(() => {
    if (!authLoading && isAuthenticated) {
      loadFeed(0);
    } else if (!authLoading && !isAuthenticated) {
      setIsLoadingFeed(false);
    }
  }, [isAuthenticated, authLoading, loadFeed]);

  useEffect(() => {
    // Debounce search
    if (searchTimeout) {
      clearTimeout(searchTimeout);
    }

    if (searchTerm.trim().length >= 2) {
      const timeout = setTimeout(() => {
        searchUsers(searchTerm);
      }, 300);
      setSearchTimeout(timeout);
    } else {
      setUsers([]);
      setError(null);
    }

    return () => {
      if (searchTimeout) {
        clearTimeout(searchTimeout);
      }
    };
  }, [searchTerm, isAuthenticated, searchUsers]);

  const loadMore = () => {
    if (!isLoadingFeed && hasMore) {
      const newSkip = skip + take;
      setSkip(newSkip);
      loadFeed(newSkip);
    }
  };

  useEffect(() => {
    if (skip > 0 && !isLoadingFeed) {
      loadFeed(skip);
    }
  }, [skip, loadFeed, isLoadingFeed]);

  const handleUserClick = (userId: string) => {
    router.push(`/profile/${userId}`);
  };

  const handleSearch = (query: string) => {
    setSearchTerm(query);
  };



  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header onSearch={handleSearch} />

      <div className="flex flex-1 overflow-hidden">
        <Sidebar isOpen={sidebarOpen} onClose={() => setSidebarOpen(false)} />

        <main className="flex-1 lg:ml-64 transition-all duration-300 overflow-y-auto" style={{ minHeight: 'calc(100vh - 4rem)' }}>
          <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            {/* Page Header */}
            <div className="mb-8">
              <h1 className="text-3xl font-bold text-[#1C4633] mb-2">Discover</h1>
              <p className="text-gray-600">Find users and explore activities from people you follow</p>
            </div>

            {/* Discover Users Section */}
            <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-6 mb-8">
              <h2 className="text-xl font-semibold text-[#1C4633] mb-4">Discover Users</h2>
              
              {/* Search Bar */}
              <div className="mb-4">
                <div className="relative">
                  <input
                    type="text"
                    value={searchTerm}
                    onChange={(e) => setSearchTerm(e.target.value)}
                    placeholder="Search by username or email..."
                    className="w-full px-4 py-3 pl-12 border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none transition-all text-gray-900 placeholder-gray-400"
                    autoFocus
                  />
                  <svg
                    className="absolute left-4 top-1/2 transform -translate-y-1/2 w-5 h-5 text-gray-400"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
                    />
                  </svg>
                  {isLoadingUsers && (
                    <div className="absolute right-4 top-1/2 transform -translate-y-1/2">
                      <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-[#1C4633]"></div>
                    </div>
                  )}
                </div>
                {searchTerm.trim().length > 0 && searchTerm.trim().length < 2 && (
                  <p className="text-sm text-gray-500 mt-2 px-1">
                    Enter at least 2 characters to search
                  </p>
                )}
              </div>

              {/* Error Message */}
              {error && (
                <div className="bg-red-50 border border-red-200 rounded-lg p-4 mb-4">
                  <div className="flex items-center gap-2">
                    <svg
                      className="w-5 h-5 text-red-600"
                      fill="none"
                      stroke="currentColor"
                      viewBox="0 0 24 24"
                    >
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        strokeWidth={2}
                        d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
                      />
                    </svg>
                    <p className="text-red-600">{error}</p>
                  </div>
                </div>
              )}

              {/* User Results */}
              {searchTerm.trim().length >= 2 && (
                <div>
                  {isLoadingUsers ? (
                    <div className="text-center py-8">
                      <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-[#1C4633]"></div>
                      <p className="mt-4 text-gray-600">Searching users...</p>
                    </div>
                  ) : users.length === 0 && !error ? (
                    <div className="text-center py-8">
                      <svg
                        className="w-16 h-16 text-gray-300 mx-auto mb-4"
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
                      <p className="text-gray-500 text-lg font-medium">No users found</p>
                      <p className="text-sm text-gray-400 mt-2">Try a different search term</p>
                    </div>
                  ) : (
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                      {users.map((user) => (
                        <div
                          key={user.userId}
                          className="bg-gray-50 rounded-lg p-4 hover:bg-gray-100 transition-colors cursor-pointer border border-gray-200"
                          onClick={() => handleUserClick(user.userId)}
                        >
                          <div className="flex items-center gap-4">
                            <div className="w-14 h-14 rounded-full bg-gradient-to-br from-[#1C4633] to-[#DA922B] flex items-center justify-center overflow-hidden flex-shrink-0 ring-2 ring-[#1C4633]/20">
                              {user.profileImageUrl ? (
                                <img
                                  src={user.profileImageUrl}
                                  alt={user.userName}
                                  className="w-full h-full object-cover"
                                  onError={(e) => {
                                    e.currentTarget.style.display = 'none';
                                  }}
                                />
                              ) : null}
                              <span className={`text-white font-bold text-lg ${user.profileImageUrl ? 'hidden' : ''}`}>
                                {user.userName?.[0]?.toUpperCase() || 'U'}
                              </span>
                            </div>
                            <div className="flex-1 min-w-0">
                              <div className="flex items-center gap-2 mb-1">
                                <p className="font-semibold text-[#1C4633] truncate">{user.userName || 'Unknown User'}</p>
                                {user.isFollowing && (
                                  <span className="px-2 py-0.5 text-xs font-medium bg-[#1C4633]/10 text-[#1C4633] rounded-full">
                                    Following
                                  </span>
                                )}
                              </div>
                              {user.email && (
                                <p className="text-sm text-gray-500 truncate mb-2">{user.email}</p>
                              )}
                              <div className="flex gap-4 text-xs text-gray-500">
                                <span>{user.followerCount} followers</span>
                                <span>{user.travelPlanCount} routes</span>
                              </div>
                            </div>
                            <svg className="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5l7 7-7 7" />
                            </svg>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              )}

              {searchTerm.trim().length < 2 && (
                <div className="text-center py-6">
                  <svg
                    className="w-12 h-12 text-gray-300 mx-auto mb-3"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
                    />
                  </svg>
                  <p className="text-gray-500 text-sm">Enter at least 2 characters to search for users</p>
                </div>
              )}
            </div>

            {/* Feed Section - Only show for authenticated users */}
            {isAuthenticated && (
              <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-6">
                <h2 className="text-xl font-semibold text-[#1C4633] mb-6">Activity Feed</h2>
                
                {isLoadingFeed && travelPlans.length === 0 ? (
                <div className="text-center py-12">
                  <div className="inline-block animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633]"></div>
                  <p className="mt-4 text-gray-600">Loading activities...</p>
                </div>
              ) : travelPlans.length === 0 ? (
                <div className="text-center py-12">
                  <svg
                    className="w-16 h-16 text-gray-300 mx-auto mb-4"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M12 4v16m8-8H4"
                    />
                  </svg>
                  <p className="text-gray-500 text-lg font-medium mb-2">No activities yet</p>
                  <p className="text-sm text-gray-400 mb-6">
                    Follow other users to see their routes and activities in your feed
                  </p>
                  <button
                    onClick={() => {
                      const searchInput = document.querySelector('input[placeholder*="Search by username"]') as HTMLInputElement;
                      if (searchInput) {
                        searchInput.focus();
                        searchInput.scrollIntoView({ behavior: 'smooth', block: 'center' });
                      }
                    }}
                    className="px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 transition-colors"
                  >
                    Discover Users
                  </button>
                </div>
              ) : (
                <>
                  <div className="space-y-6">
                    {travelPlans.map((plan) => (
                      <div
                        key={plan.travelPlanID}
                        className="bg-gray-50 rounded-xl border border-[#1C4633]/20 p-6 hover:shadow-lg transition-all"
                      >
                        {/* Activity Header */}
                        <div className="flex items-center gap-3 mb-4">
                          <div className="w-12 h-12 rounded-full bg-gradient-to-br from-[#1C4633] to-[#DA922B] flex items-center justify-center overflow-hidden flex-shrink-0 ring-2 ring-[#1C4633]/20">
                            <span className="text-white font-bold">
                              {plan.creatorName?.[0]?.toUpperCase() || 'U'}
                            </span>
                          </div>
                          <div className="flex-1">
                            <div className="flex items-center gap-2">
                              <Link
                                href={`/profile/${plan.creatorId}`}
                                className="font-semibold text-[#1C4633] hover:underline"
                              >
                                {plan.creatorName}
                              </Link>
                              <span className="text-gray-500">•</span>
                              <span className="text-sm text-gray-500">created a new route</span>
                            </div>
                          </div>
                        </div>

                        {/* Route Card */}
                        <div className="ml-14">
                          <TravelPlanCard travelPlan={plan} />
                        </div>
                      </div>
                    ))}
                  </div>

                  {/* Load More */}
                  {hasMore && (
                    <div className="text-center mt-8">
                      <button
                        onClick={loadMore}
                        disabled={isLoadingFeed}
                        className="px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:bg-gray-300 disabled:cursor-not-allowed transition-colors"
                      >
                        {isLoadingFeed ? 'Loading...' : 'Load More'}
                      </button>
                    </div>
                  )}
                </>
              )}
              </div>
            )}
            
            {!isAuthenticated && (
              <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-6">
                <div className="text-center py-8">
                  <svg
                    className="w-16 h-16 text-gray-300 mx-auto mb-4"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z"
                    />
                  </svg>
                  <p className="text-gray-600 text-lg font-medium mb-2">Login to see activity feed</p>
                  <p className="text-sm text-gray-500 mb-6">
                    Sign in to see routes and activities from users you follow
                  </p>
                  <Link
                    href="/login"
                    className="inline-block px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 transition-colors"
                  >
                    Login
                  </Link>
                </div>
              </div>
            )}
          </div>
        </main>
      </div>
    </div>
  );
}
