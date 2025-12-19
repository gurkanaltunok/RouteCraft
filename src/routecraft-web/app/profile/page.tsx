'use client';

import { useState, useEffect, useRef } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { authApi } from '@/lib/api/auth';
import { userApi, UserProfile } from '@/lib/api/user';
import { followApi } from '@/lib/api/follow';
import Header from '../components/Header';

export default function ProfilePage() {
  const router = useRouter();
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const [profile, setProfile] = useState<UserProfile | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isEditing, setIsEditing] = useState(false);
  const [isSaving, setIsSaving] = useState(false);
  const [isUploading, setIsUploading] = useState(false);
  
  // Follow stats
  const [followerCount, setFollowerCount] = useState(0);
  const [followingCount, setFollowingCount] = useState(0);
  
  // Form state
  const [editData, setEditData] = useState({
    userName: '',
    bio: '',
  });

  // Email verification state
  const [emailVerified, setEmailVerified] = useState<boolean | null>(null);
  const [isSendingCode, setIsSendingCode] = useState(false);
  const [isVerifying, setIsVerifying] = useState(false);
  const [verificationCode, setVerificationCode] = useState('');
  const [showVerificationInput, setShowVerificationInput] = useState(false);
  const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const fileInputRef = useRef<HTMLInputElement>(null);

  useEffect(() => {
    if (!authLoading && !isAuthenticated) {
      router.push('/login');
    }
  }, [isAuthenticated, authLoading, router]);

  useEffect(() => {
    if (isAuthenticated) {
      loadProfile();
      checkEmailVerificationStatus();
      loadFollowStats();
    }
  }, [isAuthenticated]);

  const loadProfile = async () => {
    try {
      setIsLoading(true);
      const userProfile = await userApi.getProfile();
      setProfile(userProfile);
      setEditData({
        userName: userProfile.userName,
        bio: userProfile.bio || '',
      });
      // Load follow stats after profile is loaded
      if (userProfile.id) {
        try {
          const followProfile = await followApi.getUserProfile(userProfile.id);
          setFollowerCount(followProfile.followerCount);
          setFollowingCount(followProfile.followingCount);
        } catch (error) {
          console.error('Error loading follow stats:', error);
        }
      }
    } catch (error: any) {
      console.error('Error loading profile:', error);
      const errorMessage = error?.message || 'Failed to load profile.';
      setMessage({ type: 'error', text: errorMessage });
    } finally {
      setIsLoading(false);
    }
  };

  const checkEmailVerificationStatus = async () => {
    try {
      const response = await authApi.getEmailStatus();
      setEmailVerified(response.emailVerified);
    } catch (error) {
      console.error('Error checking email status:', error);
      setEmailVerified(false);
    }
  };

  const loadFollowStats = async () => {
    try {
      if (profile?.id) {
        const userProfile = await followApi.getUserProfile(profile.id);
        setFollowerCount(userProfile.followerCount);
        setFollowingCount(userProfile.followingCount);
      }
    } catch (error) {
      console.error('Error loading follow stats:', error);
    }
  };

  const handleEdit = () => {
    setIsEditing(true);
  };

  const handleCancel = () => {
    if (profile) {
      setEditData({
        userName: profile.userName,
        bio: profile.bio || '',
      });
    }
    setIsEditing(false);
    setMessage(null);
  };

  const handleSave = async () => {
    if (!profile) return;

    setIsSaving(true);
    setMessage(null);

    try {
      const updated = await userApi.updateProfile({
        userName: editData.userName.trim(),
        bio: editData.bio.trim() || undefined,
      });
      setProfile(updated);
      setIsEditing(false);
      setMessage({ type: 'success', text: 'Profile updated successfully!' });
    } catch (error: any) {
      setMessage({ type: 'error', text: error.message || 'Failed to update profile.' });
    } finally {
      setIsSaving(false);
    }
  };

  const handleImageClick = () => {
    fileInputRef.current?.click();
  };

  const handleImageChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    // Validate file type
    const validTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/webp'];
    if (!validTypes.includes(file.type)) {
      setMessage({ type: 'error', text: 'Invalid file type. Please select a JPG, PNG, GIF, or WEBP image.' });
      return;
    }

    // Validate file size (5MB)
    if (file.size > 5 * 1024 * 1024) {
      setMessage({ type: 'error', text: 'File size exceeds 5MB limit.' });
      return;
    }

    setIsUploading(true);
    setMessage(null);

    try {
      const result = await userApi.uploadProfileImage(file);
      if (profile) {
        setProfile({ ...profile, profileImageUrl: result.imageUrl });
      }
      setMessage({ type: 'success', text: 'Profile image updated successfully!' });
    } catch (error: any) {
      setMessage({ type: 'error', text: error.message || 'Failed to upload image.' });
    } finally {
      setIsUploading(false);
      if (fileInputRef.current) {
        fileInputRef.current.value = '';
      }
    }
  };

  const handleSendVerificationCode = async () => {
    if (!profile?.email) return;

    setIsSendingCode(true);
    setMessage(null);

    try {
      const response = await authApi.resendVerificationCode({ email: profile.email });
      if (response.success) {
        setMessage({ type: 'success', text: 'Verification code sent to your email!' });
        setShowVerificationInput(true);
      } else {
        setMessage({ type: 'error', text: response.errors.join(', ') || 'Failed to send verification code.' });
      }
    } catch (error: any) {
      setMessage({ type: 'error', text: error.message || 'Failed to send verification code.' });
    } finally {
      setIsSendingCode(false);
    }
  };

  const handleVerifyEmail = async () => {
    if (!profile?.email || !verificationCode) return;

    setIsVerifying(true);
    setMessage(null);

    try {
      const response = await authApi.verifyEmail({
        email: profile.email,
        verificationCode: verificationCode,
      });
      if (response.success) {
        setMessage({ type: 'success', text: 'Email verified successfully!' });
        setEmailVerified(true);
        setShowVerificationInput(false);
        setVerificationCode('');
        await checkEmailVerificationStatus();
      } else {
        setMessage({ type: 'error', text: response.errors.join(', ') || 'Verification failed.' });
      }
    } catch (error: any) {
      setMessage({ type: 'error', text: error.message || 'Verification failed.' });
    } finally {
      setIsVerifying(false);
    }
  };

  const handleCodeChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value.replace(/\D/g, '').slice(0, 6);
    setVerificationCode(value);
  };

  const getImageUrl = (imageUrl?: string) => {
    if (!imageUrl) return null;
    if (imageUrl.startsWith('http')) return imageUrl;
    return `${process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5007'}${imageUrl}`;
  };

  if (authLoading || isLoading || !isAuthenticated) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
          <p className="text-gray-600">Loading...</p>
        </div>
      </div>
    );
  }

  if (!profile) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex items-center justify-center">
        <div className="text-center">
          <p className="text-gray-600">Failed to load profile.</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header />

      <div className="flex-1 flex items-center justify-center px-4 py-12">
        <div className="max-w-3xl w-full">
          <div className="bg-white rounded-xl shadow-lg border border-[#1C4633]/20 p-8">
            <div className="flex items-center justify-between mb-8">
              <h1 className="text-3xl font-bold text-[#1C4633]">Profile</h1>
              {!isEditing && (
                <button
                  onClick={handleEdit}
                  className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 transition-colors"
                >
                  Edit Profile
                </button>
              )}
            </div>

            {/* Profile Image */}
            <div className="flex flex-col items-center mb-8">
              <div className="relative group">
                <div
                  onClick={!isUploading ? handleImageClick : undefined}
                  className={`w-32 h-32 rounded-full overflow-hidden border-4 border-[#1C4633]/20 ${
                    !isUploading ? 'cursor-pointer hover:border-[#1C4633]/40 transition-all' : ''
                  }`}
                >
                  {getImageUrl(profile.profileImageUrl) ? (
                    <img
                      src={getImageUrl(profile.profileImageUrl) || ''}
                      alt="Profile"
                      className="w-full h-full object-cover"
                    />
                  ) : (
                    <div className="w-full h-full bg-gradient-to-br from-[#1C4633] to-[#DA922B] flex items-center justify-center text-white text-4xl font-bold">
                      {profile.userName.charAt(0).toUpperCase()}
                    </div>
                  )}
                </div>
                {!isUploading && (
                  <div className="absolute inset-0 bg-black/40 rounded-full flex items-center justify-center opacity-0 group-hover:opacity-100 transition-opacity cursor-pointer">
                    <svg className="w-8 h-8 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 13a3 3 0 11-6 0 3 3 0 016 0z" />
                    </svg>
                  </div>
                )}
                {isUploading && (
                  <div className="absolute inset-0 bg-black/40 rounded-full flex items-center justify-center">
                    <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-white"></div>
                  </div>
                )}
              </div>
              <input
                ref={fileInputRef}
                type="file"
                accept="image/jpeg,image/jpg,image/png,image/gif,image/webp"
                onChange={handleImageChange}
                className="hidden"
              />
              {!isEditing && (
                <p className="mt-2 text-sm text-gray-500">Click to change profile picture</p>
              )}
            </div>

            {/* Messages */}
            {message && (
              <div
                className={`mb-6 p-4 rounded-lg ${
                  message.type === 'success'
                    ? 'bg-green-50 border border-green-200 text-green-700'
                    : 'bg-red-50 border border-red-200 text-red-700'
                }`}
              >
                {message.text}
              </div>
            )}

            {/* User Info */}
            <div className="space-y-6">
              {/* Username */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">Username</label>
                {isEditing ? (
                  <input
                    type="text"
                    value={editData.userName}
                    onChange={(e) => setEditData({ ...editData, userName: e.target.value })}
                    className="w-full px-4 py-3 bg-white border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none transition-all text-gray-900"
                    placeholder="Username"
                  />
                ) : (
                  <div className="w-full px-4 py-3 bg-gray-50 border border-gray-200 rounded-lg text-gray-900">
                    {profile.userName}
                  </div>
                )}
              </div>

              {/* Email */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">Email Address</label>
                <div className="flex items-center gap-3">
                  <div className="flex-1 px-4 py-3 bg-gray-50 border border-gray-200 rounded-lg text-gray-900">
                    {profile.email}
                  </div>
                  {emailVerified === false && (
                    <button
                      onClick={handleSendVerificationCode}
                      disabled={isSendingCode}
                      className="px-4 py-3 bg-[#DA922B] text-white rounded-lg hover:bg-[#DA922B]/90 disabled:opacity-50 disabled:cursor-not-allowed transition-colors whitespace-nowrap"
                    >
                      {isSendingCode ? 'Sending...' : 'Verify Email'}
                    </button>
                  )}
                  {emailVerified === true && (
                    <span className="px-4 py-3 bg-green-100 text-green-700 rounded-lg font-medium whitespace-nowrap">
                      ✓ Verified
                    </span>
                  )}
                </div>
                {emailVerified === false && (
                  <p className="mt-2 text-sm text-gray-500">
                    Please verify your email to enable commenting on routes.
                  </p>
                )}
              </div>

              {/* Bio */}
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">Bio</label>
                {isEditing ? (
                  <textarea
                    value={editData.bio}
                    onChange={(e) => setEditData({ ...editData, bio: e.target.value })}
                    rows={4}
                    className="w-full px-4 py-3 bg-white border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none transition-all text-gray-900 resize-none"
                    placeholder="Tell us about yourself..."
                  />
                ) : (
                  <div className="w-full px-4 py-3 bg-gray-50 border border-gray-200 rounded-lg text-gray-900 min-h-[100px]">
                    {profile.bio || <span className="text-gray-400 italic">No bio yet...</span>}
                  </div>
                )}
              </div>

              {/* Follow Stats */}
              <div className="grid grid-cols-2 gap-4 pt-4 border-t border-gray-200">
                <div className="text-center">
                  <div className="text-2xl font-bold text-[#1C4633]">{followerCount}</div>
                  <div className="text-sm text-gray-600 mt-1">Followers</div>
                </div>
                <div className="text-center">
                  <div className="text-2xl font-bold text-[#1C4633]">{followingCount}</div>
                  <div className="text-sm text-gray-600 mt-1">Following</div>
                </div>
              </div>

              {/* Verification Code Input */}
              {showVerificationInput && (
                <div>
                  <label className="block text-sm font-medium text-[#1C4633] mb-2">
                    Verification Code
                  </label>
                  <div className="flex gap-3">
                    <input
                      type="text"
                      value={verificationCode}
                      onChange={handleCodeChange}
                      placeholder="000000"
                      maxLength={6}
                      className="flex-1 px-4 py-3 bg-white border border-[#1C4633]/30 rounded-lg focus:ring-2 focus:ring-[#1C4633]/20 focus:border-[#1C4633] outline-none transition-all text-gray-900 placeholder-gray-400 text-center text-2xl tracking-widest font-mono"
                      disabled={isVerifying}
                    />
                    <button
                      onClick={handleVerifyEmail}
                      disabled={isVerifying || verificationCode.length !== 6}
                      className="px-6 py-3 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:opacity-50 disabled:cursor-not-allowed transition-colors whitespace-nowrap"
                    >
                      {isVerifying ? 'Verifying...' : 'Verify'}
                    </button>
                  </div>
                  <p className="mt-2 text-xs text-gray-500">
                    Enter the 6-digit code sent to your email
                  </p>
                </div>
              )}

              {/* Edit Actions */}
              {isEditing && (
                <div className="flex gap-3 pt-4">
                  <button
                    onClick={handleSave}
                    disabled={isSaving}
                    className="flex-1 px-6 py-3 bg-[#1C4633] text-white rounded-lg hover:bg-[#1C4633]/90 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
                  >
                    {isSaving ? 'Saving...' : 'Save Changes'}
                  </button>
                  <button
                    onClick={handleCancel}
                    disabled={isSaving}
                    className="flex-1 px-6 py-3 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
                  >
                    Cancel
                  </button>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
