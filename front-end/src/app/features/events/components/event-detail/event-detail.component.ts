import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { EventService } from '../../services/event.service';
import {catchError, finalize, Observable, of, tap} from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import { EventDetailDTO } from '../../models/event.model';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {MatProgressSpinner} from '@angular/material/progress-spinner';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';

@Component({
  selector: 'app-event-detail',
  standalone: true,
  imports: [CommonModule, MatCard, MatCardContent, MatCardHeader, MatCardTitle, MatProgressSpinner],
  templateUrl: './event-detail.component.html',
  styleUrls: ['./event-detail.component.css']
})
export class EventDetailComponent implements OnInit {
  event$!: Observable<EventDetailDTO | null>;
  isLoading = false;
  errorMessage: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private eventService: EventService,
  ) { }

  ngOnInit(): void {
    this.event$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (!id) {
          this.isLoading = false;
          return of(null);
        }

        this.isLoading = true;
        this.errorMessage = null;

        return this.eventService.getEventById(id).pipe(
          tap(() => {
            this.errorMessage = null;
          }),
          catchError((error: HttpErrorResponse) => {
            const errorResponse: ErrorResponse = error.error;
            this.errorMessage = errorResponse.message;
            console.error(error);
            return of(null);
          }),
          finalize(() => {
            this.isLoading = false;
          })
        );
      })
    );
  }
}
