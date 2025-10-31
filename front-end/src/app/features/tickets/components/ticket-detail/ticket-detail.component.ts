import {ChangeDetectionStrategy, Component, OnInit} from '@angular/core';
import {ActivatedRoute, RouterLink} from '@angular/router';
import { TicketService } from '../../services/ticket.service';
import { TicketDetailDTO } from '../../models/ticket.model';
import {BehaviorSubject, catchError, finalize, Observable, of, tap} from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import {MatButton} from '@angular/material/button';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {MatProgressSpinner} from '@angular/material/progress-spinner';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';

@Component({
  selector: 'app-ticket-detail',
  standalone: true,
  imports: [CommonModule, MatButton, MatCard, MatCardContent, MatCardHeader, MatCardTitle, MatProgressSpinner, RouterLink],
  templateUrl: './ticket-detail.component.html',
  styleUrls: ['./ticket-detail.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TicketDetailComponent implements OnInit {
  ticket$!: Observable<TicketDetailDTO | null>;
  isLoading$ = new BehaviorSubject(false);
  errorMessage$ = new BehaviorSubject<string | null>(null);

  constructor(
    private route: ActivatedRoute,
    private ticketService: TicketService
  ) { }

  ngOnInit(): void {
    this.ticket$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (!id) {
          this.isLoading$.next(false);
          return of(null);
        }

        this.isLoading$.next(true);
        this.errorMessage$.next(null);

        return this.ticketService.getTicketById(id).pipe(
          tap(() => {
            this.errorMessage$.next(null);
          }),
          catchError((error: HttpErrorResponse) => {
            const errorResponse: ErrorResponse = error.error;
            this.errorMessage$.next(error.error.message);
            console.error(error);
            return of(null);
          }),
          finalize(() => {
            this.isLoading$.next(false);
          })
        );
      })
    );
  }
}
