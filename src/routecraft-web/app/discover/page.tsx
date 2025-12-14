'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { followApi, UserProfileSummaryDto } from '@/lib/api/follow';
import { useAuth } from '@/contexts/AuthContext';

export default function DiscoverPage() {
  const router = useRouter();
  const { user: currentUser, isAuthenticated } = useAuth();
  const [searchTerm, setSearchTerm] = useState('');
  const [users, setUsers] = useState<UserProfileSummaryDto[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [searchTimeout, setSearchTimeout] = useState<NodeJS.Timeout | null>(null);

  useEffect(() => {
    if (!isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, router]);

  useEffect(() => {
    // Debounce search
    if (searchTimeout) {
      clearTimeout(searchTimeout);
    }

    if (searchTerm.trim().length >= 2) {
      const timeout = setTimeout(() => {
        searchUsers();
      }, 300);
      setSearchTimeout(timeout);
    } else {
      setUsers([]);
    }

    return () => {
      if (searchTimeout) {
        clearTimeout(searchTimeout);
      }
    };
  }, [searchTerm]);

  const searchUsers = async () => {
    if (searchTerm.trim().length < 2) return;

    setIsLoading(true);
    try {
      const results = await followApi.searchUsers(searchTerm.trim());
      setUsers(results);
    } catch (error) {
      console.error('Error searching users:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const handleUserClick = (userId: string) => {
    router.push(`/profile/${userId}`);
  };

  return (
    <div className="min-h-screen bg-[#F4F4F2] py-8 px-4">
      <div className="max-w-4xl mx-auto">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl font-bold text-[#1C4633] mb-2">Discover Users</h1>
          <p className="text-gray-600">Find and follow other users</p>
        </div>

        {/* Search Bar */}
        <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-4 mb-6">
          <div className="relative">
            <input
              type="text"
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              placeholder="Kullanıcı adı veya email ile ara..."
              className="w-full px-4 py-3 pl-12 border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none transition-all text-gray-900 placeholder-gray-400"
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
          </div>
        </div>

        {/* Results */}
        {isLoading ? (
          <div className="text-center py-12">
            <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-[#1C4633]"></div>
            <p className="mt-4 text-gray-600">Aranıyor...</p>
          </div>
        ) : searchTerm.trim().length >= 2 && users.length === 0 ? (
          <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-8 text-center">
            <p className="text-gray-600">Kullanıcı bulunamadı</p>
            <p className="text-sm text-gray-500 mt-2">Farklı bir arama terimi deneyin</p>
          </div>
        ) : searchTerm.trim().length < 2 ? (
          <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-8 text-center">
            <p className="text-gray-600">Arama yapmak için en az 2 karakter girin</p>
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {users.map((user) => (
              <div
                key={user.userId}
                className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-6 hover:shadow-xl transition-shadow cursor-pointer"
                onClick={() => handleUserClick(user.userId)}
              >
                <div className="flex items-center gap-4">
                  {/* Avatar */}
                  <div className="w-16 h-16 rounded-full bg-[#1C4633]/20 flex items-center justify-center overflow-hidden flex-shrink-0">
                    {user.profileImageUrl ? (
                      <img
                        src={user.profileImageUrl}
                        alt={user.userName}
                        className="w-full h-full object-cover"
                      />
                    ) : (
                      <span className="text-[#1C4633] text-xl font-bold">
                        {user.userName[0]?.toUpperCase() || 'U'}
                      </span>
                    )}
                  </div>

                  {/* User Info */}
                  <div className="flex-1 min-w-0">
                    <h3 className="font-semibold text-lg text-[#1C4633] truncate">
                      {user.userName}
                    </h3>
                    {user.bio && (
                      <p className="text-sm text-gray-600 mt-1 line-clamp-2">{user.bio}</p>
                    )}
                    <div className="flex gap-4 mt-2 text-sm text-gray-500">
                      <span>{user.followerCount} followers</span>
                      <span>{user.followingCount} following</span>
                    </div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}

