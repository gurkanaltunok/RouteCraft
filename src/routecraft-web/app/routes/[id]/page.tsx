'use client';

import React, { useState, useEffect } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { travelPlansApi, TravelPlanDto } from '@/lib/api/travelPlans';
import StarRating from '@/app/components/StarRating';
import FavoriteButton from '@/app/components/FavoriteButton';
import CommentBox from '@/app/components/CommentBox';
import { useAuth } from '@/contexts/AuthContext';
import Link from 'next/link';

export default function RouteDetailPage() {
  const params = useParams();
  const router = useRouter();
  const { isAuthenticated, user } = useAuth();
  const [travelPlan, setTravelPlan] = useState<TravelPlanDto | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const routeId = parseInt(params.id as string);

  useEffect(() => {
    if (routeId) {
      loadRoute();
    }
  }, [routeId]);

  const loadRoute = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const plan = await travelPlansApi.getById(routeId);
      setTravelPlan(plan);
    } catch (err: any) {
      console.error('Error loading route:', err);
      setError('Rota yüklenirken hata oluştu.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleRatingChange = () => {
    // Reload route to get updated rating
    loadRoute();
  };

  const difficultyColors: Record<number, string> = {
    1: 'bg-green-500',
    2: 'bg-yellow-500',
    3: 'bg-red-500',
  };

  const difficultyLabels: Record<number, string> = {
    1: 'Kolay',
    2: 'Orta',
    3: 'Zor',
  };

  const routeTypeLabels: Record<number, string> = {
    1: 'Gezi',
    2: 'Yürüyüş',
  };

  if (isLoading) {
    return (
      <div className="min-h-screen bg-gray-50 flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1e3a2e] mx-auto mb-4"></div>
          <p className="text-gray-600">Rota yükleniyor...</p>
        </div>
      </div>
    );
  }

  if (error || !travelPlan) {
    return (
      <div className="min-h-screen bg-gray-50 flex items-center justify-center">
        <div className="text-center">
          <p className="text-red-600 mb-4">{error || 'Rota bulunamadı.'}</p>
          <Link
            href="/"
            className="text-[#1e3a2e] hover:underline"
          >
            Ana Sayfaya Dön
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <div className="max-w-6xl mx-auto px-4 py-8">
        {/* Header */}
        <div className="mb-6">
          <Link
            href="/"
            className="text-[#1e3a2e] hover:underline mb-4 inline-block"
          >
            ← Ana Sayfaya Dön
          </Link>
          <div className="flex items-start justify-between">
            <div className="flex-1">
              <h1 className="text-3xl font-bold text-gray-900 mb-2">
                {travelPlan.title}
              </h1>
              <p className="text-gray-600 mb-4">{travelPlan.description}</p>
            </div>
            <div className="flex items-center gap-4">
              <FavoriteButton
                travelPlanId={travelPlan.travelPlanID}
                size="lg"
              />
            </div>
          </div>
        </div>

        {/* Route Info Cards */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mb-8">
          <div className="bg-white rounded-lg shadow p-4">
            <div className="text-sm text-gray-500 mb-1">Rota Türü</div>
            <div className="text-lg font-semibold text-gray-900">
              {routeTypeLabels[travelPlan.type] || 'Bilinmiyor'}
            </div>
          </div>
          <div className="bg-white rounded-lg shadow p-4">
            <div className="text-sm text-gray-500 mb-1">Zorluk Seviyesi</div>
            <div className="flex items-center gap-2">
              <span className={`px-2 py-1 rounded text-sm font-semibold text-white ${
                difficultyColors[travelPlan.difficulty] || 'bg-gray-500'
              }`}>
                {difficultyLabels[travelPlan.difficulty] || 'Bilinmiyor'}
              </span>
            </div>
          </div>
          <div className="bg-white rounded-lg shadow p-4">
            <div className="text-sm text-gray-500 mb-1">Mesafe</div>
            <div className="text-lg font-semibold text-gray-900">
              {travelPlan.totalDistanceInMeters
                ? `${(travelPlan.totalDistanceInMeters / 1000).toFixed(1)} km`
                : 'Bilinmiyor'}
            </div>
          </div>
        </div>

        {/* Star Rating Section */}
        <div className="bg-white rounded-lg shadow p-6 mb-8">
          <h2 className="text-xl font-bold text-gray-900 mb-4">Değerlendirme</h2>
          <StarRating
            travelPlanId={travelPlan.travelPlanID}
            averageRating={travelPlan.averageRating}
            totalRatings={travelPlan.totalRatings}
            onRatingChange={handleRatingChange}
          />
        </div>

        {/* Comments Section */}
        <div className="bg-white rounded-lg shadow p-6">
          <h2 className="text-xl font-bold text-gray-900 mb-4">Yorumlar</h2>
          <CommentBox travelPlanId={travelPlan.travelPlanID} />
        </div>

        {/* Creator Info */}
        <div className="mt-8 text-center text-gray-500 text-sm">
          <p>
            Oluşturan: <span className="font-semibold">{travelPlan.creatorName}</span>
          </p>
        </div>
      </div>
    </div>
  );
}

