'use client';

import React, { useState, useEffect, useRef, Suspense } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { Map, Marker, Source, Layer } from 'react-map-gl';
import 'mapbox-gl/dist/mapbox-gl.css';
import { travelPlansApi, TravelPlanDto, CoordinateDto } from '@/lib/api/travelPlans';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import StarRating from '@/app/components/StarRating';
import FavoriteButton from '@/app/components/FavoriteButton';
import CommentBox from '@/app/components/CommentBox';
import DeleteConfirmationModal from '@/app/components/DeleteConfirmationModal';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';

const difficultyColors: { [key: number]: string } = {
  1: '#10B981', // Easy - Green
  2: '#FCD34D', // Medium - Yellow
  3: '#EF4444', // Hard - Red
};

const difficultyLabels: Record<number, string> = {
  1: 'Easy',
  2: 'Medium',
  3: 'Hard',
};

const routeTypeLabels: Record<number, string> = {
  1: 'Trip',
  2: 'Hiking',
};

function RouteDetailPageContent() {
  const params = useParams();
  const router = useRouter();
  const { isAuthenticated, user, isLoading: authLoading } = useAuth();
  const { showToast } = useToast();
  const [travelPlan, setTravelPlan] = useState<TravelPlanDto | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [isMounted, setIsMounted] = useState(false);
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [isUploadingCoverImage, setIsUploadingCoverImage] = useState(false);
  const [coverImageFile, setCoverImageFile] = useState<File | null>(null);
  const [coverImagePreview, setCoverImagePreview] = useState<string | null>(null);
  const fileInputRef = useRef<HTMLInputElement>(null);
  const mapRef = useRef<any>(null);

  const routeId = parseInt(params.id as string);
  const mapboxToken = process.env.NEXT_PUBLIC_MAPBOX_TOKEN || '';

  const handleDelete = async () => {
    if (!travelPlan || isDeleting) {
      console.log('handleDelete: early return', { travelPlan: !!travelPlan, isDeleting });
      return;
    }

    console.log('handleDelete: starting delete for route', travelPlan.travelPlanID);
    try {
      setIsDeleting(true);
      console.log('handleDelete: calling API delete');
      await travelPlansApi.delete(travelPlan.travelPlanID);
      console.log('handleDelete: API delete successful');
      showToast('Route deleted successfully', 'success');
      setDeleteModalOpen(false);
      console.log('handleDelete: redirecting to /routes');
      router.push('/routes');
    } catch (error: any) {
      console.error('Error deleting route:', error);
      showToast(error.message || 'Failed to delete route', 'error');
      setDeleteModalOpen(false);
    } finally {
      setIsDeleting(false);
    }
  };

  const handleCoverImageChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (file) {
      // Validate file type
      const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/webp'];
      if (!allowedTypes.includes(file.type)) {
        showToast('Invalid file type. Please select a JPG, PNG, GIF, or WEBP image.', 'error');
        return;
      }

      // Validate file size (max 5MB)
      if (file.size > 5 * 1024 * 1024) {
        showToast('File size exceeds 5MB limit.', 'error');
        return;
      }

      setCoverImageFile(file);
      const reader = new FileReader();
      reader.onloadend = () => {
        setCoverImagePreview(reader.result as string);
      };
      reader.readAsDataURL(file);
    }
  };

  const handleCoverImageUpload = async () => {
    if (!coverImageFile || !travelPlan || isUploadingCoverImage) return;

    try {
      setIsUploadingCoverImage(true);
      const result = await travelPlansApi.uploadCoverImage(travelPlan.travelPlanID, coverImageFile);
      
      // Update travel plan with new cover image URL
      setTravelPlan({
        ...travelPlan,
        coverImageUrl: result.imageUrl,
      });

      showToast('Cover image uploaded successfully', 'success');
      setCoverImageFile(null);
      setCoverImagePreview(null);
      if (fileInputRef.current) {
        fileInputRef.current.value = '';
      }
    } catch (error: any) {
      console.error('Error uploading cover image:', error);
      showToast(error.message || 'Failed to upload cover image', 'error');
    } finally {
      setIsUploadingCoverImage(false);
    }
  };

  // Map state
  const [viewState, setViewState] = useState({
    longitude: 33.3823,
    latitude: 35.1856,
    zoom: 10,
  });

  useEffect(() => {
    setIsMounted(true);
  }, []);

  useEffect(() => {
    if (routeId && isMounted) {
      loadRoute();
    }
  }, [routeId, isMounted]);

  // Center map on route when loaded
  useEffect(() => {
    if (travelPlan?.routePath && travelPlan.routePath.length > 0) {
      const coordinates = travelPlan.routePath;
      const lngs = coordinates.map(c => c.longitude);
      const lats = coordinates.map(c => c.latitude);
      
      const centerLng = (Math.min(...lngs) + Math.max(...lngs)) / 2;
      const centerLat = (Math.min(...lats) + Math.max(...lats)) / 2;
      
      setViewState({
        longitude: centerLng,
        latitude: centerLat,
        zoom: 12,
      });
    }
  }, [travelPlan]);

  const loadRoute = async () => {
    setIsLoading(true);
    setError(null);
    try {
      const plan = await travelPlansApi.getById(routeId);
      setTravelPlan(plan);
    } catch (err: any) {
      console.error('Error loading route:', err);
      setError('Failed to load route. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleRatingChange = () => {
    loadRoute();
  };

  // Convert routePath to GeoJSON for map display
  const routeGeoJSON = travelPlan?.routePath && travelPlan.routePath.length > 0
    ? {
        type: 'Feature' as const,
        properties: {},
        geometry: {
          type: 'LineString' as const,
          coordinates: travelPlan.routePath.map(c => [c.longitude, c.latitude]),
        },
      }
    : null;

  // Use stops if available, otherwise extract waypoints from routePath
  const stops = travelPlan?.stops || [];
  const waypoints = stops.length > 0
    ? stops.map(stop => ({
        longitude: stop.longitude,
        latitude: stop.latitude,
        name: stop.name,
        address: stop.address,
        category: stop.category,
      }))
    : travelPlan?.routePath
    ? travelPlan.routePath.filter((_, index) => {
        // Show first, last, and every 10th point as waypoints
        return index === 0 || index === travelPlan.routePath!.length - 1 || index % 10 === 0;
      }).map(coord => ({
        longitude: coord.longitude,
        latitude: coord.latitude,
        name: null as string | null,
        address: null as string | null,
        category: null as string | null,
      }))
    : [];

  if (authLoading || !isMounted) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }

  if (isLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading route...</p>
        </div>
      </div>
    );
  }

  if (error || !travelPlan) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="bg-white p-8 rounded-lg shadow-lg text-center max-w-md border border-[#1C4633]/20">
          <h2 className="text-red-600 text-xl font-bold mb-4">Route Not Found</h2>
          <p className="text-gray-700 mb-6">{error || 'The route you are looking for does not exist.'}</p>
          <button
            onClick={() => router.push('/')}
            className="px-6 py-2 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 transition-colors"
          >
            Back to Home
          </button>
        </div>
      </div>
    );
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

  const canEdit = isAuthenticated && user?.userId === travelPlan.creatorId;
  const isOwner = user?.userId === travelPlan.creatorId;

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header />
      
      <div className="flex flex-1 overflow-hidden">
        <Sidebar isOpen={sidebarOpen} onClose={() => setSidebarOpen(false)} />

        <main className="flex-1 lg:ml-64 transition-all duration-300 flex flex-col">
          {/* Header Section */}
          <div className="bg-white border-b border-[#1C4633]/20 p-4 shadow-sm">
            <div className="max-w-7xl mx-auto">
              <div className="flex items-start justify-between mb-4">
                <div className="flex-1">
                  <div className="flex items-center gap-4 mb-2">
                    <button
                      onClick={() => router.back()}
                      className="flex items-center justify-center w-10 h-10 text-[#1C4633] hover:bg-[#1C4633]/10 rounded-lg transition-colors"
                      aria-label="Go back"
                    >
                      <svg
                        className="w-5 h-5"
                        fill="none"
                        stroke="currentColor"
                        viewBox="0 0 24 24"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          strokeWidth={2}
                          d="M15 19l-7-7 7-7"
                        />
                      </svg>
                    </button>
                    <h1 className="text-3xl font-bold text-[#1C4633]">
                      {travelPlan.title}
                    </h1>
                  </div>
                  <p className="text-gray-600 mb-4 ml-14">{travelPlan.description || 'No description'}</p>
                </div>
                <div className="flex items-center gap-4">
                  {/* Delete Button - Only show if user is the creator */}
                  {isOwner && (
                    <button
                      onClick={() => setDeleteModalOpen(true)}
                      className="w-12 h-12 flex items-center justify-center bg-white border border-red-200 rounded-lg hover:bg-red-50 hover:border-red-300 transition-colors text-red-600"
                      title="Delete route"
                    >
                      <svg
                        className="w-6 h-6"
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
                  <FavoriteButton
                    travelPlanId={travelPlan.travelPlanID}
                    size="lg"
                  />
                </div>
              </div>
            </div>
          </div>

          {/* Content Section */}
          <div className="bg-white">
            <div className="max-w-7xl mx-auto px-4 pt-6 pb-0">
              {/* Route Info and Cover Image - Side by Side */}
              <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 mb-0">
                {/* Route Info Cards - Takes 2 columns on large screens */}
                <div className="lg:col-span-2">
                  <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
                    <div className="bg-[#F4F4F2] rounded-lg p-3">
                      <div className="text-xs text-gray-500 mb-1">Type</div>
                      <div className="text-lg font-semibold text-[#1C4633]">
                        {routeTypeLabels[travelPlan.type] || 'Unknown'}
                      </div>
                    </div>
                    <div className="bg-[#F4F4F2] rounded-lg p-3">
                      <div className="text-xs text-gray-500 mb-1">Difficulty</div>
                      <div>
                        <span
                          className="px-3 py-1 rounded text-sm font-semibold text-white"
                          style={{ backgroundColor: difficultyColors[travelPlan.difficulty] || '#6B7280' }}
                        >
                          {difficultyLabels[travelPlan.difficulty] || 'Unknown'}
                        </span>
                      </div>
                    </div>
                    <div className="bg-[#F4F4F2] rounded-lg p-3">
                      <div className="text-xs text-gray-500 mb-1">Distance</div>
                      <div className="text-lg font-semibold text-[#1C4633]">
                        {travelPlan.totalDistanceInMeters
                          ? `${(travelPlan.totalDistanceInMeters / 1000).toFixed(2)} km`
                          : 'N/A'}
                      </div>
                    </div>
                    <div className="bg-[#F4F4F2] rounded-lg p-3">
                      <div className="text-xs text-gray-500 mb-1">Created by</div>
                      <div className="text-lg font-semibold text-[#1C4633]">
                        {travelPlan.creatorName}
                      </div>
                    </div>
                  </div>
                </div>

                {/* Cover Image Section - Takes 1 column on large screens, smaller size */}
                <div className="relative w-full h-48 lg:h-48 bg-[#F4F4F2] rounded-lg overflow-hidden">
                {travelPlan.coverImageUrl ? (
                  <img
                    src={`${process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5007'}${travelPlan.coverImageUrl}`}
                    alt={travelPlan.title}
                    className="w-full h-full object-cover"
                    onError={(e) => {
                      // Fallback if image fails to load
                      const target = e.target as HTMLImageElement;
                      target.style.display = 'none';
                    }}
                  />
                ) : coverImagePreview ? (
                  <img
                    src={coverImagePreview}
                    alt="Cover preview"
                    className="w-full h-full object-cover"
                  />
                ) : (
                  <div className="w-full h-full flex items-center justify-center bg-gradient-to-br from-[#1C4633] to-[#2d5a3d]">
                    <div className="text-center text-white">
                      <svg
                        className="w-16 h-16 mx-auto mb-4 opacity-50"
                        fill="none"
                        stroke="currentColor"
                        viewBox="0 0 24 24"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          strokeWidth={2}
                          d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7"
                        />
                      </svg>
                      <p className="text-lg font-semibold">No cover image</p>
                    </div>
                  </div>
                )}

                {/* Upload Button - Only show if user is the owner */}
                {isOwner && (
                  <div className="absolute bottom-4 right-4 flex gap-2">
                    <input
                      ref={fileInputRef}
                      type="file"
                      accept="image/jpeg,image/jpg,image/png,image/gif,image/webp"
                      onChange={handleCoverImageChange}
                      className="hidden"
                    />
                    {coverImagePreview && (
                      <button
                        onClick={handleCoverImageUpload}
                        disabled={isUploadingCoverImage}
                        className="px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2"
                      >
                        {isUploadingCoverImage ? (
                          <>
                            <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white"></div>
                            <span>Uploading...</span>
                          </>
                        ) : (
                          <>
                            <svg
                              className="w-4 h-4"
                              fill="none"
                              stroke="currentColor"
                              viewBox="0 0 24 24"
                            >
                              <path
                                strokeLinecap="round"
                                strokeLinejoin="round"
                                strokeWidth={2}
                                d="M5 13l4 4L19 7"
                              />
                            </svg>
                            <span>Save</span>
                          </>
                        )}
                      </button>
                    )}
                    <button
                      onClick={() => fileInputRef.current?.click()}
                      className="px-4 py-2 bg-white text-[#1C4633] rounded-lg hover:bg-gray-100 transition-colors shadow-lg flex items-center gap-2"
                    >
                      <svg
                        className="w-4 h-4"
                        fill="none"
                        stroke="currentColor"
                        viewBox="0 0 24 24"
                      >
                        <path
                          strokeLinecap="round"
                          strokeLinejoin="round"
                          strokeWidth={2}
                          d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"
                        />
                      </svg>
                      <span>{coverImagePreview ? 'Change' : 'Upload Cover'}</span>
                    </button>
                    {coverImagePreview && (
                      <button
                        onClick={() => {
                          setCoverImagePreview(null);
                          setCoverImageFile(null);
                          if (fileInputRef.current) {
                            fileInputRef.current.value = '';
                          }
                        }}
                        className="px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 transition-colors"
                      >
                        Cancel
                      </button>
                    )}
                  </div>
                )}
                </div>
              </div>
            </div>
          </div>

          {/* Map and Details Section */}
          <div className="flex flex-1 overflow-hidden mt-0">
            {/* Map Area */}
            <div className="flex-1 relative">
              <Map
                ref={mapRef}
                {...viewState}
                onMove={(evt: any) => setViewState(evt.viewState)}
                mapboxAccessToken={mapboxToken}
                style={{ width: '100%', height: '100%' }}
                mapStyle="mapbox://styles/mapbox/streets-v12"
              >
                {/* Route Line */}
                {routeGeoJSON && (
                  <Source id="route" type="geojson" data={routeGeoJSON}>
                    <Layer
                      id="route-line"
                      type="line"
                      paint={{
                        'line-color': difficultyColors[travelPlan.difficulty] || '#1C4633',
                        'line-width': 4,
                        'line-opacity': 0.8,
                      }}
                    />
                  </Source>
                )}

                {/* Stop/Waypoint Markers */}
                {waypoints.map((waypoint, index) => {
                  const isStart = index === 0;
                  const isEnd = index === waypoints.length - 1;
                  
                  return (
                    <Marker key={index} longitude={waypoint.longitude} latitude={waypoint.latitude}>
                      <div className="relative">
                        {isStart ? (
                          <div className="w-10 h-10 bg-green-600 rounded-full border-2 border-white shadow-lg flex items-center justify-center">
                            <span className="text-white text-xs font-bold">START</span>
                          </div>
                        ) : isEnd ? (
                          <div className="w-10 h-10 bg-red-600 rounded-full border-2 border-white shadow-lg flex items-center justify-center">
                            <span className="text-white text-xs font-bold">END</span>
                          </div>
                        ) : (
                          <div className="w-8 h-8 bg-[#DA922B] rounded-full border-2 border-white shadow-lg flex items-center justify-center">
                            <span className="text-white text-xs font-bold">{index + 1}</span>
                          </div>
                        )}
                      </div>
                    </Marker>
                  );
                })}
              </Map>
            </div>

            {/* Right Panel - Details */}
            <div className="w-96 bg-white border-l border-[#1C4633]/20 overflow-y-auto flex flex-col">
              {/* Route Stats */}
              <div className="p-4 border-b border-[#1C4633]/20">
                <h3 className="text-lg font-bold text-[#1C4633] mb-3">Route Information</h3>
                
                <div className="space-y-3">
                  {travelPlan.totalDistanceInMeters && (
                    <div className="flex items-center justify-between">
                      <span className="text-sm text-gray-600">Distance:</span>
                      <span className="font-semibold text-[#1C4633]">
                        {(travelPlan.totalDistanceInMeters / 1000).toFixed(2)} km
                      </span>
                    </div>
                  )}
                  {travelPlan.totalElevationGainInMeters && (
                    <div className="flex items-center justify-between">
                      <span className="text-sm text-gray-600">Elevation Gain:</span>
                      <span className="font-semibold text-[#1C4633]">
                        {travelPlan.totalElevationGainInMeters.toFixed(0)} m
                      </span>
                    </div>
                  )}
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-gray-600">Stops:</span>
                    <span className="font-semibold text-[#1C4633]">
                      {stops.length > 0 ? stops.length : travelPlan.routePath?.length || 0}
                    </span>
                  </div>
                </div>
              </div>

              {/* Star Rating */}
              <div className="p-4 border-b border-[#1C4633]/20">
                <h3 className="text-lg font-bold text-[#1C4633] mb-3">Rating</h3>
                <StarRating
                  travelPlanId={travelPlan.travelPlanID}
                  averageRating={travelPlan.averageRating}
                  totalRatings={travelPlan.totalRatings}
                  onRatingChange={handleRatingChange}
                />
              </div>

              {/* Stops List */}
              {waypoints.length > 0 && (
                <div className="p-4 border-b border-[#1C4633]/20 flex-1">
                  <h3 className="text-lg font-bold text-[#1C4633] mb-3">Trip Stops</h3>
                  <div className="space-y-2 max-h-64 overflow-y-auto">
                    {waypoints.map((waypoint, index) => {
                      const isStart = index === 0;
                      const isEnd = index === waypoints.length - 1;
                      
                      return (
                        <div
                          key={index}
                          className="p-3 bg-[#F4F4F2] rounded border border-[#1C4633]/20"
                        >
                          <div className="flex items-center gap-2 mb-1">
                            <div
                              className={`w-6 h-6 rounded-full flex items-center justify-center text-white text-xs font-bold ${
                                isStart
                                  ? 'bg-green-600'
                                  : isEnd
                                  ? 'bg-red-600'
                                  : 'bg-[#DA922B]'
                              }`}
                            >
                              {isStart ? 'S' : isEnd ? 'E' : index + 1}
                            </div>
                            <div className="flex-1">
                              {waypoint.name ? (
                                <>
                                  <div className="font-semibold text-[#1C4633] text-sm">{waypoint.name}</div>
                                  {waypoint.category && (
                                    <div className="text-xs text-gray-500">{waypoint.category}</div>
                                  )}
                                </>
                              ) : (
                                <div className="text-xs text-gray-500">
                                  {waypoint.latitude.toFixed(6)}, {waypoint.longitude.toFixed(6)}
                                </div>
                              )}
                            </div>
                          </div>
                          {waypoint.address && (
                            <div className="text-xs text-gray-600 mt-1 ml-8">{waypoint.address}</div>
                          )}
                        </div>
                      );
                    })}
                  </div>
                </div>
              )}
            </div>
          </div>

          {/* Comments Section - Below Map, Full Width */}
          <div className="bg-white border-t border-[#1C4633]/20">
            <div className="max-w-7xl mx-auto px-4 py-6">
              <h3 className="text-2xl font-bold text-[#1C4633] mb-4">Comments</h3>
              <CommentBox travelPlanId={travelPlan.travelPlanID} />
            </div>
          </div>
        </main>
      </div>

      {/* Delete Confirmation Modal */}
      <DeleteConfirmationModal
        isOpen={deleteModalOpen}
        onClose={() => {
          setDeleteModalOpen(false);
        }}
        onConfirm={handleDelete}
        title="Delete Route"
        message="Are you sure you want to delete this route? This action cannot be undone."
        itemName={travelPlan.title}
      />
    </div>
  );
}

export default function RouteDetailPage() {
  return (
    <Suspense fallback={
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    }>
      <RouteDetailPageContent />
    </Suspense>
  );
}
