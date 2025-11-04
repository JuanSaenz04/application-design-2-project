import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { take } from 'rxjs';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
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
import { ErrorMessageService } from '../../../../core/services/error-message.service';
import { ErrorResponse } from '../../../../models/error.model';

@Component({
  selector: 'app-create-user',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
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
    private fb = inject(FormBuilder);
    private userService = inject(UserService);
    private errorMessageService = inject(ErrorMessageService);

    userForm = this.fb.group({
        firstName: ['', Validators.required],
        lastName: ['', Validators.required],
        email: ['', [Validators.required, Validators.email]],
        password: ['', Validators.required],
        birthDate: [null as Date | null],
        membershipType: [''],
        roles: [[] as string[]]
    });

    availableRoles = ['Administrator', 'Operator', 'Visitor'];
    successMessage = signal<string | null>(null);
    errorMessage = signal<string | null>(null);

    isRoleSelected(role: string): boolean {
        const roles = this.userForm.get('roles')?.value || [];
        return roles.includes(role);
    }

    onRoleChange(event: MatCheckboxChange) {
        const role = event.source.value;
        const currentRoles = this.userForm.get('roles')?.value || [];

        if (event.checked) {
            if (!currentRoles.includes(role)) {
                this.userForm.patchValue({
                    roles: [...currentRoles, role]
                });
            }
        } else {
            this.userForm.patchValue({
                roles: currentRoles.filter(r => r !== role)
            });
        }
    }

    onUserCreate() {
        if (this.userForm.invalid) {
            this.errorMessage.set('Por favor, completa todos los campos requeridos correctamente.');
            this.successMessage.set(null);
            return;
        }

        const userData = this.userForm.value as UserCreationDTO;

        this.userService.createUser(userData).pipe(take(1)).subscribe({
            next: (response) => {
                this.successMessage.set(`Usuario creado exitosamente con ID: ${response.userId}`);
                this.errorMessage.set(null);
            },
            error: (err: HttpErrorResponse) => {
                switch (err.status) {
                    case 400:
                      let apiError: ErrorResponse = err.error;
                      if (apiError.message === 'BirthDate must be provided for Visitor role.') {
                        this.errorMessage.set(this.errorMessageService.getMessage('MISSING_BIRTHDATE'));
                      } else {
                        this.errorMessage.set(this.errorMessageService.getGenericMessage(err.status));
                      }
                      break;
                    case 409:
                      this.errorMessage.set(this.errorMessageService.getMessage('AUTH_EMAIL_IN_USE'));
                      break;
                    default:
                      this.errorMessage.set(this.errorMessageService.getGenericMessage(err.status));
                      break;
                }
                this.successMessage.set(null);
            }
        });
    }
}
