'use client';

import { useState } from 'react';
import Link from 'next/link';
import { useRouter, usePathname } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import NotificationBell from './NotificationBell';

interface HeaderProps {
  onSearch?: (query: string) => void;
}

export default function Header({ onSearch }: HeaderProps) {
  const { isAuthenticated, user, logout } = useAuth();
  const router = useRouter();
  const pathname = usePathname();
  const [searchQuery, setSearchQuery] = useState('');

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    if (onSearch) {
      onSearch(searchQuery);
    }
  };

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

      {/* Search Bar */}
      {isAuthenticated && (
        <form onSubmit={handleSearch} className="flex-1 max-w-2xl mx-4 md:mx-8 hidden md:block">
          <div className="relative">
            <input
              type="text"
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              placeholder="Search routes..."
              className="w-full px-4 pl-10 py-2 bg-white border border-[#1C4633]/30 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] text-gray-900 placeholder-gray-400"
            />
            <svg
              className="absolute left-3 top-1/2 transform -translate-y-1/2 w-5 h-5 text-[#1C4633]"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
              />
            </svg>
          </div>
        </form>
      )}

      {/* User Menu */}
      <div className="flex items-center space-x-4">
        {isAuthenticated ? (
          <>
            <Link
              href="/feed"
              className="px-4 py-2 text-sm font-medium text-gray-700 hover:text-[#1C4633] transition-colors hidden md:block"
            >
              Feed
            </Link>
            <Link
              href="/discover"
              className="px-4 py-2 text-sm font-medium text-gray-700 hover:text-[#1C4633] transition-colors hidden md:block"
            >
              Discover
            </Link>
            <NotificationBell />
            <Link
              href="/profile"
              className="w-10 h-10 rounded-full bg-[#1C4633] flex items-center justify-center text-white font-semibold hover:bg-[#1C4633]/90 transition-colors cursor-pointer"
              title={user?.email}
            >
              {user?.email?.charAt(0).toUpperCase() || 'U'}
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
