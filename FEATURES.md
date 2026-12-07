# HelpDesk Feature Inventory

A living inventory of HelpDesk features, tracking planned, in-progress, and implemented capabilities.

## 1. Authentication & Security

### Planned

# Refresh token

- [x] Revoke active refresh tokens and terminate the user's session after a password change.

# Change Password

- [x] Change password (admin)

# Login

- [x] Track failed login attempts using `AccessFailedCount` with a lockout mechanism
- [x] Track last successful login attempt timestamp using `LastLoginAt`.

# Caching

- [x] Cache frequent data using `HybridCache`

# OOO

- [ ] Out of Office feature (OOO)

### Implemented

- Revoke active refresh tokens and terminate the user's session after a password change.
- Change password (admin)
- Cache frequent data using `HybridCache`
