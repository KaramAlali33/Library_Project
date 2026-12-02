export interface Borrowing {
  borrowingId: number;
  memberId: number;
  memberName: string | null;
  bookId: number;
  bookTitle: string | null;
  bookIsbn: string | null;
  requestDate: string;
  approvalDate: string | null;
  borrowDate: string | null;
  dueDate: string | null;
  returnDate: string | null;
  status: BorrowingStatus;
  fineAmount: number;
  finePaid: number;
  notes: string | null;
  adminId: number | null;
}

export type BorrowingStatus =
  | 'Pending'
  | 'Approved'
  | 'Borrowed'
  | 'Returned'
  | 'Rejected'
  | 'Cancelled'
  | 'Overdue';

export interface RequestBorrowingRequest {
  memberId: number;
  bookId: number;
  notes: string;
}

export interface ApproveBorrowingRequest {
  adminId: number;
}

export interface BorrowBookRequest {
  adminId: number;
}

export interface ReturnBookRequest {
  notes: string;
}

export interface RejectBorrowingRequest {
  adminId: number;
  notes: string;
}

export interface CancelBorrowingRequest {
  memberId: number;
}
