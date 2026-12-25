export interface AuthUserData {
  mustResetPassword: boolean;
  roles: string[];
}

export interface AuthSessionData {
  authUserData: AuthUserData;
}
