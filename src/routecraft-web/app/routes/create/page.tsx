'use client';

import { useState, useEffect, useRef } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import dynamic from 'next/dynamic';
import Map, { Marker, Source, Layer } from 'react-map-gl';
import 'mapbox-gl/dist/mapbox-gl.css';
import { useAuth } from '@/contexts/AuthContext';
import { travelPlansApi, CreateTravelPlanRequest, CoordinateDto } from '@/lib/api/travelPlans';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';

const mapboxToken = process.env.NEXT_PUBLIC_MAPBOX_TOKEN;

const routeTypeOptions = [
  { value: 1, label: 'Trip' },
  { value: 2, label: 'Hiking' },
];

const difficultyOptions = [
  { value: 1, label: 'Easy' },
  { value: 2, label: 'Medium' },
  { value: 3, label: 'Hard' },
];

const difficultyColors: Record<number, string> = {
  1: '#10B981', // Easy - Green
  2: '#F59E0B', // Medium - Orange
  3: '#EF4444', // Hard - Red
};

export default function CreateRoutePage() {
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const router = useRouter();
  const searchParams = useSearchParams();
  const mapRef = useRef<any>(null);
  const [sidebarOpen, setSidebarOpen] = useState(false);

  // Get route type from URL parameter
  const routeTypeFromUrl = searchParams.get('type');
  const defaultType = routeTypeFromUrl ? parseInt(routeTypeFromUrl, 10) : 1; // Default to Trip (1)

  // Map state
  const [viewState, setViewState] = useState({
    longitude: 33.3823,
    latitude: 35.1856,
    zoom: 9,
  });

  // Route drawing state
  const [routeMode, setRouteMode] = useState<'none' | 'drawing'>('drawing');
  const [waypoints, setWaypoints] = useState<Array<{ lat: number; lng: number; id: string }>>([]);
  const [currentRouteGeoJSON, setCurrentRouteGeoJSON] = useState<any>(null);
  const [currentRouteInfo, setCurrentRouteInfo] = useState<{ distance: number; duration: number } | null>(null);

  // Form state
  const [formData, setFormData] = useState({
    title: '',
    description: '',
    type: defaultType, // Use type from URL or default to Trip
    difficulty: 1, // Easy
  });

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState('');

  // Auth check
  useEffect(() => {
    if (!authLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, authLoading, router]);

  // Get route from Mapbox Directions API
  const getRoute = async (points: Array<{ lng: number; lat: number }>) => {
    if (!mapboxToken || points.length < 2) return;

    const coordinates = points.map((p) => `${p.lng},${p.lat}`).join(';');
    const url = `https://api.mapbox.com/directions/v5/mapbox/walking/${coordinates}?steps=true&geometries=geojson&access_token=${mapboxToken}`;

    try {
      const response = await fetch(url);
      const json = await response.json();

      if (json.routes && json.routes.length > 0) {
        const data = json.routes[0];
        const routeLine = {
          type: 'Feature',
          properties: {},
          geometry: data.geometry,
        };
        setCurrentRouteGeoJSON(routeLine);
        setCurrentRouteInfo({
          distance: data.distance,
          duration: data.duration,
        });
      }
    } catch (error) {
      console.error('Error getting route:', error);
    }
  };

  // Handle map click
  const handleMapClick = (e: any) => {
    if (routeMode !== 'drawing') return;

    const coords = { lat: e.lngLat.lat, lng: e.lngLat.lng, id: Date.now().toString() };
    const newWaypoints = [...waypoints, coords];
    setWaypoints(newWaypoints);

    if (newWaypoints.length >= 2) {
      getRoute(newWaypoints.map((wp) => ({ lng: wp.lng, lat: wp.lat })));
    }
  };

  // Remove last waypoint
  const removeLastWaypoint = () => {
    if (waypoints.length > 0) {
      const newWaypoints = waypoints.slice(0, -1);
      setWaypoints(newWaypoints);
      if (newWaypoints.length >= 2) {
        getRoute(newWaypoints.map((wp) => ({ lng: wp.lng, lat: wp.lat })));
      } else {
        setCurrentRouteGeoJSON(null);
        setCurrentRouteInfo(null);
      }
    }
  };

  // Clear route
  const clearRoute = () => {
    setWaypoints([]);
    setCurrentRouteGeoJSON(null);
    setCurrentRouteInfo(null);
  };

  // Handle form submit
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    if (!formData.title.trim()) {
      setError('Title is required.');
      return;
    }

    if (!currentRouteGeoJSON || waypoints.length < 2) {
      setError('Please draw a route on the map by clicking on at least 2 points.');
      return;
    }

    setIsSubmitting(true);

    try {
      const coordinates: CoordinateDto[] = currentRouteGeoJSON.geometry.coordinates.map(
        (coord: [number, number]) => ({
          longitude: coord[0],
          latitude: coord[1],
        })
      );

      const request: CreateTravelPlanRequest = {
        ...formData,
        totalDistanceInMeters: currentRouteInfo?.distance || null,
        routePath: coordinates,
      };

      await travelPlansApi.create(request);
      router.push('/');
    } catch (err: any) {
      setError(err.message || 'Error saving route.');
    } finally {
      setIsSubmitting(false);
    }
  };

  if (authLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }

  if (!isAuthenticated) {
    return null;
  }

  if (!mapboxToken) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="bg-white p-8 rounded-lg shadow-lg text-center max-w-md border border-[#1C4633]/20">
          <h2 className="text-red-600 text-xl font-bold mb-4">Mapbox Token Required</h2>
          <p className="text-gray-700 mb-4">Mapbox token is required to display the map.</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header />
      
      <div className="flex flex-1 overflow-hidden">
        <Sidebar isOpen={sidebarOpen} onClose={() => setSidebarOpen(false)} />

        <main className="flex-1 lg:ml-64 transition-all duration-300 flex">
          {/* Left Sidebar - Route Details Form */}
          <div className="w-80 bg-white border-r border-[#1C4633]/20 p-6 overflow-y-auto">
            <h2 className="text-2xl font-bold text-[#1C4633] mb-6">Create New Route</h2>

            {error && (
              <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">
                {error}
              </div>
            )}

            {/* Route Info */}
            {currentRouteInfo && (
              <div className="mb-6 p-4 bg-[#F4F4F2] rounded-lg border border-[#1C4633]/20">
                <h3 className="font-semibold text-[#1C4633] mb-2">Route Information</h3>
                <div className="space-y-2 text-sm">
                  <div className="flex justify-between">
                    <span className="text-gray-600">Distance:</span>
                    <span className="font-medium text-[#1C4633]">
                      {(currentRouteInfo.distance / 1000).toFixed(2)} km
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-gray-600">Duration:</span>
                    <span className="font-medium text-[#1C4633]">
                      {Math.floor(currentRouteInfo.duration / 60)} min
                    </span>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-gray-600">Waypoints:</span>
                    <span className="font-medium text-[#1C4633]">{waypoints.length}</span>
                  </div>
                </div>
              </div>
            )}

            <form onSubmit={handleSubmit} className="space-y-5">
              {/* Title */}
              <div>
                <label className="block text-sm font-medium text-[#1C4633] mb-2">
                  Title *
                </label>
                <input
                  type="text"
                  value={formData.title}
                  onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                  className="w-full px-4 py-2 bg-white border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none text-gray-900"
                  placeholder="Enter route title"
                  required
                />
              </div>

              {/* Description */}
              <div>
                <label className="block text-sm font-medium text-[#1C4633] mb-2">
                  Description
                </label>
                <textarea
                  value={formData.description}
                  onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                  className="w-full px-4 py-2 bg-white border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none text-gray-900 resize-none"
                  rows={4}
                  placeholder="Describe your route..."
                />
              </div>

              {/* Route Type */}
              <div>
                <label className="block text-sm font-medium text-[#1C4633] mb-2">
                  Route Type
                </label>
                <select
                  value={formData.type}
                  onChange={(e) => setFormData({ ...formData, type: parseInt(e.target.value) })}
                  className="w-full px-4 py-2 border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none text-gray-900 bg-white"
                >
                  {routeTypeOptions.map((option) => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
              </div>

              {/* Difficulty Level */}
              <div>
                <label className="block text-sm font-medium text-[#1C4633] mb-2">
                  Difficulty Level
                </label>
                <select
                  value={formData.difficulty}
                  onChange={(e) => setFormData({ ...formData, difficulty: parseInt(e.target.value) })}
                  className="w-full px-4 py-2 border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none text-gray-900 bg-white"
                >
                  {difficultyOptions.map((option) => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
              </div>

              {/* Route Drawing Controls */}
              <div className="pt-4 border-t border-[#1C4633]/20">
                <h3 className="font-semibold text-[#1C4633] mb-3">Route Drawing</h3>
                <div className="space-y-2">
                  <button
                    type="button"
                    onClick={() => setRouteMode(routeMode === 'drawing' ? 'none' : 'drawing')}
                    className={`w-full px-4 py-2 rounded-lg font-medium transition-colors ${
                      routeMode === 'drawing'
                        ? 'bg-[#1C4633] text-white'
                        : 'bg-[#F4F4F2] text-[#1C4633] border border-[#1C4633]/30'
                    }`}
                  >
                    {routeMode === 'drawing' ? '✓ Drawing Mode Active' : 'Start Drawing'}
                  </button>
                  {waypoints.length > 0 && (
                    <>
                      <button
                        type="button"
                        onClick={removeLastWaypoint}
                        className="w-full px-4 py-2 bg-[#F4F4F2] text-[#1C4633] rounded-lg border border-[#1C4633]/30 hover:bg-[#1C4633]/10 transition-colors font-medium"
                      >
                        Remove Last Point
                      </button>
                      <button
                        type="button"
                        onClick={clearRoute}
                        className="w-full px-4 py-2 bg-red-50 text-red-700 rounded-lg border border-red-200 hover:bg-red-100 transition-colors font-medium"
                      >
                        Clear Route
                      </button>
                    </>
                  )}
                </div>
                <p className="text-xs text-gray-500 mt-2">
                  Click on the map to add waypoints. At least 2 points are required.
                </p>
              </div>

              {/* Submit Button */}
              <div className="pt-4 border-t border-[#1C4633]/20">
                <button
                  type="submit"
                  disabled={isSubmitting || waypoints.length < 2}
                  className="w-full px-4 py-3 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors disabled:opacity-50 disabled:cursor-not-allowed font-medium"
                >
                  {isSubmitting ? 'Saving...' : 'Save Route'}
                </button>
                <button
                  type="button"
                  onClick={() => router.push('/')}
                  className="w-full mt-2 px-4 py-2 border border-[#1C4633]/30 text-[#1C4633] rounded-lg hover:bg-[#F4F4F2] transition-colors font-medium"
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>

          {/* Map Area */}
          <div className="flex-1 relative">
            <Map
              {...viewState}
              onMove={(evt) => setViewState(evt.viewState)}
              mapboxAccessToken={mapboxToken}
              style={{ width: '100%', height: '100%' }}
              mapStyle="mapbox://styles/mapbox/outdoors-v12"
              onClick={handleMapClick}
              cursor={routeMode === 'drawing' ? 'crosshair' : 'default'}
            >
              {/* Waypoint Markers */}
              {waypoints.map((wp) => (
                <Marker key={wp.id} longitude={wp.lng} latitude={wp.lat}>
                  <div className="w-6 h-6 bg-[#DA922B] rounded-full border-2 border-white shadow-lg flex items-center justify-center">
                    <div className="w-3 h-3 bg-white rounded-full"></div>
                  </div>
                </Marker>
              ))}

              {/* Route Line */}
              {currentRouteGeoJSON && (
                <Source id="route" type="geojson" data={currentRouteGeoJSON}>
                  <Layer
                    id="route-line"
                    type="line"
                    paint={{
                      'line-color': difficultyColors[formData.difficulty] || '#1C4633',
                      'line-width': 4,
                      'line-opacity': 0.8,
                    }}
                  />
                </Source>
              )}
            </Map>

            {/* Map Instructions */}
            {routeMode === 'drawing' && waypoints.length === 0 && (
              <div className="absolute top-4 left-1/2 transform -translate-x-1/2 bg-white px-4 py-2 rounded-lg shadow-lg border border-[#1C4633]/20 z-10">
                <p className="text-sm text-[#1C4633] font-medium">
                  Click on the map to start drawing your route
                </p>
              </div>
            )}
          </div>
        </main>
      </div>
    </div>
  );
}

