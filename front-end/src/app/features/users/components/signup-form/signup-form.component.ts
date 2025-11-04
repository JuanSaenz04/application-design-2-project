import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { CreationResponseDTO, UserSignupDTO } from '../../models/user.model';
import { UserService } from '../../services/user.service';
import { AuthService } from '../../../auth/services/auth.service';
import { Router } from '@angular/router';
import { ErrorMessageService } from '../../../../core/services/error-message.service';

@Component({
  selector: 'app-signup-form',
  standalone: true,
  imports: [
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    ReactiveFormsModule,
    MatDatepickerModule,
    CommonModule
  ],
  templateUrl: './signup-form.component.html',
  styleUrls: ['./signup-form.component.css']
})
export class SignupFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private userService = inject(UserService);
  private authService = inject(AuthService);
  private errorMessageService = inject(ErrorMessageService);
  private router = inject(Router);

  signupForm = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
    birthDate: [new Date(), Validators.required]
  });

  errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    if (this.authService.isLoggedIn()) {
      this.router.navigate(['/']);
    }
  }

  signup() {
    if (this.signupForm.invalid) {
      this.errorMessage.set('Por favor, completa todos los campos requeridos correctamente.');
      return;
    }

    this.errorMessage.set(null);
    const userData = this.signupForm.value as UserSignupDTO;

    this.userService.signUpUser(userData).subscribe({
      next: () => {
        this.router.navigate(['/login']);
      },
      error: (error: HttpErrorResponse) => {
        switch (error.status) {
          case 409:
            this.errorMessage.set(this.errorMessageService.getMessage('AUTH_EMAIL_IN_USE'));
            break;
          default:
            this.errorMessage.set(this.errorMessageService.getGenericMessage(error.status));
            break;
        }
      }
    });
  }
}
