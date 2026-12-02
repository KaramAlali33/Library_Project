export interface BorrowingRule {
  ruleId: number;
  ruleName: string;
  maxBorrowDays: number;
  maxBooksPerMember: number;
  finePerDay: number;
  isActive: number;
}

export interface CreateBorrowingRuleRequest {
  ruleName: string;
  maxBorrowDays: number;
  maxBooksPerMember: number;
  finePerDay: number;
  isActive: number;
}

export interface UpdateBorrowingRuleRequest {
  ruleName: string;
  maxBorrowDays: number;
  maxBooksPerMember: number;
  finePerDay: number;
  isActive: number;
}
