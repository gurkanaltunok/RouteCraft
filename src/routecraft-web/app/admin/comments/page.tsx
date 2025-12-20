'use client';

import { useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import Link from 'next/link';
import { useAuth } from '@/contexts/AuthContext';
import { adminApi, PendingCommentDto } from '@/lib/api/admin';
import Header from '@/app/components/Header';
import AdminSidebar from '@/app/components/AdminSidebar';
import { useToast } from '@/contexts/ToastContext';

export default function AdminCommentsPage() {
  const { isAuthenticated, isLoading: authLoading, isAdmin } = useAuth();
  const router = useRouter();
  const { showToast } = useToast();
  const [pendingComments, setPendingComments] = useState<PendingCommentDto[]>([]);
  const [allComments, setAllComments] = useState<PendingCommentDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<'pending' | 'all'>('pending');
  const [statusFilter, setStatusFilter] = useState<string>('all');
  const [commentTypeFilter, setCommentTypeFilter] = useState<string>('all');
  const [processingIds, setProcessingIds] = useState<Set<number>>(new Set());

  useEffect(() => {
    if (authLoading) return;

    if (!isAuthenticated || !isAdmin) {
      router.push('/login');
      return;
    }

    if (activeTab === 'pending') {
      loadPendingComments();
    } else {
      loadAllComments();
    }
  }, [isAuthenticated, authLoading, isAdmin, router, activeTab, statusFilter, commentTypeFilter]);

  const loadPendingComments = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const comments = await adminApi.getPendingComments();
      setPendingComments(comments);
    } catch (err: any) {
      console.error('Error loading pending comments:', err);
      if (err.status === 403) {
        setError('You do not have permission to access this page.');
      } else {
        setError('Failed to load pending comments. Please try again.');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const loadAllComments = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const status = statusFilter === 'all' ? undefined : statusFilter;
      const commentType = commentTypeFilter === 'all' ? undefined : commentTypeFilter;
      const comments = await adminApi.getAllComments(status, commentType);
      setAllComments(comments);
    } catch (err: any) {
      console.error('Error loading all comments:', err);
      if (err.status === 403) {
        setError('You do not have permission to access this page.');
      } else {
        setError('Failed to load comments. Please try again.');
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
      showToast('Comment approved successfully', 'success');
      if (activeTab === 'pending') {
        loadPendingComments();
      } else {
        loadAllComments();
      }
    } catch (err: any) {
      console.error('Error approving comment:', err);
      showToast('Failed to approve comment', 'error');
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
      showToast('Comment rejected successfully', 'success');
      if (activeTab === 'pending') {
        loadPendingComments();
      } else {
        loadAllComments();
      }
    } catch (err: any) {
      console.error('Error rejecting comment:', err);
      showToast('Failed to reject comment', 'error');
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

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Approved':
        return 'bg-green-100 text-green-800';
      case 'Pending':
        return 'bg-yellow-100 text-yellow-800';
      case 'Rejected':
        return 'bg-red-100 text-red-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
      timeZone: 'Europe/Istanbul' // GMT+2
    });
  };

  const comments = activeTab === 'pending' ? pendingComments : allComments;

  if (authLoading || isLoading) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
        <Header onSearch={() => {}} />
        <div className="flex flex-1 overflow-hidden">
          <AdminSidebar className="w-64 flex-shrink-0" />
          <div className="flex-1 flex items-center justify-center">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-[#1C4633]"></div>
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
        <Header onSearch={() => {}} />
        <div className="flex flex-1 overflow-hidden">
          <AdminSidebar className="w-64 flex-shrink-0" />
          <div className="flex-1 flex items-center justify-center">
            <div className="bg-white rounded-lg border border-red-200 p-6 max-w-md text-center">
              <p className="text-red-800 mb-4">{error}</p>
              <button
                onClick={() => router.push('/admin')}
                className="px-4 py-2 bg-[#1C4633] text-white rounded-lg hover:bg-[#2d5a47] transition-colors"
              >
                Back to Admin Panel
              </button>
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[#F4F4F2] flex flex-col">
      <Header onSearch={() => {}} />
      
      <div className="flex flex-1" style={{ minHeight: 'calc(100vh - 4rem)' }}>
        <AdminSidebar className="w-64 flex-shrink-0" style={{ minHeight: 'calc(100vh - 4rem)' }} />
        
          <div className="flex-1">
          <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Page Header */}
        <div className="mb-6 flex items-center justify-between">
          <div>
            <Link
              href="/admin"
              className="text-[#1C4633] hover:text-[#DA922B] transition-colors text-sm flex items-center gap-2 mb-2"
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
                  d="M15 19l-7-7 7-7"
                />
              </svg>
              Back to Admin Panel
            </Link>
            <h1 className="text-4xl font-bold text-[#1C4633]">Comment Control</h1>
            <p className="text-gray-600 mt-2">Moderate and manage comments</p>
          </div>
        </div>

        {/* Statistics */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-6">
          <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Pending Comments</p>
                <p className="text-3xl font-bold text-[#1C4633]">{pendingComments.length}</p>
              </div>
              <div className="p-3 bg-yellow-100 rounded-lg">
                <svg
                  className="w-8 h-8 text-yellow-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"
                  />
                </svg>
              </div>
            </div>
          </div>
          
          <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Approved</p>
                <p className="text-3xl font-bold text-green-600">
                  {allComments.filter(c => c.status === 'Approved').length}
                </p>
              </div>
              <div className="p-3 bg-green-100 rounded-lg">
                <svg
                  className="w-8 h-8 text-green-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"
                  />
                </svg>
              </div>
            </div>
          </div>

          <div className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-gray-600 text-sm font-medium mb-1">Rejected</p>
                <p className="text-3xl font-bold text-red-600">
                  {allComments.filter(c => c.status === 'Rejected').length}
                </p>
              </div>
              <div className="p-3 bg-red-100 rounded-lg">
                <svg
                  className="w-8 h-8 text-red-600"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z"
                  />
                </svg>
              </div>
            </div>
          </div>
        </div>

        {/* Tabs */}
        <div className="bg-white rounded-lg border border-[#1C4633]/20 p-4 mb-6 shadow-sm">
          <div className="flex gap-4 mb-4">
            <button
              onClick={() => setActiveTab('pending')}
              className={`px-4 py-2 rounded-lg font-medium transition-colors ${
                activeTab === 'pending'
                  ? 'bg-[#1C4633] text-white'
                  : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
              }`}
            >
              Pending Comments
            </button>
            <button
              onClick={() => setActiveTab('all')}
              className={`px-4 py-2 rounded-lg font-medium transition-colors ${
                activeTab === 'all'
                  ? 'bg-[#1C4633] text-white'
                  : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
              }`}
            >
              All Comments
            </button>
          </div>

          {activeTab === 'all' && (
            <div className="flex gap-4">
              <select
                value={statusFilter}
                onChange={(e) => setStatusFilter(e.target.value)}
                className="px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
              >
                <option value="all">All Statuses</option>
                <option value="Pending">Pending</option>
                <option value="Approved">Approved</option>
                <option value="Rejected">Rejected</option>
              </select>
              <select
                value={commentTypeFilter}
                onChange={(e) => setCommentTypeFilter(e.target.value)}
                className="px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-[#1C4633] focus:border-[#1C4633] outline-none"
              >
                <option value="all">All Types</option>
                <option value="TravelPlan">Travel Plan</option>
                <option value="Group">Group</option>
              </select>
            </div>
          )}
        </div>

        {/* Comments List */}
        <div className="space-y-4">
          {comments.length === 0 ? (
            <div className="bg-white rounded-lg border border-[#1C4633]/20 p-12 text-center shadow-sm">
              <svg
                className="mx-auto h-12 w-12 text-gray-400 mb-4"
                fill="none"
                viewBox="0 0 24 24"
                stroke="currentColor"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"
                />
              </svg>
              <h3 className="text-lg font-medium text-gray-900 mb-2">No comments found</h3>
              <p className="text-gray-500">
                {activeTab === 'pending' 
                  ? 'All comments have been reviewed.' 
                  : 'No comments match the selected filters.'}
              </p>
            </div>
          ) : (
            comments.map((comment) => (
              <div
                key={`${comment.commentType}-${comment.commentID}`}
                className="bg-white rounded-lg border border-[#1C4633]/20 p-6 shadow-sm hover:shadow-md transition-shadow"
              >
                <div className="flex justify-between items-start mb-4">
                  <div className="flex-1">
                    <div className="flex items-center gap-3 mb-3">
                      <span className={`px-3 py-1 rounded-full text-xs font-semibold ${
                        comment.commentType === 'TravelPlan' 
                          ? 'bg-blue-100 text-blue-800' 
                          : 'bg-purple-100 text-purple-800'
                      }`}>
                        {comment.commentType}
                      </span>
                      {activeTab === 'all' && (
                        <span className={`px-3 py-1 rounded-full text-xs font-semibold ${getStatusColor(comment.status)}`}>
                          {comment.status}
                        </span>
                      )}
                      {comment.toxicityScore !== null && (
                        <span className={`px-3 py-1 rounded-full text-xs font-semibold ${getToxicityColor(comment.toxicityScore)}`}>
                          Toxicity: {getToxicityLabel(comment.toxicityScore)} ({comment.toxicityScore.toFixed(2)})
                        </span>
                      )}
                    </div>
                    
                    <p className="text-gray-900 mb-3 text-lg">{comment.text}</p>
                    
                    <div className="flex items-center gap-6 text-sm text-gray-600 mb-2">
                      <div>
                        <span className="font-medium">Author:</span> {comment.authorName || comment.authorEmail || 'Unknown'}
                      </div>
                      <div>
                        <span className="font-medium">Related:</span> {comment.relatedEntityTitle}
                      </div>
                      <div>
                        <span className="font-medium">Date:</span> {formatDate(comment.timestamp)}
                      </div>
                    </div>
                  </div>
                </div>
                
                {comment.status === 'Pending' && (
                  <div className="flex gap-3 pt-4 border-t border-gray-200">
                    <button
                      onClick={() => handleApprove(comment)}
                      disabled={processingIds.has(comment.commentID)}
                      className="flex-1 px-4 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 disabled:bg-gray-400 disabled:cursor-not-allowed transition-colors font-medium"
                    >
                      {processingIds.has(comment.commentID) ? 'Processing...' : 'Approve'}
                    </button>
                    <button
                      onClick={() => handleReject(comment)}
                      disabled={processingIds.has(comment.commentID)}
                      className="flex-1 px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 disabled:bg-gray-400 disabled:cursor-not-allowed transition-colors font-medium"
                    >
                      {processingIds.has(comment.commentID) ? 'Processing...' : 'Reject'}
                    </button>
                  </div>
                )}
              </div>
            ))
          )}
        </div>
          </div>
        </div>
      </div>
    </div>
  );
}
