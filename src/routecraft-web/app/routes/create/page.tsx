'use client';

import { useState, useEffect, useRef, useCallback, Suspense } from 'react';
import { useSearchParams, useRouter } from 'next/navigation';
import { Map, Marker, Popup, Source, Layer } from 'react-map-gl';
import 'mapbox-gl/dist/mapbox-gl.css';
import {
  DndContext,
  closestCenter,
  KeyboardSensor,
  PointerSensor,
  useSensor,
  useSensors,
  DragEndEvent,
} from '@dnd-kit/core';
import {
  arrayMove,
  SortableContext,
  sortableKeyboardCoordinates,
  useSortable,
  verticalListSortingStrategy,
} from '@dnd-kit/sortable';
import { CSS } from '@dnd-kit/utilities';
import Header from '@/app/components/Header';
import Sidebar from '@/app/components/Sidebar';
import WeatherWidget from '@/app/components/WeatherWidget';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import { travelPlansApi, CoordinateDto, StopDto, CreateTravelPlanRequest } from '@/lib/api/travelPlans';

interface Stop {
  id: string;
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  category?: string;
  placeId?: string;
}

interface PlaceDetails {
  name: string;
  formatted_address: string;
  formatted_phone_number?: string;
  rating?: number;
  user_ratings_total?: number;
  website?: string;
  url?: string;
  opening_hours?: {
    open_now?: boolean;
    weekday_text?: string[];
  };
  photos?: { photo_reference: string }[];
  types?: string[];
  price_level?: number;
}

interface RouteInfo {
  distance: number;
  duration: number;
}

const difficultyColors: { [key: number]: string } = {
  1: '#10B981', // Easy - Green
  2: '#FCD34D', // Medium - Yellow
  3: '#EF4444', // Hard - Red
};

const routeTypeOptions = [
  { value: 1, label: 'Trip' },
  { value: 2, label: 'Hiking' },
];

const difficultyOptions = [
  { value: 1, label: 'Easy' },
  { value: 2, label: 'Medium' },
  { value: 3, label: 'Hard' },
];

// Sortable Stop Item Component
interface SortableStopItemProps {
  stop: Stop;
  index: number;
  totalStops: number;
  canMoveUp: boolean;
  canMoveDown: boolean;
  isSelected: boolean;
  onMoveUp: (stopId: string) => void;
  onMoveDown: (stopId: string) => void;
  onRemove: (stopId: string) => void;
  onClick: (stop: Stop, index: number) => void;
}

function SortableStopItem({
  stop,
  index,
  totalStops,
  canMoveUp,
  canMoveDown,
  isSelected,
  onMoveUp,
  onMoveDown,
  onRemove,
  onClick,
}: SortableStopItemProps) {
  const isStart = index === 0;
  const isEnd = index === totalStops - 1;
  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ id: stop.id });

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
    opacity: isDragging ? 0.5 : 1,
  };

  return (
    <div
      ref={setNodeRef}
      style={style}
      className={`p-4 rounded-xl border-2 transition-all cursor-pointer ${
        isDragging ? 'shadow-lg border-[#1C4633]/30' : ''
      } ${
        isSelected
          ? 'ring-2 ring-[#1C4633] ring-offset-2 shadow-lg border-[#1C4633]/30'
          : ''
      } ${
        isStart
          ? 'bg-gradient-to-r from-green-50 to-[#F4F4F2] border-green-200 hover:border-green-400'
          : isEnd
          ? 'bg-gradient-to-r from-red-50 to-[#F4F4F2] border-red-200 hover:border-red-400'
          : 'bg-[#F4F4F2] border-[#1C4633]/10 hover:border-[#DA922B]/40'
      }`}
      onClick={() => onClick(stop, index)}
    >
      <div className="flex items-center justify-between gap-3">
        <div className="flex items-center gap-3 flex-1 min-w-0">
          {/* Drag Handle */}
          <div
            {...attributes}
            {...listeners}
            className="cursor-grab active:cursor-grabbing p-2 hover:bg-white/50 active:bg-white rounded-lg transition-all flex items-center justify-center flex-shrink-0"
            title="Drag to reorder"
            onClick={(e) => e.stopPropagation()}
          >
            <svg
              width="20"
              height="20"
              viewBox="0 0 16 16"
              fill="none"
              xmlns="http://www.w3.org/2000/svg"
              className="text-gray-400"
            >
              <circle cx="4" cy="4" r="1.5" fill="currentColor" />
              <circle cx="12" cy="4" r="1.5" fill="currentColor" />
              <circle cx="4" cy="8" r="1.5" fill="currentColor" />
              <circle cx="12" cy="8" r="1.5" fill="currentColor" />
              <circle cx="4" cy="12" r="1.5" fill="currentColor" />
              <circle cx="12" cy="12" r="1.5" fill="currentColor" />
            </svg>
          </div>
          
          <div className={`w-10 h-10 rounded-xl flex items-center justify-center text-white text-sm font-bold flex-shrink-0 shadow-md ${
            isStart
              ? 'bg-gradient-to-br from-green-500 to-green-600'
              : isEnd
              ? 'bg-gradient-to-br from-red-500 to-red-600'
              : 'bg-gradient-to-br from-[#DA922B] to-[#c77f1f]'
          }`}>
            {isStart ? 'S' : isEnd ? 'E' : index + 1}
          </div>
          <div className="flex-1 min-w-0">
            <div className="text-[10px] font-semibold uppercase tracking-wide text-gray-400 mb-0.5">
              {isStart ? 'Start Point' : isEnd ? 'End Point' : `Stop ${index + 1}`}
            </div>
            <h4 className="font-semibold text-[#1C4633] text-sm">{stop.name}</h4>
            {stop.category && (
              <div className="text-xs text-gray-500 mt-1 px-2 py-0.5 bg-white/50 rounded-md inline-block capitalize">
                {stop.category.replace(/_/g, ' ')}
              </div>
            )}
          </div>
        </div>
        <div className="flex items-center gap-1 flex-shrink-0">
          <button
            onClick={(e) => { e.stopPropagation(); onMoveUp(stop.id); }}
            disabled={!canMoveUp}
            className="p-2 bg-white border border-[#1C4633]/20 rounded-lg hover:bg-[#1C4633]/5 disabled:opacity-30 disabled:cursor-not-allowed transition-colors"
            title="Move up"
          >
            <svg
              width="14"
              height="14"
              viewBox="0 0 12 12"
              fill="none"
              xmlns="http://www.w3.org/2000/svg"
              className="text-[#1C4633]"
            >
              <path
                d="M6 3L3 6H9L6 3Z"
                fill="currentColor"
              />
            </svg>
          </button>
          <button
            onClick={(e) => { e.stopPropagation(); onMoveDown(stop.id); }}
            disabled={!canMoveDown}
            className="p-2 bg-white border border-[#1C4633]/20 rounded-lg hover:bg-[#1C4633]/5 disabled:opacity-30 disabled:cursor-not-allowed transition-colors"
            title="Move down"
          >
            <svg
              width="14"
              height="14"
              viewBox="0 0 12 12"
              fill="none"
              xmlns="http://www.w3.org/2000/svg"
              className="text-[#1C4633]"
            >
              <path
                d="M6 9L3 6H9L6 9Z"
                fill="currentColor"
              />
            </svg>
          </button>
          <button
            onClick={(e) => { e.stopPropagation(); onRemove(stop.id); }}
            className="p-2 text-red-600 hover:text-red-700 hover:bg-red-50 rounded-lg transition-colors"
            title="Remove stop"
          >
            <svg
              width="16"
              height="16"
              viewBox="0 0 16 16"
              fill="none"
              xmlns="http://www.w3.org/2000/svg"
            >
              <path
                d="M12 4L4 12M4 4L12 12"
                stroke="currentColor"
                strokeWidth="2"
                strokeLinecap="round"
              />
            </svg>
          </button>
        </div>
      </div>
    </div>
  );
}

function CreateRoutePageContent() {
  const searchParams = useSearchParams();
  const router = useRouter();
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const { showToast } = useToast();
  const mapRef = useRef<any>(null);
  const [isMounted, setIsMounted] = useState(false);
  const descriptionTextareaRef = useRef<HTMLTextAreaElement>(null);
  const [locationRequested, setLocationRequested] = useState(false);

  // DnD Kit sensors
  const sensors = useSensors(
    useSensor(PointerSensor),
    useSensor(KeyboardSensor, {
      coordinateGetter: sortableKeyboardCoordinates,
    })
  );
  
  // Get route type from URL
  const typeParam = searchParams.get('type');
  const defaultType = typeParam ? parseInt(typeParam) : 1;

  // Mapbox token from environment
  const mapboxToken = process.env.NEXT_PUBLIC_MAPBOX_TOKEN || '';

  // Map state
  const [viewState, setViewState] = useState({
    longitude: 33.3823, // Default to KKTC
    latitude: 35.1856,
    zoom: 10,
  });

  // Sidebar state
  const [sidebarOpen, setSidebarOpen] = useState(false);

  // Stops state
  const [stops, setStops] = useState<Stop[]>([]);
  const [currentRouteGeoJSON, setCurrentRouteGeoJSON] = useState<any>(null);
  const [currentRouteInfo, setCurrentRouteInfo] = useState<RouteInfo | null>(null);

  // User location state
  const [userLocation, setUserLocation] = useState<{ latitude: number; longitude: number } | null>(null);

  // Zoom controls
  const handleZoomIn = () => {
    setViewState((prev) => ({
      ...prev,
      zoom: Math.min(prev.zoom + 1, 22),
      transitionDuration: 300,
    }));
  };

  const handleZoomOut = () => {
    setViewState((prev) => ({
      ...prev,
      zoom: Math.max(prev.zoom - 1, 0),
      transitionDuration: 300,
    }));
  };

  const handleCenterMap = () => {
    if (userLocation) {
      setViewState((prev) => ({
        ...prev,
        longitude: userLocation.longitude,
        latitude: userLocation.latitude,
        zoom: 14,
        transitionDuration: 300,
      }));
    } else if (stops.length > 0) {
      // Center on stops
      const avgLat = stops.reduce((sum, stop) => sum + stop.latitude, 0) / stops.length;
      const avgLng = stops.reduce((sum, stop) => sum + stop.longitude, 0) / stops.length;
      setViewState((prev) => ({
        ...prev,
        longitude: avgLng,
        latitude: avgLat,
        zoom: 13,
        transitionDuration: 300,
      }));
    }
  };
  
  // Search state
  const [searchQuery, setSearchQuery] = useState('');
  const [searchResults, setSearchResults] = useState<any[]>([]);
  const [isSearching, setIsSearching] = useState(false);

  // Form state
  const [formData, setFormData] = useState({
    title: '',
    description: '',
    type: defaultType,
    difficulty: 1,
    isPrivate: false,
  });

  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState('');
  const [coverImage, setCoverImage] = useState<File | null>(null);
  const [coverImagePreview, setCoverImagePreview] = useState<string | null>(null);
  const [isCoverModalOpen, setIsCoverModalOpen] = useState(false);
  
  // Popup state for stop details
  const [selectedStop, setSelectedStop] = useState<{
    stop: Stop;
    index: number;
  } | null>(null);
  const [placeDetails, setPlaceDetails] = useState<PlaceDetails | null>(null);
  const [isLoadingPlaceDetails, setIsLoadingPlaceDetails] = useState(false);

  // Client-side mount check
  useEffect(() => {
    setIsMounted(true);
  }, []);

  // Auth check
  useEffect(() => {
    if (!authLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, authLoading, router]);

  // Get user location on component mount
  useEffect(() => {
    if (!isMounted || locationRequested) return;

    if ('geolocation' in navigator) {
      setLocationRequested(true);
      navigator.geolocation.getCurrentPosition(
        (position) => {
          const { latitude, longitude } = position.coords;
          setUserLocation({ latitude, longitude });
          setViewState((prev) => ({
            ...prev,
            longitude,
            latitude,
            zoom: 12,
            transitionDuration: 300,
          }));
        },
        (error) => {
          console.warn('Error getting user location:', error.message);
        },
        {
          enableHighAccuracy: true,
          timeout: 10000,
          maximumAge: 0,
        }
      );
    }
  }, [isMounted, locationRequested]);

  // Helper function to calculate distance between two coordinates (Haversine formula)
  const getDistance = useCallback((lat1: number, lon1: number, lat2: number, lon2: number): number => {
    const R = 6371; // Radius of the Earth in km
    const dLat = (lat2 - lat1) * Math.PI / 180;
    const dLon = (lon2 - lon1) * Math.PI / 180;
    const a = 
      Math.sin(dLat / 2) * Math.sin(dLat / 2) +
      Math.cos(lat1 * Math.PI / 180) * Math.cos(lat2 * Math.PI / 180) *
      Math.sin(dLon / 2) * Math.sin(dLon / 2);
    const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
    return R * c; // Distance in km
  }, []);

  // Handle search input change with debounce
  useEffect(() => {
    if (!searchQuery.trim()) {
      setSearchResults([]);
      return;
    }
    
    const timer = setTimeout(async () => {
      setIsSearching(true);
      setError('');
      
      try {
        const params = new URLSearchParams({
          query: searchQuery,
        });
        
        if (userLocation) {
          params.append('latitude', userLocation.latitude.toString());
          params.append('longitude', userLocation.longitude.toString());
          params.append('radius', '50000');
        }
        
        const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'https://routecraft.duckdns.org';
        const url = `${backendUrl}/api/config/search-places?${params.toString()}`;
        
        const response = await fetch(url);
        
        if (!response.ok) {
          const errorText = await response.text();
          throw new Error(`HTTP ${response.status}: ${errorText}`);
        }
        
        const data = await response.json();
        
        if (data.status === 'REQUEST_DENIED' || data.status === 'ZERO_RESULTS') {
          setError(data.error_message || 'No results found');
          setSearchResults([]);
          return;
        }
        
        if (data.error_message) {
          setError(data.error_message);
          setSearchResults([]);
          return;
        }
        
        if (data.results && Array.isArray(data.results) && data.results.length > 0) {
          const transformedResults = data.results.map((place: any) => ({
            place_id: place.place_id,
            id: place.place_id,
            text: place.name,
            place_name: place.formatted_address || place.name,
            center: [place.geometry.location.lng, place.geometry.location.lat],
            properties: {
              category: place.types?.[0] || 'establishment',
              rating: place.rating,
              user_ratings_total: place.user_ratings_total,
            },
            googlePlace: {
              name: place.name,
              address: place.formatted_address,
              rating: place.rating,
              types: place.types || [],
              placeId: place.place_id,
            }
          }));
          
          let sortedResults = transformedResults;
          if (userLocation) {
            sortedResults = transformedResults.sort((a: any, b: any) => {
              const distanceA = getDistance(
                userLocation.latitude,
                userLocation.longitude,
                a.center[1],
                a.center[0]
              );
              const distanceB = getDistance(
                userLocation.latitude,
                userLocation.longitude,
                b.center[1],
                b.center[0]
              );
              return distanceA - distanceB;
            });
          }
          
          setSearchResults(sortedResults.slice(0, 10));
          setError('');
        } else {
          setSearchResults([]);
          setError('No results found');
        }
      } catch (error: any) {
        console.error('Search error:', error);
        setError(error?.message || 'An error occurred while searching. Please try again.');
        setSearchResults([]);
      } finally {
        setIsSearching(false);
      }
    }, 500);

    return () => clearTimeout(timer);
  }, [searchQuery, userLocation, getDistance]);

  // Add place as stop
  const addPlaceAsStop = useCallback((feature: any) => {
    const placeName = feature.text || feature.googlePlace?.name || feature.place_name || 'Unknown Place';
    const address = feature.googlePlace?.address || feature.place_name || '';
    const coordinates = feature.center || [0, 0];
    
    let category = 'Location';
    if (feature.googlePlace?.types && feature.googlePlace.types.length > 0) {
      const relevantTypes = feature.googlePlace.types.filter((t: string) => 
        !['establishment', 'point_of_interest', 'location'].includes(t)
      );
      category = relevantTypes[0] || feature.googlePlace.types[0] || 'Location';
      category = category.replace(/_/g, ' ').replace(/\b\w/g, (l: string) => l.toUpperCase());
    }
    
    const newStop: Stop = {
      id: feature.place_id || feature.id || Date.now().toString(),
      name: placeName,
      address: address,
      latitude: coordinates[1],
      longitude: coordinates[0],
      category: category,
      placeId: feature.place_id || feature.googlePlace?.placeId || undefined,
    };

    setStops((prev) => [...prev, newStop]);
    setSearchQuery('');
    setSearchResults([]);
    setError('');
  }, []);

  // Calculate route when stops change
  useEffect(() => {
    if (stops.length >= 2 && mapboxToken) {
      calculateRoute();
    } else {
      setCurrentRouteGeoJSON(null);
      setCurrentRouteInfo(null);
    }
  }, [stops, mapboxToken]);

  // Fetch place details from Google Places API
  const fetchPlaceDetails = async (placeId: string) => {
    setIsLoadingPlaceDetails(true);
    try {
      const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'https://routecraft.duckdns.org';
      const response = await fetch(`${backendUrl}/api/config/place-details?placeId=${encodeURIComponent(placeId)}`);
      if (!response.ok) throw new Error('Failed to fetch place details');
      const data = await response.json();
      if (data.result) {
        setPlaceDetails(data.result);
      }
    } catch (error) {
      console.error('Error fetching place details:', error);
      setPlaceDetails(null);
    } finally {
      setIsLoadingPlaceDetails(false);
    }
  };

  // Handle stop click - fly to location and show popup
  const handleStopClick = useCallback((stop: Stop, index: number) => {
    setSelectedStop({ stop, index });
    setPlaceDetails(null);
    
    // If stop has placeId, fetch details from Google
    if (stop.placeId) {
      fetchPlaceDetails(stop.placeId);
    }
    
    // Fly to the stop location
    if (mapRef.current) {
      const map = mapRef.current.getMap ? mapRef.current.getMap() : mapRef.current;
      if (map && map.flyTo) {
        map.flyTo({
          center: [stop.longitude, stop.latitude - 0.008],
          zoom: Math.max(map.getZoom(), 14),
          duration: 800,
        });
      }
    }
  }, []);

  // Calculate route from stops using Mapbox Directions API
  const calculateRoute = async () => {
    if (!mapboxToken || stops.length < 2) return;

    const coordinates = stops.map((stop) => `${stop.longitude},${stop.latitude}`).join(';');
    const profile = 'driving';
    // Added overview=full for more accurate route geometry
    const url = `https://api.mapbox.com/directions/v5/mapbox/${profile}/${coordinates}?steps=true&geometries=geojson&overview=full&access_token=${mapboxToken}`;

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
      console.error('Error calculating route:', error);
      setError('Failed to calculate route. Please try again.');
    }
  };

  // Remove stop
  const removeStop = (stopId: string) => {
    setStops((prev) => prev.filter((stop) => stop.id !== stopId));
  };

  // Move stop up/down in order
  const moveStop = (stopId: string, direction: 'up' | 'down') => {
    setStops((prev) => {
      const index = prev.findIndex((s) => s.id === stopId);
      if (index === -1) return prev;
      
      const newIndex = direction === 'up' ? index - 1 : index + 1;
      if (newIndex < 0 || newIndex >= prev.length) return prev;

      const newStops = [...prev];
      [newStops[index], newStops[newIndex]] = [newStops[newIndex], newStops[index]];
      return newStops;
    });
  };

  // Handle drag end for reordering stops
  const handleDragEnd = (event: DragEndEvent) => {
    const { active, over } = event;

    if (over && active.id !== over.id) {
      setStops((items) => {
        const oldIndex = items.findIndex((item) => item.id === active.id);
        const newIndex = items.findIndex((item) => item.id === over.id);
        return arrayMove(items, oldIndex, newIndex);
      });
    }
  };

  // Clear all stops
  const clearStops = () => {
    setStops([]);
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

    if (stops.length < 2) {
      setError('Please add at least 2 stops to create a route.');
      return;
    }

    if (!currentRouteGeoJSON) {
      setError('Failed to calculate route. Please try again.');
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

      // Convert stops to StopDto format
      const stopsDto: StopDto[] = stops.map((stop) => ({
        id: stop.id,
        name: stop.name,
        address: stop.address,
        latitude: stop.latitude,
        longitude: stop.longitude,
        category: stop.category || null,
        placeId: stop.placeId || null,
      }));

      const request: CreateTravelPlanRequest = {
        ...formData,
        isPrivate: formData.isPrivate,
        totalDistanceInMeters: currentRouteInfo?.distance || null,
        routePath: coordinates,
        stops: stopsDto,
      };

      const createdPlan = await travelPlansApi.create(request);

      // Upload cover image if provided
      if (coverImage && createdPlan.travelPlanID) {
        try {
          console.log('Uploading cover image for route:', createdPlan.travelPlanID);
          const uploadResult = await travelPlansApi.uploadCoverImage(createdPlan.travelPlanID, coverImage);
          console.log('Cover image uploaded successfully:', uploadResult);
        } catch (imageError: any) {
          console.error('Error uploading cover image:', imageError);
          console.error('Image error details:', {
            message: imageError.message,
            status: imageError.status,
            response: imageError.response
          });
          // Show error toast but don't block route creation
          showToast('Route created successfully, but cover image upload failed. You can upload it later.', 'warning');
        }
      }

      router.push('/routes');
    } catch (err: any) {
      console.error('=== ERROR CREATING TRAVEL PLAN ===');
      console.error('Error object:', err);
      console.error('Error message:', err.message);
      console.error('Error status:', err.status);
      console.error('Error response:', err.response);
      console.error('Full error:', JSON.stringify(err, Object.getOwnPropertyNames(err), 2));
      
      let errorMessage = 'An error occurred while saving the route.';
      
      // Try to get detailed error from response
      if (err.response?.data) {
        console.error('Response data found:', err.response.data);
        
        if (err.response.data.message) {
          errorMessage = err.response.data.message;
        } else if (err.response.data.error) {
          errorMessage = err.response.data.error;
        } else if (typeof err.response.data === 'string') {
          errorMessage = err.response.data;
        }
        
        // Add details if available
        if (err.response.data.details) {
          const details = typeof err.response.data.details === 'string' 
            ? err.response.data.details 
            : JSON.stringify(err.response.data.details);
          errorMessage += `\n\nDetay: ${details.substring(0, 200)}`;
        } else if (err.response.data.innerException) {
          errorMessage += `\n\nInternal Error: ${err.response.data.innerException}`;
        }
      } else if (err.message) {
        errorMessage = err.message;
      }
      
      // Network errors
      if (err.message && err.message.includes('Failed to connect')) {
        errorMessage = 'Backend sunucusuna bağlanılamadı. Lütfen backend\'in çalıştığından emin olun.';
      }
      
      // HTTP status specific messages
      if (err.status === 401) {
        errorMessage = 'Oturum süreniz dolmuş. Lütfen tekrar giriş yapın.';
      } else if (err.status === 403) {
        errorMessage = 'Bu işlem için yetkiniz yok.';
      } else if (err.status === 500) {
        errorMessage = 'Server error occurred. Please try again later.';
      }
      
      console.error('Final error message to display:', errorMessage);
      
      setError(errorMessage);
    } finally {
      setIsSubmitting(false);
    }
  };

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

        <main className="flex-1 lg:ml-64 transition-all duration-300 flex flex-col">
          {/* Top Form Bar */}
          <div className="bg-white border-b border-[#1C4633]/10 p-6 shadow-sm">
            <div className="w-full">
              {error && (
                <div className="mb-4 p-3 bg-red-50 border-l-4 border-red-500 rounded-lg text-red-700 text-sm">
                  {error}
                </div>
              )}

              <form onSubmit={handleSubmit}>
                <div className="flex flex-col md:flex-row md:items-end md:justify-between gap-4">
                  {/* Title */}
                  <div className="w-full md:w-auto md:min-w-[300px] md:max-w-[400px]">
                    <label className="block text-sm font-semibold text-[#1C4633] mb-2">
                      Title *
                    </label>
                    <input
                      type="text"
                      value={formData.title}
                      onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                      className="w-full px-4 py-3 bg-[#F4F4F2] border border-[#1C4633]/20 rounded-xl focus:ring-2 focus:ring-[#1C4633]/30 focus:border-[#1C4633] outline-none text-gray-900 transition-all placeholder:text-gray-400"
                      placeholder="Enter trip title"
                      required
                    />
                  </div>

                  {/* Difficulty, Public Toggle, and Save Button */}
                  <div className="flex items-end gap-3 md:ml-auto">
                    {/* Difficulty */}
                    <div>
                      <label className="block text-sm font-semibold text-[#1C4633] mb-2">
                        Difficulty
                      </label>
                      <div className="flex gap-2">
                        {difficultyOptions.map((option) => {
                          const isSelected = formData.difficulty === option.value;
                          const bgColor = difficultyColors[option.value];
                          return (
                            <button
                              key={option.value}
                              type="button"
                              onClick={() => setFormData({ ...formData, difficulty: option.value })}
                              className={`px-4 py-2.5 rounded-xl font-semibold text-sm transition-all duration-200 ${
                                isSelected
                                  ? 'shadow-lg scale-105 border-2 border-gray-500'
                                  : 'hover:scale-105 border-2 border-transparent opacity-60 hover:opacity-80'
                              }`}
                              style={{
                                backgroundColor: bgColor,
                                color: 'white',
                              }}
                            >
                              {option.label}
                            </button>
                          );
                        })}
                      </div>
                    </div>
                    {/* Public/Private Toggle */}
                    <div className="flex flex-col items-center">
                      <label className="block text-sm font-semibold text-[#1C4633] mb-2">Visibility</label>
                      <button
                        type="button"
                        onClick={() => setFormData({ ...formData, isPrivate: !formData.isPrivate })}
                        className={`px-4 py-2.5 rounded-xl font-semibold text-sm transition-all duration-200 border-2 ${!formData.isPrivate ? 'bg-green-100 border-green-500 text-green-700' : 'bg-gray-100 border-gray-400 text-gray-600'}`}
                        title={!formData.isPrivate ? 'Public route - everyone can see' : 'Private route - only you can see'}
                      >
                        {!formData.isPrivate ? 'Public' : 'Private'}
                      </button>
                    </div>
                    {/* Submit Button */}
                    <button
                      type="submit"
                      disabled={isSubmitting || stops.length < 2}
                      className="px-6 py-2.5 bg-[#DA922B] text-white rounded-xl hover:bg-[#DA922B]/90 transition-all duration-200 disabled:opacity-50 disabled:cursor-not-allowed font-semibold shadow-md hover:shadow-lg disabled:hover:shadow-md whitespace-nowrap"
                    >
                      {isSubmitting ? 'Saving...' : 'Save Trip'}
                    </button>
                  </div>
                </div>

                {/* Route Info Display */}
                {currentRouteInfo && (
                  <div className="flex flex-wrap items-center gap-4 mt-4 pt-4 border-t border-[#1C4633]/10">
                    <div className="flex items-center gap-2">
                      <div className="w-2 h-2 rounded-full bg-[#1C4633]"></div>
                      <span className="text-sm text-gray-600">Distance:</span>
                      <span className="text-sm font-semibold text-[#1C4633]">
                        {(currentRouteInfo.distance / 1000).toFixed(2)} km
                      </span>
                    </div>
                    <div className="flex items-center gap-2">
                      <div className="w-2 h-2 rounded-full bg-[#DA922B]"></div>
                      <span className="text-sm text-gray-600">Duration:</span>
                      <span className="text-sm font-semibold text-[#1C4633]">
                        {Math.floor(currentRouteInfo.duration / 60)} min
                      </span>
                    </div>
                    <div className="flex items-center gap-2">
                      <div className="w-2 h-2 rounded-full bg-[#1C4633]"></div>
                      <span className="text-sm text-gray-600">Stops:</span>
                      <span className="text-sm font-semibold text-[#1C4633]">{stops.length}</span>
                    </div>
                  </div>
                )}
              </form>
            </div>
          </div>

          {/* Map and Stops Panel */}
          <div className="flex flex-1 overflow-hidden">
            {/* Map Area */}
            <div className="flex-1 relative">
              {/* Weather Widget */}
              <WeatherWidget 
                latitude={viewState.latitude} 
                longitude={viewState.longitude} 
                className="absolute top-4 left-4 z-10"
              />
              <Map
                ref={mapRef}
                {...viewState}
                onMove={(evt: any) => setViewState(evt.viewState)}
                mapboxAccessToken={mapboxToken}
                style={{ width: '100%', height: '100%' }}
                mapStyle="mapbox://styles/mapbox/streets-v12"
              >
                {/* User Location Marker */}
                {userLocation && (
                  <Marker longitude={userLocation.longitude} latitude={userLocation.latitude}>
                    <div className="relative">
                      <div className="w-6 h-6 bg-blue-600 rounded-full border-2 border-white shadow-lg"></div>
                      <div className="absolute -bottom-1 left-1/2 transform -translate-x-1/2 w-0 h-0 border-l-4 border-r-4 border-t-4 border-transparent border-t-blue-600"></div>
                      <div className="absolute top-0 left-0 w-6 h-6 bg-blue-600 rounded-full animate-ping opacity-75"></div>
                    </div>
                  </Marker>
                )}

                {/* Stop Markers */}
                {stops.map((stop, index) => {
                  const isStart = index === 0;
                  const isEnd = index === stops.length - 1;
                  const isSelected = selectedStop?.index === index;
                  
                  return (
                    <Marker key={stop.id} longitude={stop.longitude} latitude={stop.latitude}>
                      <div 
                        className="relative cursor-pointer group"
                        onClick={(e) => {
                          e.stopPropagation();
                          handleStopClick(stop, index);
                        }}
                      >
                        <div className={`w-10 h-10 rounded-full border-2 border-white shadow-lg flex items-center justify-center font-bold text-white text-sm transform hover:scale-110 transition-transform ${
                          isStart
                            ? 'bg-gradient-to-br from-green-500 to-green-600'
                            : isEnd
                            ? 'bg-gradient-to-br from-red-500 to-red-600'
                            : 'bg-gradient-to-br from-[#DA922B] to-[#c77f1f]'
                        } ${isSelected ? 'ring-4 ring-[#1C4633]/30 scale-110' : ''}`}>
                          {isStart ? 'S' : isEnd ? 'E' : index + 1}
                        </div>
                        <div className={`absolute -bottom-1 left-1/2 transform -translate-x-1/2 w-0 h-0 border-l-4 border-r-4 border-t-4 border-transparent ${
                          isStart ? 'border-t-green-600' : isEnd ? 'border-t-red-600' : 'border-t-[#DA922B]'
                        }`}></div>
                        {/* Tooltip on hover */}
                        {!isSelected && stop.name && (
                          <div className="absolute bottom-full left-1/2 transform -translate-x-1/2 mb-2 px-3 py-1.5 bg-gray-900/90 text-white text-xs rounded-lg opacity-0 group-hover:opacity-100 transition-opacity whitespace-nowrap pointer-events-none z-50">
                            {stop.name}
                            <div className="absolute top-full left-1/2 transform -translate-x-1/2 border-4 border-transparent border-t-gray-900/90"></div>
                          </div>
                        )}
                      </div>
                    </Marker>
                  );
                })}

                {/* Stop Details Popup */}
                {selectedStop && (
                  <Popup
                    longitude={selectedStop.stop.longitude}
                    latitude={selectedStop.stop.latitude}
                    anchor="top"
                    offset={30}
                    onClose={() => {
                      setSelectedStop(null);
                      setPlaceDetails(null);
                    }}
                    closeButton={true}
                    closeOnClick={false}
                    className="place-details-popup"
                    maxWidth="260px"
                  >
                    <div className="min-w-[240px] max-w-[260px]">
                      {isLoadingPlaceDetails ? (
                        <div className="flex items-center justify-center py-8">
                          <div className="text-center">
                            <div className="animate-spin rounded-full h-6 w-6 border-b-2 border-[#1C4633] mx-auto mb-2"></div>
                            <p className="text-xs text-gray-500">Loading...</p>
                          </div>
                        </div>
                      ) : placeDetails ? (
                        <div>
                          {/* Photo Section */}
                          {placeDetails.photos && placeDetails.photos.length > 0 && (
                            <div className="relative h-24 w-full overflow-hidden">
                              <img
                                src={`${process.env.NEXT_PUBLIC_API_URL || 'https://routecraft.duckdns.org'}/api/config/place-photo?photoReference=${encodeURIComponent(placeDetails.photos[0].photo_reference)}&maxWidth=400`}
                                alt={placeDetails.name}
                                className="w-full h-full object-cover"
                                onError={(e) => {
                                  (e.target as HTMLImageElement).style.display = 'none';
                                }}
                              />
                              {/* Gradient overlay */}
                              <div className="absolute inset-0 bg-gradient-to-t from-black/60 via-transparent to-transparent" />
                              {/* Rating badge on photo */}
                              {placeDetails.rating && (
                                <div className="absolute bottom-2 left-2 flex items-center gap-1 bg-white/95 backdrop-blur-sm px-2 py-1 rounded-md shadow-md">
                                  <svg className="w-3 h-3 text-yellow-400" fill="currentColor" viewBox="0 0 20 20">
                                    <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                                  </svg>
                                  <span className="font-bold text-xs text-gray-800">{placeDetails.rating.toFixed(1)}</span>
                                  {placeDetails.user_ratings_total && (
                                    <span className="text-[10px] text-gray-500">({placeDetails.user_ratings_total})</span>
                                  )}
                                </div>
                              )}
                              {/* Open/Closed badge */}
                              {placeDetails.opening_hours && (
                                <div className={`absolute bottom-2 right-2 px-2 py-0.5 rounded-md text-[10px] font-semibold shadow-md ${
                                  placeDetails.opening_hours.open_now 
                                    ? 'bg-green-500 text-white' 
                                    : 'bg-red-500 text-white'
                                }`}>
                                  {placeDetails.opening_hours.open_now ? 'Open' : 'Closed'}
                                </div>
                              )}
                            </div>
                          )}

                          {/* Content Section */}
                          <div className="p-3 space-y-2">
                            {/* Place Name */}
                            <h3 className="font-bold text-base text-[#1C4633] leading-tight">{placeDetails.name}</h3>
                            
                            {/* Types/Categories */}
                            {placeDetails.types && placeDetails.types.length > 0 && (
                              <div className="flex flex-wrap gap-1">
                                {placeDetails.types.slice(0, 2).map((type, i) => (
                                  <span key={i} className="px-1.5 py-0.5 bg-[#1C4633]/10 text-[#1C4633] text-[10px] rounded-full capitalize">
                                    {type.replace(/_/g, ' ')}
                                  </span>
                                ))}
                                {placeDetails.price_level && (
                                  <span className="px-1.5 py-0.5 bg-yellow-100 text-yellow-700 text-[10px] rounded-full">
                                    {'$'.repeat(placeDetails.price_level)}
                                  </span>
                                )}
                              </div>
                            )}

                            {/* Rating (only if no photo) */}
                            {placeDetails.rating && (!placeDetails.photos || placeDetails.photos.length === 0) && (
                              <div className="flex items-center gap-1.5">
                                <div className="flex items-center gap-0.5">
                                  {[...Array(5)].map((_, i) => (
                                    <svg
                                      key={i}
                                      className={`w-3 h-3 ${i < Math.round(placeDetails.rating!) ? 'text-yellow-400' : 'text-gray-300'}`}
                                      fill="currentColor"
                                      viewBox="0 0 20 20"
                                    >
                                      <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                                    </svg>
                                  ))}
                                </div>
                                <span className="text-xs font-semibold text-gray-700">{placeDetails.rating.toFixed(1)}</span>
                                {placeDetails.user_ratings_total && (
                                  <span className="text-[10px] text-gray-500">({placeDetails.user_ratings_total})</span>
                                )}
                              </div>
                            )}

                            {/* Address */}
                            {placeDetails.formatted_address && (
                              <div className="flex items-start gap-1.5 text-xs text-gray-600">
                                <svg className="w-3 h-3 text-gray-400 mt-0.5 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
                                </svg>
                                <span className="line-clamp-2">{placeDetails.formatted_address}</span>
                              </div>
                            )}

                            {/* Phone */}
                            {placeDetails.formatted_phone_number && (
                              <div className="flex items-center gap-1.5 text-xs text-gray-600">
                                <svg className="w-3 h-3 text-gray-400 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 5a2 2 0 012-2h3.28a1 1 0 01.948.684l1.498 4.493a1 1 0 01-.502 1.21l-2.257 1.13a11.042 11.042 0 005.516 5.516l1.13-2.257a1 1 0 011.21-.502l4.493 1.498a1 1 0 01.684.949V19a2 2 0 01-2 2h-1C9.716 21 3 14.284 3 6V5z" />
                                </svg>
                                <a href={`tel:${placeDetails.formatted_phone_number}`} className="text-[#1C4633] hover:underline font-medium">
                                  {placeDetails.formatted_phone_number}
                                </a>
                              </div>
                            )}

                            {/* Actions */}
                            <div className="flex gap-1.5 pt-2 border-t border-gray-100">
                              {placeDetails.website && (
                                <a
                                  href={placeDetails.website}
                                  target="_blank"
                                  rel="noopener noreferrer"
                                  className="flex-1 flex items-center justify-center gap-1 px-2 py-1.5 bg-[#1C4633] text-white text-xs font-medium rounded-lg hover:bg-[#153726] transition-colors"
                                >
                                  <svg className="w-3 h-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 12a9 9 0 01-9 9m9-9a9 9 0 00-9-9m9 9H3m9 9a9 9 0 01-9-9m9 9c1.657 0 3-4.03 3-9s-1.343-9-3-9m0 18c-1.657 0-3-4.03-3-9s1.343-9 3-9m-9 9a9 9 0 019-9" />
                                  </svg>
                                  Website
                                </a>
                              )}
                              {placeDetails.url && (
                                <a
                                  href={placeDetails.url}
                                  target="_blank"
                                  rel="noopener noreferrer"
                                  className="flex-1 flex items-center justify-center gap-1 px-2 py-1.5 bg-blue-500 text-white text-xs font-medium rounded-lg hover:bg-blue-600 transition-colors"
                                >
                                  <svg className="w-3 h-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7" />
                                  </svg>
                                  Maps
                                </a>
                              )}
                            </div>
                          </div>
                        </div>
                      ) : (
                        /* Fallback when no placeId or details not available */
                        <div className="p-3 pt-6 space-y-1.5">
                          <h3 className="font-bold text-sm text-[#1C4633] pr-6 leading-tight">
                            {selectedStop.stop.name || `Stop ${selectedStop.index + 1}`}
                          </h3>
                          {selectedStop.stop.category && (
                            <span className="inline-block px-1.5 py-0.5 bg-[#1C4633]/10 text-[#1C4633] text-[10px] rounded-full capitalize">
                              {selectedStop.stop.category.replace(/_/g, ' ')}
                            </span>
                          )}
                          {selectedStop.stop.address && (
                            <p className="text-xs text-gray-600 leading-snug">{selectedStop.stop.address}</p>
                          )}
                          <p className="text-[10px] text-gray-400">
                            {selectedStop.stop.latitude.toFixed(5)}, {selectedStop.stop.longitude.toFixed(5)}
                          </p>
                          {!selectedStop.stop.placeId && (
                            <p className="text-[10px] text-gray-400 italic">
                              Detailed info not available
                            </p>
                          )}
                        </div>
                      )}
                    </div>
                  </Popup>
                )}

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

              {/* Vertical Zoom Slider - Right Center */}
              <div className="absolute right-4 top-1/2 transform -translate-y-1/2 z-10">
                <div className="bg-white/60 backdrop-blur-md border border-white/20 rounded-lg shadow-lg relative flex items-center justify-center" style={{ height: '150px', width: '24px', padding: '0' }}>
                  {/* Vertical Slider */}
                  <input
                    type="range"
                    min="0"
                    max="22"
                    step="0.1"
                    value={viewState.zoom}
                    onChange={(e) => {
                      setViewState((prev) => ({
                        ...prev,
                        zoom: parseFloat(e.target.value),
                        transitionDuration: 0,
                      }));
                    }}
                    className="zoom-slider-vertical appearance-none cursor-pointer"
                    title={`Zoom: ${viewState.zoom.toFixed(1)}`}
                  />
                </div>
              </div>

              {/* Zoom Controls - Right Side */}
              <div className="absolute top-4 right-4 z-10">
                <div className="bg-white/70 backdrop-blur-md border border-white/20 rounded-lg shadow-lg p-1 flex flex-col gap-1">
                  <button
                    onClick={handleZoomIn}
                    className="w-[36px] h-[36px] rounded flex items-center justify-center hover:bg-white/60 transition-colors"
                    title="Zoom In"
                  >
                    <svg className="w-4 h-4 text-gray-700" fill="none" stroke="currentColor" viewBox="0 0 24 24" strokeWidth={2.5}>
                      <path strokeLinecap="round" strokeLinejoin="round" d="M12 4.5v15m7.5-7.5h-15" />
                    </svg>
                  </button>
                  <button
                    onClick={handleZoomOut}
                    className="w-[36px] h-[36px] rounded flex items-center justify-center hover:bg-white/60 transition-colors"
                    title="Zoom Out"
                  >
                    <svg className="w-4 h-4 text-gray-700" fill="none" stroke="currentColor" viewBox="0 0 24 24" strokeWidth={2.5}>
                      <path strokeLinecap="round" strokeLinejoin="round" d="M19.5 12h-15" />
                    </svg>
                  </button>
                  <button
                    onClick={handleCenterMap}
                    className="w-[36px] h-[36px] rounded flex items-center justify-center hover:bg-white/60 transition-colors"
                    title="Center Map"
                  >
                    <svg className="w-4 h-4 text-gray-700" fill="none" stroke="currentColor" viewBox="0 0 24 24" strokeWidth={2}>
                      <path strokeLinecap="round" strokeLinejoin="round" d="M15 10.5a3 3 0 11-6 0 3 3 0 016 0z" />
                      <path strokeLinecap="round" strokeLinejoin="round" d="M19.5 10.5c0 7.142-7.5 11.25-7.5 11.25S4.5 17.642 4.5 10.5a7.5 7.5 0 1115 0z" />
                    </svg>
                  </button>
                </div>
              </div>

              {/* Search Box */}
              <div className="absolute top-4 left-1/2 transform -translate-x-1/2 z-10 w-full max-w-xl px-4">
                <div className="relative">
                  <div className="absolute left-4 top-1/2 transform -translate-y-1/2 z-10 pointer-events-none">
                    <svg className="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                    </svg>
                  </div>
                  <input
                    type="text"
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                    placeholder="Search for cafes, restaurants, historic places..."
                    className="w-full pl-12 pr-12 py-3.5 bg-white/95 backdrop-blur-md border border-[#1C4633]/20 rounded-xl shadow-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/30 focus:border-[#1C4633] text-gray-900 placeholder-gray-400 transition-all"
                  />
                  {isSearching && (
                    <div className="absolute right-4 top-1/2 transform -translate-y-1/2">
                      <div className="animate-spin rounded-full h-5 w-5 border-2 border-[#1C4633] border-t-transparent"></div>
                    </div>
                  )}
                  
                  {/* Search Results Dropdown */}
                  {searchResults.length > 0 && (
                    <div className="absolute top-full left-0 right-0 mt-2 bg-white rounded-xl shadow-xl border border-[#1C4633]/10 max-h-96 overflow-y-auto z-50">
                      {searchResults.map((feature, index) => {
                        const placeName = feature.text || feature.googlePlace?.name || feature.place_name || 'Unknown Place';
                        const address = feature.googlePlace?.address || feature.place_name || '';
                        const rating = feature.googlePlace?.rating || feature.properties?.rating;
                        const category = feature.properties?.category || (feature.googlePlace?.types?.[0] ? feature.googlePlace.types[0].replace(/_/g, ' ') : '');
                        
                        return (
                          <button
                            key={feature.place_id || feature.id || index}
                            type="button"
                            onClick={() => addPlaceAsStop(feature)}
                            className="w-full px-5 py-4 text-left hover:bg-[#F4F4F2] transition-colors border-b border-gray-100 last:border-b-0 first:rounded-t-xl last:rounded-b-xl"
                          >
                            <div className="flex items-start justify-between">
                              <div className="flex-1">
                                <div className="font-semibold text-[#1C4633]">{placeName}</div>
                                {address && <div className="text-sm text-gray-600 mt-1">{address}</div>}
                                {category && (
                                  <div className="text-xs text-gray-500 mt-1.5 px-2 py-0.5 bg-gray-100 rounded-md inline-block capitalize">
                                    {category}
                                  </div>
                                )}
                              </div>
                              {rating && (
                                <div className="flex items-center ml-3 text-sm text-[#DA922B] font-semibold">
                                  <span>★</span>
                                  <span className="ml-1">{rating.toFixed(1)}</span>
                                </div>
                              )}
                            </div>
                          </button>
                        );
                      })}
                    </div>
                  )}
                </div>
              </div>
            </div>

            {/* Right Panel - Description and Stops List */}
            <div className="w-[500px] bg-white border-l border-[#1C4633]/10 flex flex-col">
              {/* Description & Cover Image Section */}
              <div className="p-6 border-b border-[#1C4633]/10">
                <div className="flex gap-4">
                  {/* Description */}
                  <div className="flex-1">
                    <h3 className="text-lg font-bold text-[#1C4633] mb-3">Description</h3>
                    <textarea
                      ref={descriptionTextareaRef}
                      value={formData.description}
                      onChange={(e) => {
                        setFormData({ ...formData, description: e.target.value });
                        if (descriptionTextareaRef.current) {
                          descriptionTextareaRef.current.style.height = 'auto';
                          descriptionTextareaRef.current.style.height = `${Math.max(90, descriptionTextareaRef.current.scrollHeight)}px`;
                        }
                      }}
                      className="w-full px-4 py-3 bg-[#F4F4F2] border border-[#1C4633]/20 rounded-xl focus:ring-2 focus:ring-[#1C4633]/30 focus:border-[#1C4633] outline-none text-gray-900 transition-all placeholder:text-gray-400 resize-none text-sm"
                      placeholder="Describe your trip..."
                      rows={3}
                      style={{ minHeight: '90px', height: '90px' }}
                    />
                  </div>

                  {/* Cover Image Compact Card */}
                  <div className="w-[120px] flex-shrink-0">
                    <h3 className="text-lg font-bold text-[#1C4633] mb-3">Cover</h3>
                    <input
                      type="file"
                      accept="image/*"
                      onChange={(e) => {
                        const file = e.target.files?.[0];
                        if (file) {
                          setCoverImage(file);
                          const reader = new FileReader();
                          reader.onloadend = () => {
                            setCoverImagePreview(reader.result as string);
                          };
                          reader.readAsDataURL(file);
                        }
                      }}
                      className="hidden"
                      id="cover-image-upload"
                    />
                    <div className="relative w-full aspect-[4/3] rounded-xl border-2 border-dashed border-[#1C4633]/30 hover:border-[#1C4633]/50 transition-all bg-[#F4F4F2] overflow-hidden cursor-pointer group">
                      {coverImagePreview ? (
                        <>
                          <img
                            src={coverImagePreview}
                            alt="Cover preview"
                            className="w-full h-full object-cover"
                          />
                          <div 
                            onClick={(e) => {
                              e.stopPropagation();
                              setIsCoverModalOpen(true);
                            }}
                            className="absolute inset-0 bg-black/0 group-hover:bg-black/40 transition-colors flex items-center justify-center cursor-pointer"
                          >
                            <div className="opacity-0 group-hover:opacity-100 transition-opacity flex gap-1">
                              <button
                                type="button"
                                onClick={(e) => {
                                  e.stopPropagation();
                                  setIsCoverModalOpen(true);
                                }}
                                className="p-1.5 bg-white/90 rounded-lg hover:bg-white transition-colors"
                                title="Preview"
                              >
                                <svg className="w-4 h-4 text-[#1C4633]" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                                </svg>
                              </button>
                              <button
                                type="button"
                                onClick={(e) => {
                                  e.stopPropagation();
                                  setCoverImage(null);
                                  setCoverImagePreview(null);
                                  const input = document.getElementById('cover-image-upload') as HTMLInputElement;
                                  if (input) input.value = '';
                                }}
                                className="p-1.5 bg-red-500 rounded-lg hover:bg-red-600 transition-colors"
                                title="Remove"
                              >
                                <svg className="w-4 h-4 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
                                </svg>
                              </button>
                            </div>
                          </div>
                        </>
                      ) : (
                        <label 
                          htmlFor="cover-image-upload" 
                          className="w-full h-full flex flex-col items-center justify-center text-[#1C4633]/50 group-hover:text-[#1C4633] transition-colors cursor-pointer"
                        >
                          <svg className="w-8 h-8 mb-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z" />
                          </svg>
                          <span className="text-[10px] font-medium">Add Image</span>
                        </label>
                      )}
                    </div>
                  </div>
                </div>
              </div>

              {/* Cover Image Modal */}
              {isCoverModalOpen && (
                <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/60 backdrop-blur-sm" onClick={() => setIsCoverModalOpen(false)}>
                  <div className="relative bg-white rounded-2xl shadow-2xl max-w-2xl w-full max-h-[85vh] overflow-hidden" onClick={(e) => e.stopPropagation()}>
                    {/* Modal Header */}
                    <div className="flex items-center justify-between p-4 border-b border-gray-200">
                      <h3 className="text-lg font-bold text-[#1C4633]">Cover Image</h3>
                      <button
                        onClick={() => setIsCoverModalOpen(false)}
                        className="p-2 hover:bg-gray-100 rounded-lg transition-colors"
                      >
                        <svg className="w-5 h-5 text-gray-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
                        </svg>
                      </button>
                    </div>
                    
                    {/* Modal Content */}
                    <div className="p-4">
                      {coverImagePreview ? (
                        <div className="relative">
                          <img
                            src={coverImagePreview}
                            alt="Cover preview"
                            className="w-full max-h-[60vh] object-contain rounded-xl bg-gray-50"
                          />
                        </div>
                      ) : (
                        <div className="aspect-video bg-[#F4F4F2] rounded-xl flex items-center justify-center">
                          <p className="text-gray-400">No image selected</p>
                        </div>
                      )}
                    </div>

                    {/* Modal Actions */}
                    <div className="flex gap-3 p-4 border-t border-gray-200 bg-gray-50">
                      <label
                        htmlFor="cover-image-upload-modal"
                        className="flex-1 flex items-center justify-center gap-2 px-4 py-2.5 bg-[#1C4633] text-white rounded-xl hover:bg-[#1C4633]/90 transition-colors cursor-pointer font-medium"
                      >
                        <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z" />
                        </svg>
                        {coverImagePreview ? 'Change Image' : 'Select Image'}
                      </label>
                      <input
                        type="file"
                        accept="image/*"
                        onChange={(e) => {
                          const file = e.target.files?.[0];
                          if (file) {
                            setCoverImage(file);
                            const reader = new FileReader();
                            reader.onloadend = () => {
                              setCoverImagePreview(reader.result as string);
                            };
                            reader.readAsDataURL(file);
                          }
                        }}
                        className="hidden"
                        id="cover-image-upload-modal"
                      />
                      {coverImagePreview && (
                        <button
                          type="button"
                          onClick={() => {
                            setCoverImage(null);
                            setCoverImagePreview(null);
                            const input = document.getElementById('cover-image-upload') as HTMLInputElement;
                            const inputModal = document.getElementById('cover-image-upload-modal') as HTMLInputElement;
                            if (input) input.value = '';
                            if (inputModal) inputModal.value = '';
                          }}
                          className="px-4 py-2.5 bg-red-500 text-white rounded-xl hover:bg-red-600 transition-colors font-medium"
                        >
                          Remove
                        </button>
                      )}
                    </div>
                  </div>
                </div>
              )}

              {/* Stops List */}
              <div className="flex-1 overflow-y-auto p-6">
                <div className="flex justify-between items-center mb-6">
                  <h3 className="text-xl font-bold text-[#1C4633]">Trip Stops</h3>
                  {stops.length > 0 && (
                    <button
                      onClick={clearStops}
                      className="text-sm text-red-600 hover:text-red-700 font-semibold px-3 py-1.5 rounded-lg hover:bg-red-50 transition-colors"
                    >
                      Clear All
                    </button>
                  )}
                </div>

                {stops.length === 0 ? (
                  <div className="text-center py-12 text-gray-500">
                    <div className="w-16 h-16 mx-auto mb-4 rounded-full bg-[#F4F4F2] flex items-center justify-center">
                      <svg className="w-8 h-8 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
                      </svg>
                    </div>
                    <p className="font-medium mb-1">No stops added yet</p>
                    <p className="text-sm text-gray-400">Search for places using the search box above</p>
                  </div>
              ) : (
                <DndContext
                  sensors={sensors}
                  collisionDetection={closestCenter}
                  onDragEnd={handleDragEnd}
                >
                  <SortableContext
                    items={stops.map((stop) => stop.id)}
                    strategy={verticalListSortingStrategy}
                  >
                    <div className="space-y-3">
                      {stops.map((stop, index) => (
                        <SortableStopItem
                          key={stop.id}
                          stop={stop}
                          index={index}
                          totalStops={stops.length}
                          canMoveUp={index > 0}
                          canMoveDown={index < stops.length - 1}
                          isSelected={selectedStop?.index === index}
                          onMoveUp={(stopId) => moveStop(stopId, 'up')}
                          onMoveDown={(stopId) => moveStop(stopId, 'down')}
                          onRemove={removeStop}
                          onClick={handleStopClick}
                        />
                      ))}
                    </div>
                  </SortableContext>
                </DndContext>
              )}
              </div>
            </div>
          </div>
        </main>
      </div>
    </div>
  );
}

export default function CreateRoutePage() {
  return (
    <Suspense fallback={
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    }>
      <CreateRoutePageContent />
    </Suspense>
  );
}
