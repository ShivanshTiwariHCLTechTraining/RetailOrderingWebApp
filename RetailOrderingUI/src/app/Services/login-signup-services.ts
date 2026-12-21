import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AuthResponse, Login } from '../Models/Login';
import { Signup } from '../Models/Signup';

@Injectable({
  providedIn: 'root',
})
export class LoginSignupServices {
  constructor(private xt: HttpClient) {}

  loginURL = 'http://localhost:5273/api/Auth/Login';
  registerURL = 'http://localhost:5273/api/Auth/Register';
  meURL = 'http://localhost:5273/api/Auth/Me';

  Validate(data: Login): Observable<AuthResponse> {
    return this.xt.post<AuthResponse>(this.loginURL, data);
  }

  Create(data: Signup): Observable<AuthResponse> {
    return this.xt.post<AuthResponse>(this.registerURL, data);
  }

  GetMe(): Observable<AuthResponse> {
    return this.xt.get<AuthResponse>(this.meURL);
  }

  isLoggedIn(): boolean {
    return !!sessionStorage.getItem('token');
  }

  getRole(): string {
    return sessionStorage.getItem('role') || '';
  }

  getFullName(): string {
    return sessionStorage.getItem('fullName') || '';
  }

  logout(): void {
    sessionStorage.removeItem('token');
    sessionStorage.removeItem('role');
    sessionStorage.removeItem('fullName');
  }
}
