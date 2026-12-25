export interface ApiResponse {
  message: string;
  time: string;
}

export interface ApiResponseWithData<T> {
  message: string;
  time: string;
  data: T;
}
