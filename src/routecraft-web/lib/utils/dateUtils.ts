/**
 * Convert a date string to GMT+2 (Istanbul) timezone and format
 * @param dateString - ISO date string (UTC)
 * @param options - Intl.DateTimeFormatOptions
 * @returns Formatted date string in GMT+2
 */
export function formatDateGmt2(
  dateString: string,
  options: Intl.DateTimeFormatOptions = {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  }
): string {
  try {
    const date = new Date(dateString);
    // Istanbul is always GMT+3, but for winter time GMT+2, so use Europe/Istanbul
    return date.toLocaleString('tr-TR', {
      ...options,
      timeZone: 'Europe/Istanbul',
    });
  } catch {
    return dateString;
  }
}
/**
 * Format a date to GMT+2 timezone
 * @param dateString - ISO date string (UTC)
 * @param options - Intl.DateTimeFormatOptions
 * @returns Formatted date string in GMT+2
 */
export function formatLocalDate(
  dateString: string,
  options: Intl.DateTimeFormatOptions = {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  }
): string {
  try {
    const date = new Date(dateString);
    return date.toLocaleString('en-US', {
      ...options,
      timeZone: 'Europe/Istanbul',
    });
  } catch {
    return dateString;
  }
}

/**
 * Format a date to GMT+2 timezone with time
 * @param dateString - ISO date string (UTC)
 * @returns Formatted date and time string in GMT+2
 */
export function formatLocalDateTime(dateString: string): string {
  try {
    const date = new Date(dateString);
    return date.toLocaleString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
      timeZone: 'Europe/Istanbul',
    });
  } catch {
    return dateString;
  }
}

/**
 * Format time only in GMT+2 timezone
 * @param dateString - ISO date string (UTC)
 * @returns Formatted time string in GMT+2
 */
export function formatLocalTime(dateString: string): string {
  try {
    const date = new Date(dateString);
    return date.toLocaleTimeString('en-US', {
      hour: '2-digit',
      minute: '2-digit',
      timeZone: 'Europe/Istanbul',
    });
  } catch {
    return dateString;
  }
}

/**
 * Get relative time (e.g., "2 hours ago", "3 days ago")
 * Uses GMT+2 timezone for calculations
 * @param dateString - ISO date string (UTC)
 * @returns Relative time string
 */
export function getRelativeTime(dateString: string): string {
  try {
    const date = new Date(dateString);
    // Get current time in GMT+2 (add 2 hours to UTC)
    const now = new Date();
    const diff = now.getTime() - date.getTime();
    
    const minutes = Math.floor(diff / 60000);
    const hours = Math.floor(diff / 3600000);
    const days = Math.floor(diff / 86400000);
    const months = Math.floor(diff / 2592000000);
    const years = Math.floor(diff / 31536000000);

    if (minutes < 1) return 'Just now';
    if (minutes < 60) return `${minutes}m ago`;
    if (hours < 24) return `${hours}h ago`;
    if (days < 30) return `${days}d ago`;
    if (months < 12) return `${months}mo ago`;
    return `${years}y ago`;
  } catch {
    return dateString;
  }
}

/**
 * Format "Member since" date in GMT+2
 * @param dateString - ISO date string (UTC)
 * @returns Formatted member since string (e.g., "December 24, 2024")
 */
export function formatMemberSince(dateString: string): string {
  try {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      timeZone: 'Europe/Istanbul',
    });
  } catch {
    return dateString;
  }
}

/**
 * Format chat message time - shows time for today, date for older (GMT+2)
 * @param dateString - ISO date string (UTC)
 * @returns Formatted string for chat messages
 */
export function formatChatTime(dateString: string): string {
  try {
    const date = new Date(dateString);
    const now = new Date();
    const diff = now.getTime() - date.getTime();
    const minutes = Math.floor(diff / 60000);
    const hours = Math.floor(diff / 3600000);
    const days = Math.floor(diff / 86400000);

    if (minutes < 1) return 'Just now';
    if (minutes < 60) return `${minutes}m`;
    if (hours < 24) return `${hours}h`;
    if (days < 7) return `${days}d`;
    
    // For older messages, show the date in GMT+2
    return date.toLocaleDateString('en-US', {
      month: 'short',
      day: 'numeric',
      timeZone: 'Europe/Istanbul',
    });
  } catch {
    return dateString;
  }
}

/**
 * Format full chat message timestamp for tooltip/detailed view (GMT+2)
 * @param dateString - ISO date string (UTC)
 * @returns Full formatted date and time in GMT+2
 */
export function formatChatTimestamp(dateString: string): string {
  try {
    const date = new Date(dateString);
    const now = new Date();
    
    // Convert both dates to GMT+2 for comparison
    const dateGMT2 = new Date(date.toLocaleString('en-US', { timeZone: 'Europe/Istanbul' }));
    const nowGMT2 = new Date(now.toLocaleString('en-US', { timeZone: 'Europe/Istanbul' }));
    
    const isToday = dateGMT2.toDateString() === nowGMT2.toDateString();
    
    const yesterday = new Date(nowGMT2);
    yesterday.setDate(yesterday.getDate() - 1);
    const isYesterday = dateGMT2.toDateString() === yesterday.toDateString();

    const timeStr = date.toLocaleTimeString('en-US', {
      hour: '2-digit',
      minute: '2-digit',
      timeZone: 'Europe/Istanbul',
    });

    if (isToday) {
      return `Today at ${timeStr}`;
    }
    if (isYesterday) {
      return `Yesterday at ${timeStr}`;
    }
    
    return date.toLocaleString('en-US', {
      month: 'short',
      day: 'numeric',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
      timeZone: 'Europe/Istanbul',
    });
  } catch {
    return dateString;
  }
}
