# HelpDesk Feature Inventory

A living inventory of HelpDesk features, tracking planned, in-progress, and implemented capabilities.

## 1. Authentication & Security

### Refresh token

- [x] Revoke active refresh tokens and terminate the user's session after a password change.

### Change Password

- [x] Change password (admin).

### Login

- [x] Track failed login attempts using `AccessFailedCount` with a lockout mechanism
- [x] Track last successful login attempt timestamp using `LastLoginAt`.

### Caching

- [x] Cache frequent data using `HybridCache`.

### Phone Number & Two-Factor Authentication

- [ ] Confirm phone number.
- [ ] Implement two-factor authentication (2FA).

### EmployeeAvailability

- [ ] Implement employee availability feature.

## 2. Testing & Infrastructure

### Email Testing

- [ ] Implement a fake SMTP client for integration tests.

# Implemented

- Revoke active refresh tokens and terminate the user's session after a password change.
- Change password (admin).
- Cache frequent data using `HybridCache`.
