import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorResponse } from '../../../../models/error.model';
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
    FormsModule,
    MatDatepickerModule,
    CommonModule
  ],
  templateUrl: './signup-form.component.html',
  styleUrls: ['./signup-form.component.css']
})
export class SignupFormComponent implements OnInit {
  user: UserSignupDTO = {
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    birthDate: new Date()
  };
  errorMessage: WritableSignal<string | null> = signal(null);

  userService = inject(UserService);
  authService = inject(AuthService);
  errorMessageService = inject(ErrorMessageService);
  routes = inject(Router);

  ngOnInit(): void {
    if (this.authService.isLoggedIn()) {
      this.routes.navigate(['/']);
    }
  }

  signup() {
    this.errorMessage.set(null);
    this.userService.signUpUser(this.user).subscribe({
      next: (response: CreationResponseDTO) => {
        this.routes.navigate(['/login']);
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
