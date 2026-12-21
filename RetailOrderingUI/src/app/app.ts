import { Component } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { LoginSignupServices } from './Services/login-signup-services';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  constructor(public services: LoginSignupServices, private router: Router) {}

  logout(): void {
    this.services.logout();
    this.router.navigate(['/Login']);
  }
}
