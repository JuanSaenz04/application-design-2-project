import { Component, inject, OnInit, signal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { ErrorMessageService } from '../../../../core/services/error-message.service';
import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login-form',
  standalone: true,
  imports: [
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    ReactiveFormsModule,
    CommonModule
  ],
  templateUrl: './login-form.component.html',
  styleUrl: './login-form.component.css'
})
export class LoginFormComponent implements OnInit {
    private fb = inject(FormBuilder);
    private errorMessageService = inject(ErrorMessageService);
    private authService = inject(AuthService);
    private router = inject(Router);

    loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });

    errorMessage = signal<string | null>(null);


    ngOnInit(): void {
        if (this.authService.isLoggedIn()) {
            this.router.navigate(['/']);
        }
    }

    onSubmit() {
        if (this.loginForm.invalid) {
            this.errorMessage.set(this.errorMessageService.getMessage('MISSING_FIELDS'));
            return;
        }

        this.errorMessage.set(null);
        const email = this.loginForm.value.email!;
        const password = this.loginForm.value.password!;

        this.authService.login(email, password).subscribe({
            next: () => {
              this.router.navigate(['/']);
            },
            error: (err: HttpErrorResponse) => {
              switch (err.status) {
                case 401:
                  this.errorMessage.set(this.errorMessageService.getMessage('AUTH_INVALID_CREDENTIALS'));
                  break;
                default:
                  this.errorMessage.set(this.errorMessageService.getGenericMessage(err.status));
              }
            }
        });
    }
}