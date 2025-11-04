import { Component, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { UserDetailDTO, UserModificationDTO } from '../../models/user.model';
import { UserService } from '../../services/user.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorMessageService } from '../../../../core/services/error-message.service';

type ProfileState =
  | { loading: true }
  | { loading: false; user: UserDetailDTO }
  | { loading: false; error: string };

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatIconModule,
  ],
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css']
})
export class ProfileComponent {
  private userService = inject(UserService);
  private errorMessageService = inject(ErrorMessageService);

  private reloadTrigger = signal(0);
  state = signal<ProfileState>({ loading: true });

  isModifying = signal(false);
  modifiedUser: UserModificationDTO = {
    email: '',
    firstName: '',
    lastName: '',
  };
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  constructor() {
    effect(() => {
      this.reloadTrigger();

      this.state.set({ loading: true });

      this.userService.getUserProfile().subscribe({
        next: (user) => {
          this.state.set({ loading: false, user });
        },
        error: (err: HttpErrorResponse) => {
          const error = this.errorMessageService.getGenericMessage(err.status);
          this.state.set({ loading: false, error });
        }
      });
    });
  }

  onEditProfile() {
    const currentState = this.state();
    if (this.hasUser(currentState)) {
      this.modifiedUser = { ...currentState.user };
      this.isModifying.set(true);
      this.successMessage.set(null);
      this.errorMessage.set(null);
    }
  }

  onSaveProfile() {
    if (this.modifiedUser) {
      this.userService.updateUserProfile(this.modifiedUser).subscribe({
        next: () => {
          this.isModifying.set(false);
          this.reloadTrigger.update(n => n + 1);
          this.successMessage.set('Perfil actualizado con éxito.');
          this.errorMessage.set(null);
        },
        error: (err: HttpErrorResponse) => {
          switch (err.status) {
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

  onCancelEdit() {
    this.isModifying.set(false);
    this.successMessage.set(null);
    this.errorMessage.set(null);
  }

  isLoading(state: ProfileState): state is { loading: true } {
    return state.loading;
  }

  hasError(state: ProfileState): state is { loading: false; error: string } {
    return !state.loading && 'error' in state;
  }

  hasUser(state: ProfileState): state is { loading: false; user: UserDetailDTO } {
    return !state.loading && 'user' in state;
  }
}
