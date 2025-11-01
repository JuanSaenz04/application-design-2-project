import {ChangeDetectionStrategy, Component, OnInit, signal} from '@angular/core';
import {ActivatedRoute, RouterLink} from '@angular/router';
import { EventService } from '../../services/event.service';
import { catchError, finalize, Observable, of, tap } from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import { EventDetailDTO } from '../../models/event.model';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {MatProgressSpinner} from '@angular/material/progress-spinner';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';
import {MatButton} from '@angular/material/button';

@Component({
  selector: 'app-event-detail',
  standalone: true,
  imports: [CommonModule, MatCard, MatCardContent, MatCardHeader, MatCardTitle, MatProgressSpinner, MatButton, RouterLink],
  templateUrl: './event-detail.component.html',
  styleUrls: ['./event-detail.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EventDetailComponent implements OnInit {
  event$!: Observable<EventDetailDTO | null>;
  isLoading = signal(false);
  errorMessage = signal<string | null>(null);

  constructor(
    private route: ActivatedRoute,
    private eventService: EventService,
  ) { }

  ngOnInit(): void {
    this.event$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (!id) {
          this.isLoading.set(false);
          return of(null);
        }

        this.isLoading.set(true);
        this.errorMessage.set(null);

        return this.eventService.getEventById(id).pipe(
          tap(() => {
            this.errorMessage.set(null);
          }),
          catchError((error: HttpErrorResponse) => {
            const errorResponse: ErrorResponse = error.error;
            this.errorMessage.set(error.error.message);
            console.error(error);
            return of(null);
          }),
          finalize(() => {
            this.isLoading.set(false);
          })
        );
      })
    );
  }
}
