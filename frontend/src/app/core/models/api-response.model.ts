export interface ApiResponse<T> {
  data: T;
  isSuccess: boolean;
  error: string | null;
  errors: string[] | null;
}

export interface PaginatedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  totalCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
