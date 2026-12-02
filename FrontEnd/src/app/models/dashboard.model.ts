export interface DashboardStats {
  totalBooks: number;
  totalCategories: number;
  totalMembers: number;
  totalBorrowings: number;
  activeBorrowings: number;
  overdueBorrowings: number;
  pendingRequests: number;
  returnedThisMonth: number;
}

export interface ChartItem {
  categoryName: string;
  borrowingCount: number;
}

export interface PopularBook {
  bookId: number;
  title: string;
  coverImage: string | null;
  borrowingCount: number;
}
