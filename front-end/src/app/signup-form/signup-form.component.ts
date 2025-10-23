import { Component } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormsModule } from '@angular/forms';
import { UserSignupDTO, CreationResponseDTO } from '../models/User';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { UserService } from '../core/UserService';

@Component({
  selector: 'app-signup-form',
  standalone: true,
  imports: [
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    FormsModule,
    MatDatepickerModule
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

  constructor(private userService: UserService) {}

  signup() {
    this.userService.signUpUser(this.user).subscribe((response: CreationResponseDTO) => {
      console.log(response);
    });
  }
}
