export class UnsupportedRoleError extends Error {
  constructor(roles: string[]) {
    super(`No redirect destination is configured for roles: ${roles.join(', ') || '(none)'}`);
    this.name = 'UnsupportedRoleError';
  }
}
