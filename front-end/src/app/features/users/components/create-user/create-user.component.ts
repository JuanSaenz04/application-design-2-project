import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { take } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxChange, MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { UserCreationDTO } from '../../models/user.model';
import { UserService } from '../../services/user.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorResponse } from '../../../../models/error.model';

@Component({
  selector: 'app-create-user',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule,
    MatCheckboxModule,
    MatButtonModule
  ],
  templateUrl: './create-user.component.html',
  styleUrl: './create-user.component.css'
})
export class CreateUserComponent {
    constructor(private userService: UserService) { }

    user: UserCreationDTO = {
        firstName: '',
        lastName: '',
        email: '',
        password: '',
        roles: [],
    }

    availableRoles = ['Administrator', 'Operator', 'Visitor'];
    successMessage = signal<string | null>(null);
    errorMessage = signal<string | null>(null);

    onRoleChange(event: MatCheckboxChange) {
        const role = event.source.value;
        if (event.checked) {
            if (!this.user.roles.includes(role)) {
                this.user.roles.push(role);
            }
        } else {
            this.user.roles = this.user.roles.filter(r => r !== role);
        }
    }

    onUserCreate() {
        this.userService.createUser(this.user).pipe(take(1)).subscribe({
            next: (response) => {
                this.successMessage.set(`Usuario creado exitosamente con ID: ${response.userId}`);
                this.errorMessage.set(null);
            },
            error: (err: HttpErrorResponse) => {
                if (err.status >= 400 && err.status < 500) {
                    var message: ErrorResponse = err.error;
                    this.errorMessage.set(`Error al crear el usuario: ${message.message}`);
                } else {
                    this.errorMessage.set('Error al crear el usuario. Por favor, inténtelo de nuevo.');
                }
                this.successMessage.set(null);
            }
        });
    }
}
