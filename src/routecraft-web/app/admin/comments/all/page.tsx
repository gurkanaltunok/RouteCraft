'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { adminApi, PendingCommentDto } from '@/lib/api/admin';
import Header from '@/app/components/Header';
import Link from 'next/link';

export default function AllCommentsPage() {
  const { isAuthenticated, isLoading: authLoading } = useAuth();
  const router = useRouter();
  const [comments, setComments] = useState<PendingCommentDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [statusFilter, setStatusFilter] = useState<string>('all');
  const [typeFilter, setTypeFilter] = useState<string>('all');

  useEffect(() => {
    if (authLoading) return;

    const token = typeof window !== 'undefined' ? localStorage.getItem('auth_token') : null;
    if (!token || !isAuthenticated) {
      router.push('/login');
      return;
    }

    loadComments();
  }, [isAuthenticated, authLoading, router, statusFilter, typeFilter]);

  const loadComments = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const status = statusFilter === 'all' ? undefined : statusFilter;
      const commentType = typeFilter === 'all' ? undefined : typeFilter;
      const data = await adminApi.getAllComments(status, commentType);
      setComments(data);
    } catch (err: any) {
      console.error('Error loading comments:', err);
      let errorMessage = 'Failed to load comments. Please try again.';
      
      if (err?.status === 403) {
        errorMessage = 'You do not have permission to access this page. Please make sure you are logged in as an admin user.';
      } else if (err?.status === 401) {
        errorMessage = 'Please log in to access this page.';
        setTimeout(() => router.push('/login'), 2000);
      } else if (err?.message) {
        errorMessage = err.message;
      } else if (err?.response?.data?.message) {
        errorMessage = err.response.data.message;
      }
      
      setError(errorMessage);
      console.error('Full error details:', {
        status: err?.status,
        message: err?.message,
        response: err?.response,
        stack: err?.stack
      });
    } finally {
      setIsLoading(false);
    }
  };

  const handleApprove = async (comment: PendingCommentDto) => {
    try {
      await adminApi.approveComment(comment.commentID, comment.commentType);
      loadComments();
    } catch (err: any) {
      console.error('Error approving comment:', err);
      alert('Failed to approve comment. Please try again.');
    }
  };

  const handleReject = async (comment: PendingCommentDto) => {
    if (!confirm('Are you sure you want to reject this comment?')) return;
    try {
      await adminApi.rejectComment(comment.commentID, comment.commentType);
      loadComments();
    } catch (err: any) {
      console.error('Error rejecting comment:', err);
      alert('Failed to reject comment. Please try again.');
    }
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Pending': return 'bg-yellow-100 text-yellow-800';
      case 'Approved': return 'bg-green-100 text-green-800';
      case 'Rejected': return 'bg-red-100 text-red-800';
      default: return 'bg-gray-100 text-gray-800';
    }
  };

  const getToxicityColor = (score: number | null) => {
    if (score === null) return 'bg-gray-100 text-gray-800';
    if (score >= 0.7) return 'bg-red-100 text-red-800';
    if (score >= 0.5) return 'bg-orange-100 text-orange-800';
    return 'bg-yellow-100 text-yellow-800';
  };

  if (authLoading || isLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2]">
        <Header onSearch={() => {}} />
        <div className="flex items-center justify-center min-h-[80vh]">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633]"></div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2]">
      <Header onSearch={() => {}} />
      
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="mb-6">
          <Link href="/admin" className="text-[#1C4633] hover:underline mb-4 inline-block">
            ← Back to Dashboard
          </Link>
          <h1 className="text-3xl font-bold text-[#1C4633] mb-2">All Comments</h1>
          <p className="text-gray-600">View and manage all comments</p>
        </div>

        {/* Filters */}
        <div className="bg-white rounded-lg shadow-md p-6 mb-6">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">Status</label>
              <select
                value={statusFilter}
                onChange={(e) => setStatusFilter(e.target.value)}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633]"
              >
                <option value="all">All Statuses</option>
                <option value="Pending">Pending</option>
                <option value="Approved">Approved</option>
                <option value="Rejected">Rejected</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">Type</label>
              <select
                value={typeFilter}
                onChange={(e) => setTypeFilter(e.target.value)}
                className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633]"
              >
                <option value="all">All Types</option>
                <option value="TravelPlan">Travel Plan</option>
                <option value="Group">Group</option>
              </select>
            </div>
          </div>
        </div>

        {error && (
          <div className="bg-red-50 border border-red-200 rounded-lg p-4 mb-6">
            <p className="text-red-800">{error}</p>
          </div>
        )}

        {/* Comments List */}
        <div className="bg-white rounded-lg shadow-md p-6">
          {comments.length === 0 ? (
            <div className="text-center py-12">
              <p className="text-gray-600">No comments found.</p>
            </div>
          ) : (
            <div className="space-y-4">
              {comments.map((comment) => (
                <div
                  key={`${comment.commentType}-${comment.commentID}`}
                  className="border border-gray-200 rounded-lg p-6 hover:shadow-md transition-shadow"
                >
                  <div className="flex justify-between items-start mb-4">
                    <div className="flex-1">
                      <div className="flex items-center gap-2 mb-2">
                        <span className={`px-2 py-1 rounded text-xs font-semibold ${getStatusColor(comment.status)}`}>
                          {comment.status}
                        </span>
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
                    
                    {comment.toxicityScore !== null && (
                      <div className={`px-3 py-1 rounded-full text-xs font-semibold ${getToxicityColor(comment.toxicityScore)}`}>
                        Toxicity: {comment.toxicityScore.toFixed(2)}
                      </div>
                    )}
                  </div>
                  
                  {comment.status === 'Pending' && (
                    <div className="flex gap-3">
                      <button
                        onClick={() => handleApprove(comment)}
                        className="flex-1 px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors"
                      >
                        Approve
                      </button>
                      <button
                        onClick={() => handleReject(comment)}
                        className="flex-1 px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 transition-colors"
                      >
                        Reject
                      </button>
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

