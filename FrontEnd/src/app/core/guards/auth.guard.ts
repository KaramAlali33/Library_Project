import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isLoggedIn()) return true; // Not logged in, allow access to login/register

  // Already logged in - redirect based on role
  if (auth.isAdmin()) {
    router.navigate(['/admin/dashboard']);
    return false;
  }

  router.navigate(['/portal']);
  return false;
};
