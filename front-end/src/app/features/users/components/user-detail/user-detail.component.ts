import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError, switchMap } from 'rxjs/operators';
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
export class UserDetailComponent implements OnInit {
  user$!: Observable<UserDetailDTO | null>;
  errorMessage = signal<string | null>(null);

  route = inject(ActivatedRoute);
  userService = inject(UserService);
  errorMessageService = inject(ErrorMessageService);

  ngOnInit(): void {
    this.user$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (id) {
          return this.userService.getUserById(id).pipe(
            catchError((err: HttpErrorResponse) => {
              switch (err.status) {
                case 404:
                  this.errorMessage.set(this.errorMessageService.getMessage('USER_NOT_FOUND'));
                  break;
                default:
                  this.errorMessage.set(this.errorMessageService.getGenericMessage(err.status));
                  break;
              }
              return of(null);
            })
          );
        } else {
          this.errorMessage.set('No se ha proporcionado un ID de usuario válido.');
          return of(null);
        }
      })
    );
  }
}