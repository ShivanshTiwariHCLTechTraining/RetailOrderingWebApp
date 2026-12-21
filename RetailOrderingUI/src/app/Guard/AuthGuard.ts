import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { LoginSignupServices } from '../Services/login-signup-services';

@Injectable({
  providedIn: 'root',
})
export class AuthGuard implements CanActivate {
  constructor(private services: LoginSignupServices, private router: Router) {}

  canActivate(): boolean {
    if (this.services.isLoggedIn()) {
      return true;
    } else {
      this.router.navigate(['Login']);
      return false;
    }
  }
}
