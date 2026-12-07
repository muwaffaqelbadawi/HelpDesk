# Changelog

All notable changes to HelpDesk are documented here.

## [Unreleased]

### Added

- Introduced configurable settings for users and administrators, allowing preferences and application configurations to be managed according to their respective permissions.

- Introduced HybridCache for caching frequently accessed reference data.

- Documented API response shapes to establish consistent and explicit response contracts.

- Enforce account lockout using Identity.

- Track last successful login timestamp.

### Changed

### Fixed

- Fixed an Identity tracking conflict that could occur when changing a password.

- Fixed email template rendering by binding and validating the configured email template path.

### Security

## [1.0.0] - YYYY-MM-DD

### Added
