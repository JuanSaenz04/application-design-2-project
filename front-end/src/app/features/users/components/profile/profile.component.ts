import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { Observable, take } from 'rxjs';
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
export class ProfileComponent implements OnInit {
  user$!: Observable<UserDetailDTO>;
  isModifying: WritableSignal<boolean> = signal(false);
  modifiedUser: UserModificationDTO = {
    email: '',
    firstName: '',
    lastName: '',
  }
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  userService = inject(UserService);
  errorMessageService = inject(ErrorMessageService);

  ngOnInit(): void {
    this.user$ = this.userService.getUserProfile();
  }

  onEditProfile() {
    this.user$.pipe(take(1)).subscribe(user => {
      this.modifiedUser = { ...user };
      this.isModifying.set(true);
    });
  }

  onSaveProfile() {
    if (this.modifiedUser) {
      this.userService.updateUserProfile(this.modifiedUser).subscribe({
        next: () => {
          this.isModifying.set(false);
          this.user$ = this.userService.getUserProfile();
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
  }
}
