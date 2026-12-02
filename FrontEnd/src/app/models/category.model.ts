export interface Category {
  categoryId: number;
  name: string;
  categoryName?: string;
  description: string | null;
}

export interface CreateCategoryRequest {
  name: string;
  description: string;
}

export interface UpdateCategoryRequest {
  name: string;
  description: string;
}
