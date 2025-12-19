'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { adminApi, PendingCommentDto } from '@/lib/api/admin';
import Header from '@/app/components/Header';

export default function AdminCommentsPage() {
  const { isAuthenticated, isLoading: authLoading, user } = useAuth();
  const router = useRouter();
  const [pendingComments, setPendingComments] = useState<PendingCommentDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [processingIds, setProcessingIds] = useState<Set<number>>(new Set());

  useEffect(() => {
    console.log('Admin Panel - useEffect triggered', { 
      authLoading, 
      isAuthenticated, 
      hasToken: !!localStorage.getItem('auth_token') 
    });

    // Wait for auth to finish loading
    if (authLoading) {
      console.log('Auth is still loading, waiting...');
      return;
    }

    // Check if user is authenticated
    const token = typeof window !== 'undefined' ? localStorage.getItem('auth_token') : null;
    if (!token) {
      console.log('No token found, redirecting to login');
      router.push('/login');
      return;
    }

    if (!isAuthenticated) {
      console.log('Not authenticated (isAuthenticated=false), redirecting to login');
      router.push('/login');
      return;
    }

    // Try to decode token to check role (but don't block if it fails - let API handle it)
    try {
      const parts = token.split('.');
      if (parts.length === 3) {
        let payload = parts[1];
        payload = payload.replace(/-/g, '+').replace(/_/g, '/');
        while (payload.length % 4) {
          payload += '=';
        }
        const decoded = JSON.parse(atob(payload));
        
        // Check for role claim in various possible formats
        const roleClaim = decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
                         decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role'] ||
                         decoded.role ||
                         decoded.roles;
        
        // Role can be a string, array, or undefined
        let roles: string[] = [];
        if (Array.isArray(roleClaim)) {
          roles = roleClaim;
        } else if (typeof roleClaim === 'string') {
          roles = [roleClaim];
        }
        
        const hasAdminRole = roles.includes('Admin');
        
        console.log('Admin Panel - Token decoded:', { 
          roles, 
          hasAdminRole, 
          allClaims: Object.keys(decoded),
          roleClaim 
        });
        
        if (!hasAdminRole) {
          console.warn('User does not have Admin role in token. Will try API call anyway.');
          // Don't block here - let the API call determine if user has access
        }
      }
    } catch (err) {
      console.warn('Error decoding token for role check:', err);
      // Don't block - let API handle authorization
    }

    // Load pending comments
    loadPendingComments();
  }, [isAuthenticated, authLoading, router]);

  const loadPendingComments = async () => {
    try {
      console.log('Loading pending comments...');
      setIsLoading(true);
      setError(null);
      const comments = await adminApi.getPendingComments();
      console.log('Pending comments loaded successfully:', comments.length);
      setPendingComments(comments);
    } catch (err: any) {
      console.error('Error loading pending comments:', err);
      console.error('Error details:', { 
        status: err.status, 
        message: err.message,
        response: err.response 
      });
      
      if (err.status === 403 || err.message?.includes('403')) {
        setError('You do not have permission to access this page. Please make sure you are logged in as an admin user.');
        // Don't redirect - show error message instead
      } else if (err.status === 401 || err.message?.includes('401')) {
        setError('Please log in to access this page.');
        setTimeout(() => {
          router.push('/login');
        }, 2000);
      } else {
        setError('Failed to load pending comments. Please try again.');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const handleApprove = async (comment: PendingCommentDto) => {
    if (processingIds.has(comment.commentID)) return;

    try {
      setProcessingIds(prev => new Set(prev).add(comment.commentID));
      await adminApi.approveComment(comment.commentID, comment.commentType);
      
      // Remove from list
      setPendingComments(prev => prev.filter(c => c.commentID !== comment.commentID));
    } catch (err: any) {
      console.error('Error approving comment:', err);
      alert('Failed to approve comment. Please try again.');
    } finally {
      setProcessingIds(prev => {
        const newSet = new Set(prev);
        newSet.delete(comment.commentID);
        return newSet;
      });
    }
  };

  const handleReject = async (comment: PendingCommentDto) => {
    if (processingIds.has(comment.commentID)) return;

    if (!confirm('Are you sure you want to reject this comment?')) {
      return;
    }

    try {
      setProcessingIds(prev => new Set(prev).add(comment.commentID));
      await adminApi.rejectComment(comment.commentID, comment.commentType);
      
      // Remove from list
      setPendingComments(prev => prev.filter(c => c.commentID !== comment.commentID));
    } catch (err: any) {
      console.error('Error rejecting comment:', err);
      alert('Failed to reject comment. Please try again.');
    } finally {
      setProcessingIds(prev => {
        const newSet = new Set(prev);
        newSet.delete(comment.commentID);
        return newSet;
      });
    }
  };

  const getToxicityColor = (score: number | null) => {
    if (score === null) return 'bg-gray-100 text-gray-800';
    if (score >= 0.7) return 'bg-red-100 text-red-800';
    if (score >= 0.5) return 'bg-orange-100 text-orange-800';
    return 'bg-yellow-100 text-yellow-800';
  };

  const getToxicityLabel = (score: number | null) => {
    if (score === null) return 'N/A';
    if (score >= 0.7) return 'High';
    if (score >= 0.5) return 'Medium';
    return 'Low';
  };

  if (authLoading || isLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2]">
        <Header onSearch={() => {}} />
        <div className="flex items-center justify-center min-h-[80vh]">
          <div className="text-center">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633] mx-auto mb-4"></div>
            <p className="text-gray-600">
              {authLoading ? 'Checking authentication...' : 'Loading pending comments...'}
            </p>
          </div>
        </div>
      </div>
    );
  }

  if (error && !isLoading && !authLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2]">
        <Header onSearch={() => {}} />
        <div className="flex items-center justify-center min-h-[80vh]">
          <div className="text-center">
            <div className="bg-red-50 border border-red-200 rounded-lg p-6 max-w-md">
              <p className="text-red-800">{error}</p>
              <button
                onClick={() => router.push('/')}
                className="mt-4 px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors"
              >
                Go to Home
              </button>
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2]">
      <Header onSearch={() => {}} />
      
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="bg-white rounded-lg shadow-md p-6">
          <div className="flex justify-between items-center mb-6">
            <div>
              <h1 className="text-3xl font-bold text-[#1C4633]">Comment Moderation</h1>
              <p className="text-gray-600 mt-2">
                Review and moderate pending comments
              </p>
            </div>
            <button
              onClick={loadPendingComments}
              className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors"
            >
              Refresh
            </button>
          </div>

          {pendingComments.length === 0 ? (
            <div className="text-center py-12">
              <svg
                className="mx-auto h-12 w-12 text-gray-400"
                fill="none"
                viewBox="0 0 24 24"
                stroke="currentColor"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"
                />
              </svg>
              <h3 className="mt-2 text-sm font-medium text-gray-900">No pending comments</h3>
              <p className="mt-1 text-sm text-gray-500">
                All comments have been reviewed.
              </p>
            </div>
          ) : (
            <div className="space-y-4">
              {pendingComments.map((comment) => (
                <div
                  key={`${comment.commentType}-${comment.commentID}`}
                  className="border border-gray-200 rounded-lg p-6 hover:shadow-md transition-shadow"
                >
                  <div className="flex justify-between items-start mb-4">
                    <div className="flex-1">
                      <div className="flex items-center gap-2 mb-2">
                        <span className={`px-2 py-1 rounded text-xs font-semibold ${
                          comment.commentType === 'TravelPlan' 
                            ? 'bg-blue-100 text-blue-800' 
                            : 'bg-purple-100 text-purple-800'
                        }`}>
                          {comment.commentType}
                        </span>
                        <span className="text-sm text-gray-500">
                          {new Date(comment.timestamp).toLocaleString()}
                        </span>
                      </div>
                      
                      <p className="text-gray-900 mb-2">{comment.text}</p>
                      
                      <div className="flex items-center gap-4 text-sm text-gray-600">
                        <span>
                          <strong>Author:</strong> {comment.authorName || comment.authorEmail || 'Unknown'}
                        </span>
                        <span>
                          <strong>Related:</strong> {comment.relatedEntityTitle}
                        </span>
                      </div>
                    </div>
                    
                    <div className="ml-4 flex flex-col items-end gap-2">
                      {comment.toxicityScore !== null && (
                        <div className={`px-3 py-1 rounded-full text-xs font-semibold ${getToxicityColor(comment.toxicityScore)}`}>
                          Toxicity: {getToxicityLabel(comment.toxicityScore)} ({comment.toxicityScore.toFixed(2)})
                        </div>
                      )}
                    </div>
                  </div>
                  
                  <div className="flex gap-3">
                    <button
                      onClick={() => handleApprove(comment)}
                      disabled={processingIds.has(comment.commentID)}
                      className="flex-1 px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 disabled:bg-gray-400 disabled:cursor-not-allowed transition-colors"
                    >
                      {processingIds.has(comment.commentID) ? 'Processing...' : 'Approve'}
                    </button>
                    <button
                      onClick={() => handleReject(comment)}
                      disabled={processingIds.has(comment.commentID)}
                      className="flex-1 px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 disabled:bg-gray-400 disabled:cursor-not-allowed transition-colors"
                    >
                      {processingIds.has(comment.commentID) ? 'Processing...' : 'Reject'}
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

