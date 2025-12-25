'use client';

import { useState, useEffect } from 'react';
import Link from 'next/link';
import { useRouter, usePathname } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { userApi, UserProfile } from '@/lib/api/user';
import NotificationBell from './NotificationBell';

interface HeaderProps {
  onSearch?: (query: string) => void;
}

const getImageUrl = (imageUrl?: string | null) => {
  if (!imageUrl) return null;
  if (imageUrl.startsWith('http')) return imageUrl;
  return `${process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5007'}${imageUrl}`;
};

export default function Header({ onSearch }: HeaderProps) {
  const { isAuthenticated, user, logout } = useAuth();
  const router = useRouter();
  const pathname = usePathname();
  const [profile, setProfile] = useState<UserProfile | null>(null);

  useEffect(() => {
    if (isAuthenticated) {
      userApi.getProfile()
        .then(setProfile)
        .catch(console.error);
    } else {
      setProfile(null);
    }
  }, [isAuthenticated]);

  const handleLogout = () => {
    logout();
    router.push('/login');
  };

  return (
    <header className="bg-white border-b border-[#1C4633]/20 h-16 flex items-center justify-between px-4 md:px-6 sticky top-0 z-50 shadow-sm flex-shrink-0">
      {/* Logo */}
      <Link href="/" className="flex items-center gap-0">
        <div className="w-8 h-8 rounded-lg flex items-center justify-center overflow-hidden">
          <img 
            src="/logo.png" 
            alt="RouteCraft Logo" 
            className="w-full h-full object-contain"
          />
        </div>
        <span className="text-xl font-bold">
          <span className="text-[#1C4633]">oute</span>
          <span className="text-[#DA922B]">Craft</span>
        </span>
      </Link>

      {/* User Menu */}
      <div className="flex items-center space-x-4">
        <Link
          href="/discover"
          className="px-4 py-2 text-sm font-medium text-gray-700 hover:text-[#1C4633] transition-colors"
        >
          Discover
        </Link>
        {isAuthenticated ? (
          <>
            <NotificationBell />
            <Link
              href="/profile"
              className={`w-10 h-10 rounded-full flex items-center justify-center font-semibold hover:opacity-90 transition-all cursor-pointer overflow-hidden ring-2 ring-[#1C4633]/20 ${
                getImageUrl(profile?.profileImageUrl) ? 'bg-white' : 'bg-gradient-to-br from-[#1C4633] to-[#DA922B] text-white'
              }`}
              title={profile?.userName || user?.email}
            >
              {getImageUrl(profile?.profileImageUrl) ? (
                <img 
                  src={getImageUrl(profile?.profileImageUrl)!} 
                  alt={profile?.userName || 'Profile'} 
                  className="w-full h-full object-cover" 
                />
              ) : (
                (profile?.userName?.[0] || user?.email?.charAt(0) || 'U').toUpperCase()
              )}
            </Link>
            <button
              onClick={handleLogout}
              className="px-4 py-2 text-sm font-medium text-gray-700 hover:text-[#1C4633] transition-colors"
            >
              Logout
            </button>
          </>
        ) : (
          <div className="flex items-center space-x-3">
            <Link
              href="/login"
              className="px-4 py-2 text-sm font-medium text-gray-700 hover:text-[#1C4633] transition-colors"
            >
              Login
            </Link>
            <Link
              href="/register"
              className="px-4 py-2 text-sm font-medium text-white bg-[#DA922B] rounded-lg hover:bg-[#DA922B]/90 transition-colors"
            >
              Sign Up
            </Link>
          </div>
        )}
      </div>
    </header>
  );
}
