'use client';

import React, { useState, useEffect, useRef } from 'react';
import { notificationsApi, NotificationDto } from '@/lib/api/notifications';
import { groupsApi } from '@/lib/api/groups';
import { chatApi } from '@/lib/api/chat';
import { useAuth } from '@/contexts/AuthContext';
import { useToast } from '@/contexts/ToastContext';
import { useRouter } from 'next/navigation';
import Link from 'next/link';

export default function NotificationBell() {
  const { isAuthenticated } = useAuth();
  const { showToast } = useToast();
  const router = useRouter();
  const [notifications, setNotifications] = useState<NotificationDto[]>([]);
  const [unreadCount, setUnreadCount] = useState(0);
  const [isOpen, setIsOpen] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const dropdownRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!isAuthenticated) return;

    loadUnreadCount();
    loadNotifications();

    // Refresh every 30 seconds
    const interval = setInterval(() => {
      loadUnreadCount();
      if (isOpen) {
        loadNotifications();
      }
    }, 30000);

    return () => clearInterval(interval);
  }, [isAuthenticated, isOpen]);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target as Node)) {
        setIsOpen(false);
      }
    };

    if (isOpen) {
      document.addEventListener('mousedown', handleClickOutside);
    }

    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, [isOpen]);

  const loadUnreadCount = async () => {
    if (!isAuthenticated) return;
    
    try {
      const count = await notificationsApi.getUnreadCount();
      setUnreadCount(count);
    } catch (error: any) {
      // Silently fail if unauthorized - user might not be logged in yet
      if (error?.status !== 401) {
        console.error('Error loading unread count:', error);
      }
    }
  };

  const loadNotifications = async () => {
    if (!isAuthenticated) return;
    
    setIsLoading(true);
    try {
      const data = await notificationsApi.getNotifications(false, 0, 20);
      setNotifications(data);
    } catch (error: any) {
      // Only show error if it's not a 401 (unauthorized) - user might not be logged in yet
      if (error?.status !== 401) {
        console.error('Error loading notifications:', error);
        showToast('Error loading notifications', 'error');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const handleMarkAsRead = async (notificationId: number) => {
    try {
      await notificationsApi.markAsRead(notificationId);
      setNotifications((prev) =>
        prev.map((n) => (n.notificationID === notificationId ? { ...n, isRead: true } : n))
      );
      setUnreadCount((prev) => Math.max(0, prev - 1));
    } catch (error) {
      console.error('Error marking notification as read:', error);
    }
  };

  const handleMarkAllAsRead = async () => {
    try {
      await notificationsApi.markAllAsRead();
      setNotifications((prev) => prev.map((n) => ({ ...n, isRead: true })));
      setUnreadCount(0);
      showToast('All notifications marked as read', 'success');
    } catch (error) {
      console.error('Error marking all as read:', error);
      showToast('Error marking all as read', 'error');
    }
  };

  const handleAcceptGroupInvitation = async (notificationId: number, groupId: string) => {
    try {
      await groupsApi.acceptInvitation(notificationId);
      showToast('Successfully joined the group', 'success');
      // Notification is deleted by backend, so reload notifications
      loadNotifications();
      router.push(`/groups/${groupId}`);
      setIsOpen(false);
    } catch (error: any) {
      console.error('Error accepting group invitation:', error);
      showToast(error.message || 'Error accepting invitation', 'error');
    }
  };

  const handleRejectGroupInvitation = async (notificationId: number) => {
    try {
      await groupsApi.rejectInvitation(notificationId);
      showToast('Invitation rejected', 'info');
      // Notification is deleted by backend, so reload notifications
      loadNotifications();
    } catch (error: any) {
      console.error('Error rejecting group invitation:', error);
      showToast(error.message || 'Error rejecting invitation', 'error');
    }
  };

  const handleMessageNotificationClick = async (notification: NotificationDto) => {
    if (!notification.relatedEntityId) return;
    
    try {
      const messageId = parseInt(notification.relatedEntityId, 10);
      if (isNaN(messageId)) return;

      const privateChatId = await chatApi.getPrivateChatIdByMessageId(messageId);
      if (privateChatId) {
        // Dispatch custom event to open chat
        window.dispatchEvent(new CustomEvent('openChat', { 
          detail: { privateChatId } 
        }));
        
        // Mark notification as read
        await handleMarkAsRead(notification.notificationID);
        setIsOpen(false);
      }
    } catch (error) {
      console.error('Error opening chat from notification:', error);
      showToast('Error opening chat', 'error');
    }
  };

  const getNotificationLink = (notification: NotificationDto): string => {
    switch (notification.type) {
      case 1: // Follow
        return `/profile/${notification.relatedEntityId}`;
      case 2: // Message
        return '#'; // Will be handled by onClick
      case 3: // Comment
      case 4: // Rating
      case 5: // Favorite
        return '#'; // Navigate to related travel plan
      case 6: // GroupInvitation
        return `/groups/${notification.relatedEntityId}`;
      default:
        return '#';
    }
  };

  const formatTime = (dateString: string) => {
    const date = new Date(dateString);
    const now = new Date();
    const diff = now.getTime() - date.getTime();
    const minutes = Math.floor(diff / 60000);
    const hours = Math.floor(diff / 3600000);
    const days = Math.floor(diff / 86400000);

    if (minutes < 1) return 'Just now';
    if (minutes < 60) return `${minutes}m ago`;
    if (hours < 24) return `${hours}h ago`;
    if (days < 7) return `${days}d ago`;
    return date.toLocaleDateString('en-US', {
      timeZone: 'Europe/Istanbul' // GMT+2
    });
  };

  if (!isAuthenticated) return null;

  return (
    <div className="relative" ref={dropdownRef}>
      <button
        onClick={() => {
          setIsOpen(!isOpen);
          if (!isOpen) {
            loadNotifications();
          }
        }}
        className="relative p-2 text-gray-700 hover:text-[#1C4633] transition-colors"
        aria-label="Notifications"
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
            d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9"
          />
        </svg>
        {unreadCount > 0 && (
          <span className="absolute top-0 right-0 block h-5 w-5 rounded-full bg-red-500 text-white text-xs font-bold flex items-center justify-center">
            {unreadCount > 9 ? '9+' : unreadCount}
          </span>
        )}
      </button>

      {isOpen && (
        <div className="absolute right-0 mt-2 w-96 bg-white rounded-lg shadow-xl border border-gray-200 z-50 max-h-[600px] flex flex-col">
          {/* Header */}
          <div className="p-4 border-b border-gray-200 flex items-center justify-between">
            <h3 className="font-semibold text-gray-900">Notifications</h3>
            {unreadCount > 0 && (
              <button
                onClick={handleMarkAllAsRead}
                className="text-sm text-[#1C4633] hover:underline"
              >
                Mark all as read
              </button>
            )}
          </div>

          {/* Notifications List */}
          <div className="flex-1 overflow-y-auto">
            {isLoading ? (
              <div className="p-4 text-center text-gray-500">Loading...</div>
            ) : notifications.length === 0 ? (
              <div className="p-8 text-center text-gray-500">
                <p>No notifications</p>
              </div>
            ) : (
              <div className="divide-y divide-gray-100">
                {notifications.map((notification) => (
                  <div
                    key={notification.notificationID}
                    onClick={async () => {
                      if (notification.type === 2) {
                        // Message notification - open chat
                        await handleMessageNotificationClick(notification);
                      } else {
                        // Other notifications - navigate to link
                        const link = getNotificationLink(notification);
                        if (link && link !== '#') {
                          router.push(link);
                          setIsOpen(false);
                        }
                        await handleMarkAsRead(notification.notificationID);
                      }
                    }}
                    className={`block p-4 hover:bg-gray-50 transition-colors cursor-pointer ${
                      !notification.isRead ? 'bg-blue-50' : ''
                    }`}
                  >
                    <div className="flex items-start gap-3">
                      <div className="flex-shrink-0">
                        {!notification.isRead && (
                          <div className="w-2 h-2 rounded-full bg-[#1C4633] mt-2"></div>
                        )}
                      </div>
                      <div className="flex-1 min-w-0">
                        <p className="font-semibold text-gray-900 text-sm">{notification.title}</p>
                        <p className="text-gray-600 text-sm mt-1">{notification.message}</p>
                        <p className="text-xs text-gray-400 mt-2">{formatTime(notification.createdAt)}</p>
                        {notification.type === 6 && notification.relatedEntityId && (
                          <div className="mt-3 flex gap-2">
                            <button
                              onClick={(e) => {
                                e.preventDefault();
                                e.stopPropagation();
                                handleAcceptGroupInvitation(notification.notificationID, notification.relatedEntityId!);
                              }}
                              className="px-4 py-1.5 bg-[#DA922B] text-white text-sm rounded-lg hover:bg-[#DA922B]/90 transition-colors font-medium"
                            >
                              Accept
                            </button>
                            <button
                              onClick={(e) => {
                                e.preventDefault();
                                e.stopPropagation();
                                handleRejectGroupInvitation(notification.notificationID);
                              }}
                              className="px-4 py-1.5 bg-gray-200 text-gray-700 text-sm rounded-lg hover:bg-gray-300 transition-colors font-medium"
                            >
                              Decline
                            </button>
                          </div>
                        )}
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  );
}

