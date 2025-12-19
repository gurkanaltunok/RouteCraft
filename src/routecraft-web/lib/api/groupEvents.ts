import { apiClient } from './client';

export interface GroupEventDto {
  groupEventID: number;
  groupID: number;
  groupName: string;
  title: string;
  description: string;
  eventDate: string;
  endDate: string | null;
  location: string | null;
  latitude: number | null;
  longitude: number | null;
  maxParticipants: number | null;
  currentParticipants: number;
  createdByUserId: string;
  createdByUserName: string;
  createdAt: string;
  isUserParticipating: boolean;
}

export interface CreateGroupEventDto {
  groupID: number;
  title: string;
  description: string;
  eventDate: string;
  endDate?: string | null;
  location?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  maxParticipants?: number | null;
}

export const groupEventsApi = {
  getGroupEvents: async (groupId: number): Promise<GroupEventDto[]> => {
    return apiClient.get<GroupEventDto[]>(`/api/groupevents/group/${groupId}`);
  },

  createEvent: async (event: CreateGroupEventDto): Promise<GroupEventDto> => {
    return apiClient.post<GroupEventDto>('/api/groupevents', event);
  },

  joinEvent: async (eventId: number): Promise<void> => {
    return apiClient.post<void>(`/api/groupevents/${eventId}/join`, {});
  },

  leaveEvent: async (eventId: number): Promise<void> => {
    return apiClient.post<void>(`/api/groupevents/${eventId}/leave`, {});
  },
};

