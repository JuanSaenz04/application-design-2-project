import {Component, signal} from '@angular/core';
import {HasRoleDirective} from '../../../auth/directives/has-role.directive';
import {MatButton} from '@angular/material/button';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {
  MatCell,
  MatCellDef,
  MatColumnDef,
  MatHeaderCell,
  MatHeaderRow,
  MatHeaderRowDef,
  MatRow, MatRowDef, MatTable
} from '@angular/material/table';
import {NgIf} from '@angular/common';
import {AttractionSummaryEventDTO} from '../../models/event.model';
import {EventService} from '../../services/event.service';
import {HttpErrorResponse} from '@angular/common/http';
import {ActivatedRoute} from '@angular/router';
import {switchMap} from 'rxjs/operators';
import {catchError, finalize, map, Observable, of} from 'rxjs';

@Component({
  selector: 'app-event-attractions',
  imports: [
    HasRoleDirective,
    MatButton,
    MatCard,
    MatCardContent,
    MatCardHeader,
    MatCardTitle,
    MatCell,
    MatCellDef,
    MatColumnDef,
    MatHeaderCell,
    MatHeaderRow,
    MatHeaderRowDef,
    MatRow,
    MatRowDef,
    MatTable,
    NgIf
  ],
  templateUrl: './event-attractions.component.html',
  styleUrls: ['./event-attractions.component.css']
})
export class EventAttractionsComponent {

  attractions: AttractionSummaryEventDTO[] = [];
  displayedColumns: string[] = ['attractioId', 'name', 'actions'];

  errorMessage = signal<string | null>(null);
  isLoading = signal(false);
  currentEventId: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private eventService: EventService,
  ) { }

  ngOnInit() {
    this.route.paramMap.pipe(
      map(params => params.get('id')),
      switchMap((eventId: string | null): Observable<AttractionSummaryEventDTO[] | null> => {
        if (!eventId) {
          this.isLoading.set(false);
          return of(null);
        }
        this.currentEventId = eventId;
        return this.loadAttractions(eventId);
      }),
      catchError((error: any) => {
        const message =
          error instanceof HttpErrorResponse
            ? error.error?.message
            : 'Error al obtener las atracciones del evento.';

        this.errorMessage.set(message);
        console.error(error);
        return of(null);
      })
    ).subscribe((data: AttractionSummaryEventDTO[] | null) => {
      if (data) {
        this.attractions = data;
      } else {
        this.attractions = [];
      }
      this.isLoading.set(false);
    });
  }

  loadAttractions(eventId: string): Observable<AttractionSummaryEventDTO[] | null> {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    return this.eventService.getAttractions(eventId).pipe(
      catchError((error: HttpErrorResponse) => {
        this.errorMessage.set(error.error.message);
        console.error(error);
        return of(null);
      }),
      finalize(() => {
        this.isLoading.set(false);
      })
    );
  }

  deleteAttraction(eventId: string, attractionId: string) {
    this.eventService.deleteAttraction(eventId, attractionId).subscribe({
      next: () => {
        this.attractions = this.attractions.filter(a => a.attractionId !== attractionId);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(error.error.message);
        console.error(error);
      }
    });
  }
}
