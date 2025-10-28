import { Component, signal, WritableSignal } from '@angular/core';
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
export class SignupFormComponent {
  user: UserSignupDTO = {
    firstName: '',
    lastName: '',
    email: '',
    password: '',
    birthDate: new Date()
  };
  errorMessage: WritableSignal<string | null> = signal(null);

  constructor(private userService: UserService) {}

  signup() {
    this.errorMessage.set(null);
    this.userService.signUpUser(this.user).subscribe({
      next: (response: CreationResponseDTO) => {
        console.log(response);
      },
      error: (error: HttpErrorResponse) => {
        if (error.status >= 400 && error.status < 500) {
          const errorResponse: ErrorResponse = error.error;
          this.errorMessage.set(errorResponse.message);
        } else {
          this.errorMessage.set('An unexpected error occurred. Please try again.');
        }
        console.error('An unexpected error occurred:', error);
      }
    });
  }
}
