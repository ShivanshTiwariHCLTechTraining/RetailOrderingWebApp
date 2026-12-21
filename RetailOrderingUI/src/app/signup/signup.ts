import { ChangeDetectorRef, Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { LoginSignupServices } from '../Services/login-signup-services';

@Component({
  selector: 'app-signup',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './signup.html',
  styleUrl: './signup.css',
})
export class Signup {
  signupForm: FormGroup;
  errorMessage: string = '';

  constructor(
    private router: Router,
    private fb: FormBuilder,
    private services: LoginSignupServices,
    private cdr: ChangeDetectorRef
  ) {
    this.signupForm = this.fb.group({
      fullName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
    });
  }

  onSignup(): void {
    if (this.signupForm.invalid) {
      this.signupForm.markAllAsTouched();
      return;
    }

    this.errorMessage = '';
    this.services.Create(this.signupForm.value).subscribe(
      (Response) => {
        sessionStorage.setItem('token', Response.token);
        sessionStorage.setItem('role', Response.role);
        sessionStorage.setItem('fullName', Response.fullName);
        this.router.navigate(['/']);
      },
      (Error) => {
        console.error('Signup failed:', Error);
        this.errorMessage = 'Registration failed or email already exists';
        this.cdr.detectChanges();
      }
    );
  }
}
