/** Shape returned by the API's GlobalExceptionHandler (RFC 7807 ProblemDetails). */
export interface ProblemDetails {
  status: number;
  title: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}
