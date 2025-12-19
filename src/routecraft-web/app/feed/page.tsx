'use client';

import React, { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';

export default function FeedPage() {
  const router = useRouter();
  const { user, isAuthenticated } = useAuth();
  const { showToast } = useToast();
  const [travelPlans, setTravelPlans] = useState<TravelPlanDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [hasMore, setHasMore] = useState(true);
  const [skip, setSkip] = useState(0);
  const take = 20;

  useEffect(() => {
    if (!isAuthenticated) {
      router.push('/login');
      return;
    }

    loadFeed(0);
  }, [isAuthenticated]);

  const loadFeed = async (currentSkip: number = 0) => {
    if (!isAuthenticated) return;

    setIsLoading(true);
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
    } catch (error) {
      console.error('Error loading feed:', error);
      showToast('An error occurred while loading feed', 'error');
    } finally {
      setIsLoading(false);
    }
  };

  const loadMore = () => {
    if (!isLoading && hasMore) {
      const newSkip = skip + take;
      setSkip(newSkip);
      loadFeed(newSkip);
    }
  };

  useEffect(() => {
    if (skip > 0 && !isLoading) {
      loadFeed(skip);
    }
  }, [skip]);

  const formatDistance = (meters: number | null) => {
    if (!meters) return 'Unknown';
    if (meters < 1000) return `${Math.round(meters)}m`;
    return `${(meters / 1000).toFixed(1)}km`;
  };

  const getDifficultyColor = (difficulty: number) => {
    switch (difficulty) {
      case 1: return 'bg-green-100 text-green-800';
      case 2: return 'bg-yellow-100 text-yellow-800';
      case 3: return 'bg-red-100 text-red-800';
      default: return 'bg-gray-100 text-gray-800';
    }
  };

  const getDifficultyText = (difficulty: number) => {
    switch (difficulty) {
      case 1: return 'Kolay';
      case 2: return 'Orta';
      case 3: return 'Zor';
      default: return 'Belirtilmemiş';
    }
  };

  const getTypeText = (type: number) => {
    switch (type) {
      case 1: return 'Gezi';
      case 2: return 'Yürüyüş';
      default: return 'Diğer';
    }
  };

  if (!isAuthenticated) {
    return null;
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] py-8 px-4">
      <div className="max-w-4xl mx-auto">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl font-bold text-[#1C4633] mb-2">Feed</h1>
          <p className="text-gray-600">Routes from users you follow</p>
        </div>

        {/* Feed */}
        {isLoading && travelPlans.length === 0 ? (
          <div className="text-center py-12">
            <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-[#1C4633]"></div>
            <p className="mt-4 text-gray-600">Yükleniyor...</p>
          </div>
        ) : travelPlans.length === 0 ? (
          <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-8 text-center">
            <p className="text-gray-600 mb-4">No routes to show yet</p>
            <p className="text-sm text-gray-500 mb-6">
              Follow other users to see more content
            </p>
            <Link
              href="/discover"
              className="inline-block px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 transition-colors"
            >
              Discover Users
            </Link>
          </div>
        ) : (
          <>
            <div className="space-y-6">
              {travelPlans.map((plan) => (
                <div
                  key={plan.travelPlanID}
                  className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-6 hover:shadow-xl transition-shadow"
                >
                  {/* Header */}
                  <div className="flex items-start justify-between mb-4">
                    <div className="flex items-center gap-3">
                      <div className="w-10 h-10 rounded-full bg-[#1C4633]/20 flex items-center justify-center">
                        <span className="text-[#1C4633] font-semibold text-sm">
                          {plan.creatorName[0]?.toUpperCase() || 'U'}
                        </span>
                      </div>
                      <div>
                        <Link
                          href={`/profile/${plan.creatorId}`}
                          className="font-semibold text-[#1C4633] hover:underline"
                        >
                          {plan.creatorName}
                        </Link>
                        <p className="text-xs text-gray-500">Shared a new route</p>
                      </div>
                    </div>
                  </div>

                  {/* Plan Info */}
                  <div className="mb-4">
                    <h3 className="text-xl font-bold text-gray-900 mb-2">{plan.title}</h3>
                    {plan.description && (
                      <p className="text-gray-600 mb-4">{plan.description}</p>
                    )}
                    
                    <div className="flex flex-wrap gap-3">
                      <span className={`px-3 py-1 rounded-full text-xs font-medium ${getDifficultyColor(plan.difficulty)}`}>
                        {getDifficultyText(plan.difficulty)}
                      </span>
                      <span className="px-3 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-800">
                        {getTypeText(plan.type)}
                      </span>
                      <span className="px-3 py-1 rounded-full text-xs font-medium bg-gray-100 text-gray-800">
                        {formatDistance(plan.totalDistanceInMeters)}
                      </span>
                      {plan.averageRating > 0 && (
                        <span className="px-3 py-1 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800">
                          ⭐ {plan.averageRating.toFixed(1)} ({plan.totalRatings})
                        </span>
                      )}
                    </div>
                  </div>

                  {/* Actions */}
                  <div className="flex items-center gap-4 pt-4 border-t border-gray-200">
                    <Link
                      href={`/routes/${plan.travelPlanID}`}
                      className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 transition-colors text-sm font-medium"
                    >
                      View Details
                    </Link>
                    <Link
                      href={`/profile/${plan.creatorId}`}
                      className="px-4 py-2 border border-[#1C4633] text-[#1C4633] rounded-lg hover:bg-[#1C4633]/5 transition-colors text-sm font-medium"
                    >
                      View Profile
                    </Link>
                  </div>
                </div>
              ))}
            </div>

            {/* Load More */}
            {hasMore && (
              <div className="text-center mt-8">
                <button
                  onClick={loadMore}
                  disabled={isLoading}
                  className="px-6 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:bg-gray-300 disabled:cursor-not-allowed transition-colors"
                >
                  {isLoading ? 'Loading...' : 'Load More'}
                </button>
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
}

