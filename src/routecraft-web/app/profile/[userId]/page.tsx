'use client';

import React, { useState, useEffect } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { followApi, UserProfileSummaryDto, UserFollowDto } from '@/lib/api/follow';
import { chatApi } from '@/lib/api/chat';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';

export default function ProfilePage() {
  const params = useParams();
  const router = useRouter();
  const { user: currentUser, isAuthenticated } = useAuth();
  const { showToast } = useToast();
  const userId = params.userId as string;

  const [profile, setProfile] = useState<UserProfileSummaryDto | null>(null);
  const [followers, setFollowers] = useState<UserFollowDto[]>([]);
  const [following, setFollowing] = useState<UserFollowDto[]>([]);
  const [travelPlans, setTravelPlans] = useState<TravelPlanDto[]>([]);
  const [activeTab, setActiveTab] = useState<'plans' | 'followers' | 'following'>('plans');
  const [isLoading, setIsLoading] = useState(true);
  const [isFollowing, setIsFollowing] = useState(false);
  const [isTogglingFollow, setIsTogglingFollow] = useState(false);

  useEffect(() => {
    if (userId) {
      loadProfile();
      loadTravelPlans();
    }
  }, [userId]);

  useEffect(() => {
    if (profile) {
      setIsFollowing(profile.isFollowing);
      if (activeTab === 'followers') {
        loadFollowers();
      } else if (activeTab === 'following') {
        loadFollowing();
      }
    }
  }, [profile, activeTab]);

  const loadProfile = async () => {
    if (!isAuthenticated) {
      setIsLoading(false);
      return;
    }

    try {
      const data = await followApi.getUserProfile(userId);
      setProfile(data);
      setIsFollowing(data.isFollowing);
    } catch (error) {
      console.error('Error loading profile:', error);
    } finally {
      setIsLoading(false);
    }
  };

  const loadTravelPlans = async () => {
    try {
      const plans = await travelPlansApi.getAll();
      const userPlans = plans.filter(p => p.creatorId === userId);
      setTravelPlans(userPlans);
    } catch (error) {
      console.error('Error loading travel plans:', error);
    }
  };

  const loadFollowers = async () => {
    try {
      const data = await followApi.getFollowers(userId);
      setFollowers(data);
    } catch (error) {
      console.error('Error loading followers:', error);
    }
  };

  const loadFollowing = async () => {
    try {
      const data = await followApi.getFollowing(userId);
      setFollowing(data);
    } catch (error) {
      console.error('Error loading following:', error);
    }
  };

  const handleToggleFollow = async () => {
    if (!isAuthenticated || !profile || isTogglingFollow) return;

    setIsTogglingFollow(true);
    try {
      if (isFollowing) {
        await followApi.unfollowUser(userId);
        setIsFollowing(false);
        setProfile((prev) => prev ? { ...prev, isFollowing: false, followerCount: prev.followerCount - 1 } : null);
        showToast('Takip edilenlerden çıkarıldı', 'info');
      } else {
        await followApi.followUser(userId);
        setIsFollowing(true);
        setProfile((prev) => prev ? { ...prev, isFollowing: true, followerCount: prev.followerCount + 1 } : null);
        showToast('Takip ediliyor', 'success');
      }
    } catch (error) {
      console.error('Error toggling follow:', error);
      showToast('İşlem sırasında bir hata oluştu', 'error');
    } finally {
      setIsTogglingFollow(false);
    }
  };

  const handleStartChat = async () => {
    if (!isAuthenticated || !currentUser) return;
    
    try {
      const chat = await chatApi.getOrCreatePrivateChat(userId);
      // TODO: Open chat widget with this chat
      showToast('Chat oluşturuldu! Chat widget\'ından mesaj gönderebilirsiniz.', 'success');
    } catch (error) {
      console.error('Error starting chat:', error);
      showToast('Chat oluşturulurken bir hata oluştu.', 'error');
    }
  };

  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600 mx-auto"></div>
          <p className="mt-4 text-gray-600">Yükleniyor...</p>
        </div>
      </div>
    );
  }

  if (!profile) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="text-center">
          <p className="text-gray-600">Kullanıcı bulunamadı</p>
          <button
            onClick={() => router.push('/')}
            className="mt-4 text-blue-600 hover:text-blue-700"
          >
            Ana Sayfaya Dön
          </button>
        </div>
      </div>
    );
  }

  const isOwnProfile = currentUser?.userId === userId;

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <div className="bg-white border-b border-gray-200">
        <div className="max-w-4xl mx-auto px-4 py-6">
          <button
            onClick={() => router.push('/')}
            className="text-gray-600 hover:text-gray-900 mb-4 flex items-center gap-2"
          >
            <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
            </svg>
            Ana Sayfaya Dön
          </button>

          {/* Profile Header */}
          <div className="flex items-start gap-6">
            <div className="w-24 h-24 rounded-full bg-gray-300 flex items-center justify-center overflow-hidden flex-shrink-0">
              {profile.profileImageUrl ? (
                <img src={profile.profileImageUrl} alt={profile.userName} className="w-full h-full object-cover" />
              ) : (
                <span className="text-3xl text-gray-600 font-medium">
                  {profile.userName[0]?.toUpperCase() || 'U'}
                </span>
              )}
            </div>

            <div className="flex-1">
              <h1 className="text-3xl font-bold text-gray-900 mb-2">{profile.userName}</h1>
              {profile.bio && (
                <p className="text-gray-600 mb-4">{profile.bio}</p>
              )}

              {/* Stats */}
              <div className="flex gap-6 mb-4">
                <div>
                  <span className="font-semibold text-gray-900">{profile.travelPlanCount}</span>
                  <span className="text-gray-600 ml-1">Rota</span>
                </div>
                <button
                  onClick={() => setActiveTab('followers')}
                  className="hover:text-blue-600 transition-colors"
                >
                  <span className="font-semibold text-gray-900">{profile.followerCount}</span>
                  <span className="text-gray-600 ml-1">Takipçi</span>
                </button>
                <button
                  onClick={() => setActiveTab('following')}
                  className="hover:text-blue-600 transition-colors"
                >
                  <span className="font-semibold text-gray-900">{profile.followingCount}</span>
                  <span className="text-gray-600 ml-1">Takip Edilen</span>
                </button>
              </div>

              {/* Actions */}
              {!isOwnProfile && (
                <div className="flex gap-3">
                  <button
                    onClick={handleToggleFollow}
                    disabled={isTogglingFollow}
                    className={`px-6 py-2 rounded-lg font-medium transition-colors ${
                      isFollowing
                        ? 'bg-gray-200 text-gray-900 hover:bg-gray-300'
                        : 'bg-blue-600 text-white hover:bg-blue-700'
                    } disabled:opacity-50 disabled:cursor-not-allowed`}
                  >
                    {isTogglingFollow ? 'Yükleniyor...' : isFollowing ? 'Takibi Bırak' : 'Takip Et'}
                  </button>
                  <button
                    onClick={handleStartChat}
                    className="px-6 py-2 rounded-lg font-medium bg-gray-100 text-gray-900 hover:bg-gray-200 transition-colors"
                  >
                    Mesaj Gönder
                  </button>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>

      {/* Content */}
      <div className="max-w-4xl mx-auto px-4 py-6">
        {/* Tabs */}
        <div className="flex border-b border-gray-200 mb-6">
          <button
            onClick={() => setActiveTab('plans')}
            className={`px-6 py-3 font-medium transition-colors ${
              activeTab === 'plans'
                ? 'text-blue-600 border-b-2 border-blue-600'
                : 'text-gray-600 hover:text-gray-900'
            }`}
          >
            Rotalar
          </button>
          <button
            onClick={() => setActiveTab('followers')}
            className={`px-6 py-3 font-medium transition-colors ${
              activeTab === 'followers'
                ? 'text-blue-600 border-b-2 border-blue-600'
                : 'text-gray-600 hover:text-gray-900'
            }`}
          >
            Takipçiler
          </button>
          <button
            onClick={() => setActiveTab('following')}
            className={`px-6 py-3 font-medium transition-colors ${
              activeTab === 'following'
                ? 'text-blue-600 border-b-2 border-blue-600'
                : 'text-gray-600 hover:text-gray-900'
            }`}
          >
            Takip Edilenler
          </button>
        </div>

        {/* Tab Content */}
        {activeTab === 'plans' && (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {travelPlans.length === 0 ? (
              <div className="col-span-full text-center py-12 text-gray-500">
                <p>Henüz rota oluşturulmamış</p>
              </div>
            ) : (
              travelPlans.map((plan) => (
                <div
                  key={plan.travelPlanID}
                  onClick={() => router.push(`/routes/${plan.travelPlanID}`)}
                  className="bg-white rounded-lg shadow-md p-4 cursor-pointer hover:shadow-lg transition-shadow"
                >
                  <h3 className="font-semibold text-lg mb-2">{plan.title}</h3>
                  <p className="text-gray-600 text-sm mb-3 line-clamp-2">{plan.description}</p>
                  <div className="flex items-center gap-4 text-sm text-gray-500">
                    <span>{plan.totalDistanceInMeters ? `${(plan.totalDistanceInMeters / 1000).toFixed(1)} km` : '-'}</span>
                    <span>⭐ {plan.averageRating.toFixed(1)}</span>
                  </div>
                </div>
              ))
            )}
          </div>
        )}

        {activeTab === 'followers' && (
          <div className="bg-white rounded-lg shadow-md">
            {followers.length === 0 ? (
              <div className="text-center py-12 text-gray-500">
                <p>Henüz takipçi yok</p>
              </div>
            ) : (
              <div className="divide-y divide-gray-200">
                {followers.map((follow) => (
                  <div
                    key={follow.userFollowID}
                    className="p-4 flex items-center gap-4 hover:bg-gray-50 cursor-pointer"
                    onClick={() => router.push(`/profile/${follow.followerId}`)}
                  >
                    <div className="w-12 h-12 rounded-full bg-gray-300 flex items-center justify-center overflow-hidden">
                      {follow.followerImageUrl ? (
                        <img src={follow.followerImageUrl} alt={follow.followerName} />
                      ) : (
                        <span className="text-gray-600 font-medium">
                          {follow.followerName[0]?.toUpperCase() || 'U'}
                        </span>
                      )}
                    </div>
                    <div className="flex-1">
                      <p className="font-medium">{follow.followerName}</p>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}

        {activeTab === 'following' && (
          <div className="bg-white rounded-lg shadow-md">
            {following.length === 0 ? (
              <div className="text-center py-12 text-gray-500">
                <p>Henüz kimseyi takip etmiyor</p>
              </div>
            ) : (
              <div className="divide-y divide-gray-200">
                {following.map((follow) => (
                  <div
                    key={follow.userFollowID}
                    className="p-4 flex items-center gap-4 hover:bg-gray-50 cursor-pointer"
                    onClick={() => router.push(`/profile/${follow.followingId}`)}
                  >
                    <div className="w-12 h-12 rounded-full bg-gray-300 flex items-center justify-center overflow-hidden">
                      {follow.followingImageUrl ? (
                        <img src={follow.followingImageUrl} alt={follow.followingName} />
                      ) : (
                        <span className="text-gray-600 font-medium">
                          {follow.followingName[0]?.toUpperCase() || 'U'}
                        </span>
                      )}
                    </div>
                    <div className="flex-1">
                      <p className="font-medium">{follow.followingName}</p>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}

