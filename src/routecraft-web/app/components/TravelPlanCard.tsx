'use client';

import { TravelPlanDto } from '@/lib/api/travelPlans';
import Link from 'next/link';

interface TravelPlanCardProps {
  travelPlan: TravelPlanDto;
  showDeleteButton?: boolean;
  onDelete?: (travelPlanId: number) => void;
}

const difficultyLabels: Record<number, string> = {
  1: 'Easy',
  2: 'Medium',
  3: 'Hard',
};

const routeTypeLabels: Record<number, string> = {
  1: 'Trip',
  2: 'Hiking',
};

const difficultyColors: Record<number, string> = {
  1: '#10B981',
  2: '#FCD34D',
  3: '#EF4444',
};

export default function TravelPlanCard({ travelPlan, showDeleteButton = false, onDelete }: TravelPlanCardProps) {
  const handleDeleteClick = (e: React.MouseEvent) => {
    e.preventDefault();
    e.stopPropagation();
    if (onDelete) {
      onDelete(travelPlan.travelPlanID);
    }
  };
  // İlk koordinatı al (harita üzerinde gösterilecek)
  const firstCoordinate = travelPlan.routePath?.[0];

  return (
    <Link href={`/routes/${travelPlan.travelPlanID}`}>
      <div className="bg-white rounded-lg border border-[#1C4633]/20 p-4 hover:shadow-lg transition-all duration-200 cursor-pointer group relative">
        {/* Delete Button */}
        {showDeleteButton && onDelete && (
          <button
            onClick={handleDeleteClick}
            className="absolute top-3 right-3 z-10 w-10 h-10 flex items-center justify-center bg-white/90 backdrop-blur-sm rounded-full shadow-md hover:bg-red-50 hover:text-red-600 transition-colors text-gray-600 group/delete"
            title="Delete route"
          >
            <svg
              className="w-5 h-5 group-hover/delete:scale-110 transition-transform"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16"
              />
            </svg>
          </button>
        )}
        {/* Cover Image or Harita Preview */}
        <div className="relative w-full h-40 bg-[#F4F4F2] rounded-lg mb-3 overflow-hidden">
          {travelPlan.coverImageUrl ? (
            <img
              src={`${process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5007'}${travelPlan.coverImageUrl}`}
              alt={travelPlan.title}
              className="w-full h-full object-cover"
            />
          ) : firstCoordinate ? (
            <div className="w-full h-full flex items-center justify-center">
              {/* Basit harita ikonu */}
              <div className="relative">
                <svg
                  width="60"
                  height="60"
                  viewBox="0 0 24 24"
                  fill="none"
                  stroke="#1C4633"
                  strokeWidth="2"
                  className="opacity-60"
                >
                  <path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z" />
                  <circle cx="12" cy="10" r="3" />
                </svg>
              </div>
            </div>
          ) : (
            <div className="w-full h-full flex items-center justify-center text-gray-400">
              <svg
                width="48"
                height="48"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                strokeWidth="2"
              >
                <path d="M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z" />
                <circle cx="12" cy="10" r="3" />
              </svg>
            </div>
          )}
        </div>

        {/* Route Information */}
        <div>
          <h3 className="font-bold text-lg text-[#1C4633] mb-2 group-hover:text-[#DA922B] transition-colors">
            {travelPlan.title}
          </h3>
          <p className="text-sm text-gray-600 mb-3 line-clamp-2">
            {travelPlan.description || 'No description'}
          </p>

          {/* Badges */}
          <div className="flex flex-wrap gap-2 mb-3">
            <span
              className="px-2 py-1 rounded text-xs font-semibold text-white"
              style={{ backgroundColor: difficultyColors[travelPlan.difficulty] || '#6B7280' }}
            >
              {difficultyLabels[travelPlan.difficulty] || 'Unknown'}
            </span>
            <span className="px-2 py-1 rounded text-xs font-semibold bg-[#1C4633]/10 text-[#1C4633]">
              {routeTypeLabels[travelPlan.type] || 'Unknown'}
            </span>
          </div>

          {/* İstatistikler */}
          <div className="flex items-center justify-between text-sm text-gray-600">
            {travelPlan.totalDistanceInMeters && (
              <div className="flex items-center space-x-1">
                <svg className="w-4 h-4 text-[#1C4633]" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M13 7h8m0 0v8m0-8l-8 8-4-4-6 6" />
                </svg>
                <span>{(travelPlan.totalDistanceInMeters / 1000).toFixed(1)} km</span>
              </div>
            )}
            {travelPlan.averageRating > 0 && (
              <div className="flex items-center space-x-1">
                <svg className="w-4 h-4 text-[#DA922B]" fill="currentColor" viewBox="0 0 20 20">
                  <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                </svg>
                <span>{travelPlan.averageRating.toFixed(1)}</span>
              </div>
            )}
            <div className="flex items-center space-x-1">
              <svg className="w-4 h-4 text-[#1C4633]" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
              </svg>
              <span>{travelPlan.creatorName}</span>
            </div>
          </div>
        </div>
      </div>
    </Link>
  );
}

