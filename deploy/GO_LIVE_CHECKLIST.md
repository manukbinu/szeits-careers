# Go-live checklist

## Email sending (SMTP)

`Smtp:Host/Port/User/Password` (see `deploy/env/appsettings.Production.example.json`) must be set
with real Hostinger credentials for `info@szeits.com` before go-live — until then,
`MailKitEmailService` no-ops and only logs the email content (see
`backend/src/Szeits.Infrastructure/Email/MailKitEmailService.cs`).

Setting the credentials is not sufficient on its own — Hostinger's SMTP server rejects connections
from unrecognized IPs (`5.7.1 Client host rejected: Access denied`), independent of whether the
credentials are correct. This was confirmed from a dev sandbox IP; the production server's IP may
or may not be treated differently.

**Required step right after deploy:** trigger a real email send from the deployed production
server (e.g. use "resend verification email" or "forgot password" against a real/test account) and
confirm the email actually arrives — do not assume it works just because credentials are
configured. If it fails with the same `5.7.1` rejection from production, contact Hostinger support
with the exact error and the production server's outbound IP.
