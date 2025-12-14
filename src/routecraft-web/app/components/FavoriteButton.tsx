'use client';

import React, { useState, useEffect } from 'react';
import { favoritesApi } from '@/lib/api/favorites';
import { useAuth } from '@/contexts/AuthContext';

interface FavoriteButtonProps {
  travelPlanId: number;
  onFavoriteChange?: () => void;
  showCount?: boolean;
  size?: 'sm' | 'md' | 'lg';
}

export default function FavoriteButton({ 
  travelPlanId, 
  onFavoriteChange,
  showCount = false,
  size = 'md'
}: FavoriteButtonProps) {
  const { isAuthenticated } = useAuth();
  const [isFavorite, setIsFavorite] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [favoriteCount, setFavoriteCount] = useState(0);

  // Load favorite status
  useEffect(() => {
    if (isAuthenticated) {
      loadFavoriteStatus();
    } else {
      setIsFavorite(false);
    }
  }, [travelPlanId, isAuthenticated]);

  const loadFavoriteStatus = async () => {
    if (!isAuthenticated) {
      setIsFavorite(false);
      return;
    }

    setIsLoading(true);
    setError(null);
    try {
      const favorite = await favoritesApi.isFavorite(travelPlanId);
      setIsFavorite(favorite);
    } catch (err: any) {
      // Don't show error for unauthorized or 404, just set to false silently
      if (err.status === 401 || err.status === 404 || 
          err.message?.includes('401') || err.message?.includes('Unauthorized') ||
          err.message?.includes('404') || err.message?.includes('Not Found')) {
        setIsFavorite(false);
        return;
      }
      console.error('Error loading favorite status:', err);
      setError('Favori durumu yüklenirken hata oluştu.');
      setIsFavorite(false);
    } finally {
      setIsLoading(false);
    }
  };

  const handleToggleFavorite = async () => {
    if (!isAuthenticated) {
      setError('Favorilere eklemek için giriş yapmalısınız.');
      return;
    }

    setIsSubmitting(true);
    setError(null);

    try {
      if (isFavorite) {
        // Remove from favorites
        await favoritesApi.removeFavorite(travelPlanId);
        setIsFavorite(false);
        setFavoriteCount(prev => Math.max(0, prev - 1));
      } else {
        // Add to favorites
        await favoritesApi.addFavorite({ travelPlanID: travelPlanId });
        setIsFavorite(true);
        setFavoriteCount(prev => prev + 1);
      }

      if (onFavoriteChange) {
        onFavoriteChange();
      }
    } catch (err: any) {
      console.error('Error toggling favorite:', err);
      setError(err.message || 'Favori durumu değiştirilirken hata oluştu.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const sizeClasses = {
    sm: 'w-5 h-5',
    md: 'w-6 h-6',
    lg: 'w-8 h-8',
  };

  const iconSize = sizeClasses[size];

  return (
    <div className="flex flex-col items-center gap-1">
      <button
        type="button"
        onClick={handleToggleFavorite}
        disabled={!isAuthenticated || isSubmitting || isLoading}
        className={`${iconSize} transition-all duration-200 ${
          isAuthenticated && !isSubmitting && !isLoading
            ? 'hover:scale-110 cursor-pointer active:scale-95'
            : 'cursor-not-allowed opacity-50'
        }`}
        title={
          !isAuthenticated
            ? 'Favorilere eklemek için giriş yapın'
            : isFavorite
            ? 'Favorilerden çıkar'
            : 'Favorilere ekle'
        }
      >
        <svg
          className={`${iconSize} ${isFavorite ? 'text-red-500 fill-current' : 'text-gray-400'}`}
          fill={isFavorite ? 'currentColor' : 'none'}
          stroke="currentColor"
          viewBox="0 0 24 24"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth={2}
            d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z"
          />
        </svg>
      </button>

      {showCount && favoriteCount > 0 && (
        <span className="text-xs text-gray-600">{favoriteCount}</span>
      )}

      {error && (
        <div className="text-xs text-red-600 bg-red-50 p-1 rounded max-w-xs text-center">
          {error}
        </div>
      )}

      {isSubmitting && (
        <div className="text-xs text-gray-500">İşleniyor...</div>
      )}
    </div>
  );
}

