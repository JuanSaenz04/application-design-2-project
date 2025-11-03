import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, map, of, switchMap } from 'rxjs';
import { CommonModule } from '@angular/common';
import { UserDetailDTO } from '../../models/user.model';
import { UserService } from '../../services/user.service';
import { MatCardModule } from '@angular/material/card';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorMessageService } from '../../../../core/services/error-message.service';

type UserState =
  | { loading: true }
  | { loading: false; user: UserDetailDTO }
  | { loading: false; error: string };

@Component({
  selector: 'app-user-detail',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatIconModule,
  ],
  templateUrl: './user-detail.component.html',
  styleUrls: ['./user-detail.component.css']
})
export class UserDetailComponent {
  private route = inject(ActivatedRoute);
  private userService = inject(UserService);
  private errorMessageService = inject(ErrorMessageService);

  state = toSignal(
    this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (!id) {
          return of<UserState>({
            loading: false,
            error: 'No se ha proporcionado un ID de usuario válido.'
          });
        }

        return this.userService.getUserById(id).pipe(
          map(user => ({ loading: false, user } as UserState)),
          catchError((err: HttpErrorResponse) => {
            const error = err.status === 404
              ? this.errorMessageService.getMessage('USER_NOT_FOUND')
              : this.errorMessageService.getGenericMessage(err.status);
            return of<UserState>({ loading: false, error });
          })
        );
      })
    ),
    { initialValue: { loading: true } as UserState }
  );

  isLoading(state: UserState): state is { loading: true } {
    return state.loading;
  }

  hasError(state: UserState): state is { loading: false; error: string } {
    return !state.loading && 'error' in state;
  }

  hasUser(state: UserState): state is { loading: false; user: UserDetailDTO } {
    return !state.loading && 'user' in state;
  }
}