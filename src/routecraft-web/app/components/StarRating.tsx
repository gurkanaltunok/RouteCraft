'use client';

import React, { useState, useEffect } from 'react';
import { ratingsApi, TravelPlanRatingDto } from '@/lib/api/ratings';
import { useAuth } from '@/contexts/AuthContext';

interface StarRatingProps {
  travelPlanId: number;
  averageRating?: number;
  totalRatings?: number;
  onRatingChange?: () => void;
}

export default function StarRating({ 
  travelPlanId, 
  averageRating = 0, 
  totalRatings = 0,
  onRatingChange 
}: StarRatingProps) {
  const { isAuthenticated } = useAuth();
  const [userRating, setUserRating] = useState<TravelPlanRatingDto | null>(null);
  const [hoveredStar, setHoveredStar] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [displayRating, setDisplayRating] = useState(averageRating);
  const [displayTotalRatings, setDisplayTotalRatings] = useState(totalRatings);

  // Load user's rating
  useEffect(() => {
    if (isAuthenticated) {
      loadUserRating();
    }
  }, [travelPlanId, isAuthenticated]);

  // Update display when props change
  useEffect(() => {
    setDisplayRating(averageRating);
    setDisplayTotalRatings(totalRatings);
  }, [averageRating, totalRatings]);

  const loadUserRating = async () => {
    if (!isAuthenticated) return;
    
    setIsLoading(true);
    setError(null);
    try {
      const rating = await ratingsApi.getUserRatingForTravelPlan(travelPlanId);
      setUserRating(rating);
    } catch (err: any) {
      // 404 is normal (user hasn't rated yet), don't show error
      if (err.status === 404 || err.message?.includes('404') || err.message?.includes('Not Found')) {
        setUserRating(null);
        setIsLoading(false);
        return;
      }
      // Network errors (backend not running)
      if (err.message?.includes('Failed to connect') || err.message?.includes('fetch')) {
        console.error('Backend connection error:', err);
        setError(null); // Don't show error for connection issues, just log
        setUserRating(null);
        setIsLoading(false);
        return;
      }
      console.error('Error loading user rating:', err);
      setError(null); // Don't show error, just log
      setUserRating(null);
    } finally {
      setIsLoading(false);
    }
  };

  const handleStarClick = async (stars: number) => {
    if (!isAuthenticated) {
      setError('Puan vermek için giriş yapmalısınız.');
      return;
    }

    setIsSubmitting(true);
    setError(null);

    try {
      if (userRating) {
        // Update existing rating
        const updated = await ratingsApi.updateRating(userRating.ratingID, { stars });
        setUserRating(updated);
        setDisplayRating(updated.stars);
      } else {
        // Create new rating
        const newRating = await ratingsApi.createRating({ travelPlanID: travelPlanId, stars });
        setUserRating(newRating);
        setDisplayTotalRatings(prev => prev + 1);
      }
      
      // Reload to get updated average
      try {
        const allRatings = await ratingsApi.getTravelPlanRatings(travelPlanId);
        if (allRatings.length > 0) {
          const avg = allRatings.reduce((sum, r) => sum + r.stars, 0) / allRatings.length;
          setDisplayRating(avg);
          setDisplayTotalRatings(allRatings.length);
        }
      } catch (err: any) {
        console.error('Error loading average ratings:', err);
        // Don't show error, just use the updated values
      }

      if (onRatingChange) {
        onRatingChange();
      }
    } catch (err: any) {
      console.error('Error submitting rating:', err);
      if (err.message?.includes('Failed to connect')) {
        setError('Backend connection error. Please ensure the backend is running.');
      } else {
        setError(err.message || 'An error occurred while rating.');
      }
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleDeleteRating = async () => {
    if (!userRating) return;

    setIsSubmitting(true);
    setError(null);

    try {
      await ratingsApi.deleteRating(userRating.ratingID);
      setUserRating(null);
      setDisplayTotalRatings(prev => Math.max(0, prev - 1));

      // Reload to get updated average
      try {
        const allRatings = await ratingsApi.getTravelPlanRatings(travelPlanId);
        if (allRatings.length > 0) {
          const avg = allRatings.reduce((sum, r) => sum + r.stars, 0) / allRatings.length;
          setDisplayRating(avg);
          setDisplayTotalRatings(allRatings.length);
        } else {
          setDisplayRating(0);
          setDisplayTotalRatings(0);
        }
      } catch (err: any) {
        console.error('Error loading average ratings:', err);
        setDisplayRating(0);
        setDisplayTotalRatings(0);
      }

      if (onRatingChange) {
        onRatingChange();
      }
    } catch (err: any) {
      console.error('Error deleting rating:', err);
      setError(err.message || 'An error occurred while deleting rating.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const getStarColor = (starIndex: number) => {
    const ratingToShow = hoveredStar !== null ? hoveredStar : (userRating?.stars || 0);
    return starIndex <= ratingToShow ? 'text-yellow-400' : 'text-gray-300';
  };

  const getStarFill = (starIndex: number) => {
    const ratingToShow = hoveredStar !== null ? hoveredStar : (userRating?.stars || 0);
    return starIndex <= ratingToShow;
  };

  return (
    <div className="flex flex-col gap-2">
      <div className="flex items-center gap-2">
        <div className="flex items-center gap-1">
          {[1, 2, 3, 4, 5].map((star) => (
            <button
              key={star}
              type="button"
              onClick={() => handleStarClick(star)}
              onMouseEnter={() => isAuthenticated && !isSubmitting && setHoveredStar(star)}
              onMouseLeave={() => setHoveredStar(null)}
              disabled={!isAuthenticated || isSubmitting}
              className={`${getStarColor(star)} transition-colors ${
                isAuthenticated && !isSubmitting ? 'hover:scale-110 cursor-pointer' : 'cursor-not-allowed opacity-50'
              }`}
              title={isAuthenticated ? `${star} yıldız` : 'Puan vermek için giriş yapın'}
            >
              <svg
                className="w-5 h-5"
                fill={getStarFill(star) ? 'currentColor' : 'none'}
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M11.049 2.927c.3-.921 1.603-.921 1.902 0l1.519 4.674a1 1 0 00.95.69h4.915c.969 0 1.371 1.24.588 1.81l-3.976 2.888a1 1 0 00-.363 1.118l1.518 4.674c.3.922-.755 1.688-1.538 1.118l-3.976-2.888a1 1 0 00-1.176 0l-3.976 2.888c-.783.57-1.838-.197-1.538-1.118l1.518-4.674a1 1 0 00-.363-1.118l-3.976-2.888c-.784-.57-.38-1.81.588-1.81h4.914a1 1 0 00.951-.69l1.519-4.674z"
                />
              </svg>
            </button>
          ))}
        </div>
        <div className="flex items-center gap-2 text-sm">
          <span className="font-semibold text-gray-700">
            {displayRating > 0 ? displayRating.toFixed(1) : '0.0'}
          </span>
          {displayTotalRatings > 0 && (
            <span className="text-gray-500">
              ({displayTotalRatings} {displayTotalRatings === 1 ? 'değerlendirme' : 'değerlendirme'})
            </span>
          )}
        </div>
      </div>

      {userRating && isAuthenticated && (
        <div className="flex items-center gap-2 text-xs text-gray-600">
          <span>Verdiğiniz puan: {userRating.stars} yıldız</span>
          <button
            onClick={handleDeleteRating}
            disabled={isSubmitting}
            className="text-red-600 hover:text-red-800 underline disabled:opacity-50"
          >
            Delete
          </button>
        </div>
      )}

      {error && (
        <div className="text-xs text-red-600 bg-red-50 p-2 rounded">
          {error}
        </div>
      )}

      {isSubmitting && (
        <div className="text-xs text-gray-500">
          İşleniyor...
        </div>
      )}
    </div>
  );
}

