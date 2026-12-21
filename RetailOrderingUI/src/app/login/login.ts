import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { LoginSignupServices } from '../Services/login-signup-services';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  loginForm: FormGroup;
  errorMessage: string = '';

  constructor(
    private router: Router,
    private fb: FormBuilder,
    private services: LoginSignupServices,
    private cdr: ChangeDetectorRef
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
    });
  }

  onLogin(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.errorMessage = '';
    this.services.Validate(this.loginForm.value).subscribe(
      (Response) => {
        sessionStorage.setItem('token', Response.token);
        sessionStorage.setItem('role', Response.role);
        sessionStorage.setItem('fullName', Response.fullName);

        if (Response.role === 'Admin') {
          this.router.navigate(['/admin/products']);
        } else {
          this.router.navigate(['/']);
        }
      },
      (Error) => {
        console.error('Login failed:', Error);
        this.errorMessage = 'Invalid email or password';
        this.cdr.detectChanges();
      }
    );
  }
}
