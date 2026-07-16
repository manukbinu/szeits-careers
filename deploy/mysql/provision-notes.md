# MySQL production provisioning

Local dev uses the `root` MySQL user (Phase 0 shortcut, explicitly flagged as a pre-go-live task
in the original build plan). Production must use a dedicated, least-privilege application user.

## 1. Create the database and application user

```sql
CREATE DATABASE IF NOT EXISTS szeits_careers CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE USER 'szeits_app'@'localhost' IDENTIFIED BY '<strong-generated-password>';

-- No DDL grants (CREATE/ALTER/DROP) — migrations run separately as a deploy step under an
-- operator's own elevated credentials, not the app's runtime identity. The app only ever
-- needs to read/write rows, never change schema.
GRANT SELECT, INSERT, UPDATE, DELETE ON szeits_careers.* TO 'szeits_app'@'localhost';

FLUSH PRIVILEGES;
```

## 2. Run migrations (one-time / per-deploy, as an operator, not the app user)

```
dotnet ef database update \
  --project backend/src/Szeits.Infrastructure \
  --startup-project backend/src/Szeits.WebApi \
  --connection "server=localhost;port=3306;database=szeits_careers;user=<migration-user-with-DDL>;password=<...>"
```

## 3. Wire the app's connection string

The app user's connection string (SELECT/INSERT/UPDATE/DELETE only) goes into
`ConnectionStrings__DefaultConnection` in `/etc/szeits-careers/api.env` (see
`deploy/systemd/szeits-api.service` and `deploy/env/appsettings.Production.example.json`) — never
into a committed file.

```
server=localhost;port=3306;database=szeits_careers;user=szeits_app;password=<strong-generated-password>;
```

## 4. Backups

Not automated by this deploy — set up a periodic `mysqldump` (or MySQL's native backup tooling)
against `szeits_careers` on whatever cadence the business needs. Flagged as an operational gap,
not a code gap.
