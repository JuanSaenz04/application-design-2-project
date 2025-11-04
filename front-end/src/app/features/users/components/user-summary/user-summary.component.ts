import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of } from 'rxjs';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UserSummaryDTO } from '../../models/user.model';
import { UserService } from '../../services/user.service';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorMessageService } from '../../../../core/services/error-message.service';

type UserSummaryState =
  | { loading: true }
  | { loading: false; users: UserSummaryDTO[] }
  | { loading: false; error: string };

@Component({
  selector: 'app-user-summary',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatIconModule,
    MatButtonModule,
  ],
  templateUrl: './user-summary.component.html',
  styleUrl: './user-summary.component.css'
})
export class UserSummaryComponent {
  private userService = inject(UserService);
  private errorMessageService = inject(ErrorMessageService);

  state = toSignal(
    this.userService.getUsersSummary().pipe(
      map(users => ({ loading: false, users } as UserSummaryState)),
      catchError((err: HttpErrorResponse) => {
        const error = this.errorMessageService.getGenericMessage(err.status);
        return of<UserSummaryState>({ loading: false, error });
      })
    ),
    { initialValue: { loading: true } as UserSummaryState }
  );

  isLoading(state: UserSummaryState): state is { loading: true } {
    return state.loading;
  }

  hasError(state: UserSummaryState): state is { loading: false; error: string } {
    return !state.loading && 'error' in state;
  }

  hasUsers(state: UserSummaryState): state is { loading: false; users: UserSummaryDTO[] } {
    return !state.loading && 'users' in state;
  }
}
