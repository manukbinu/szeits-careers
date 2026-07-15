/** Shape returned by the API's GlobalExceptionHandler (RFC 7807 ProblemDetails).
 * errorCode is only present for AuthenticationException (INVALID_CREDENTIALS,
 * EMAIL_NOT_VERIFIED, ACCOUNT_INACTIVE, INVALID_TOKEN) — see AuthenticationException.Codes. */
export interface ProblemDetails {
  status: number;
  title: string;
  traceId?: string;
  errors?: Record<string, string[]>;
  errorCode?: string;
}
