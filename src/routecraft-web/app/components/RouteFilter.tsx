'use client';

import { useState } from 'react';

export interface FilterState {
  location: string;
  minRating: number;
  minDistance: number | null;
  maxDistance: number | null;
  difficulty: number | null; // 1 = Easy, 2 = Medium, 3 = Hard
}

interface RouteFilterProps {
  filters: FilterState;
  onFiltersChange: (filters: FilterState) => void;
  onReset: () => void;
  isExpanded?: boolean;
  onToggle?: () => void;
}

export default function RouteFilter({ filters, onFiltersChange, onReset, isExpanded: externalIsExpanded, onToggle }: RouteFilterProps) {
  const [internalIsExpanded, setInternalIsExpanded] = useState(false);
  const isExpanded = externalIsExpanded !== undefined ? externalIsExpanded : internalIsExpanded;
  
  const toggleExpanded = () => {
    if (onToggle) {
      onToggle();
    } else {
      setInternalIsExpanded(!internalIsExpanded);
    }
  };

  const handleChange = (key: keyof FilterState, value: any) => {
    onFiltersChange({
      ...filters,
      [key]: value,
    });
  };

  const hasActiveFilters = 
    filters.location.trim() !== '' ||
    filters.minRating > 0 ||
    filters.minDistance !== null ||
    filters.maxDistance !== null ||
    filters.difficulty !== null;

  return (
    <div className="bg-white rounded-lg border border-[#1C4633]/20 mb-6 overflow-hidden">
      {/* Filter Header - Fully Clickable */}
      <button
        onClick={toggleExpanded}
        className="w-full flex items-center justify-between p-4 hover:bg-gray-50 transition-colors cursor-pointer"
        aria-label={isExpanded ? 'Collapse filters' : 'Expand filters'}
      >
        <div className="flex items-center gap-2">
          <svg className="w-5 h-5 text-[#1C4633]" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z" />
          </svg>
          <h3 className="text-lg font-semibold text-[#1C4633]">Filters</h3>
          {hasActiveFilters && (
            <span className="px-2 py-1 text-xs font-medium bg-[#DA922B] text-white rounded-full">
              Active
            </span>
          )}
        </div>
        <div className="flex items-center gap-2">
          {hasActiveFilters && (
            <button
              onClick={(e) => {
                e.stopPropagation();
                onReset();
              }}
              className="px-3 py-1 text-sm text-gray-600 hover:text-[#1C4633] transition-colors"
            >
              Reset
            </button>
          )}
          <svg
            className={`w-5 h-5 text-[#1C4633] transform transition-transform ${isExpanded ? 'rotate-180' : ''}`}
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 9l-7 7-7-7" />
          </svg>
        </div>
      </button>

      {/* Filter Content */}
      {isExpanded && (
        <div className="px-4 pb-4">
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          {/* Location Filter */}
          <div>
            <label className="block text-sm font-medium text-[#1C4633] mb-2">
              Location
            </label>
            <input
              type="text"
              value={filters.location}
              onChange={(e) => handleChange('location', e.target.value)}
              placeholder="Search location..."
              className="w-full px-3 py-2 border border-[#1C4633]/30 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] text-gray-900 placeholder-gray-400"
            />
          </div>

          {/* Rating Filter */}
          <div>
            <label className="block text-sm font-medium text-[#1C4633] mb-2">
              Min Rating
            </label>
            <select
              value={filters.minRating}
              onChange={(e) => handleChange('minRating', parseInt(e.target.value))}
              className="w-full px-3 py-2 border border-[#1C4633]/30 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] text-gray-900 bg-white"
            >
              <option value={0}>Any Rating</option>
              <option value={1}>1+ Stars</option>
              <option value={2}>2+ Stars</option>
              <option value={3}>3+ Stars</option>
              <option value={4}>4+ Stars</option>
              <option value={5}>5 Stars</option>
            </select>
          </div>

          {/* Distance Filter */}
          <div>
            <label className="block text-sm font-medium text-[#1C4633] mb-2">
              Distance (km)
            </label>
            <div className="flex items-center gap-2">
              <input
                type="number"
                value={filters.minDistance || ''}
                onChange={(e) => handleChange('minDistance', e.target.value ? parseFloat(e.target.value) : null)}
                placeholder="Min"
                min="0"
                step="0.1"
                className="w-full px-3 py-2 border border-[#1C4633]/30 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] text-gray-900 placeholder-gray-400"
              />
              <span className="text-gray-500">-</span>
              <input
                type="number"
                value={filters.maxDistance || ''}
                onChange={(e) => handleChange('maxDistance', e.target.value ? parseFloat(e.target.value) : null)}
                placeholder="Max"
                min="0"
                step="0.1"
                className="w-full px-3 py-2 border border-[#1C4633]/30 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] text-gray-900 placeholder-gray-400"
              />
            </div>
          </div>

          {/* Difficulty Filter */}
          <div>
            <label className="block text-sm font-medium text-[#1C4633] mb-2">
              Difficulty
            </label>
            <select
              value={filters.difficulty || ''}
              onChange={(e) => handleChange('difficulty', e.target.value ? parseInt(e.target.value) : null)}
              className="w-full px-3 py-2 border border-[#1C4633]/30 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] text-gray-900 bg-white"
            >
              <option value="">Any Difficulty</option>
              <option value={1}>Easy</option>
              <option value={2}>Medium</option>
              <option value={3}>Hard</option>
            </select>
          </div>
          </div>
        </div>
      )}
    </div>
  );
}

