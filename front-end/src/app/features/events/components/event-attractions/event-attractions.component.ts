import {Component, signal} from '@angular/core';
import {HasRoleDirective} from '../../../auth/directives/has-role.directive';
import {MatButton} from '@angular/material/button';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {MatTableModule} from '@angular/material/table';
import {NgIf} from '@angular/common';
import {AttractionSummaryEventDTO} from '../../models/event.model';
import {EventService} from '../../services/event.service';
import {HttpErrorResponse} from '@angular/common/http';
import {ActivatedRoute, RouterLink} from '@angular/router';
import {switchMap} from 'rxjs/operators';
import {catchError, finalize, map, Observable, of, Subject} from 'rxjs';
import { EventAddAttractionsComponent } from '../event-add-attractions/event-add-attractions.component';

@Component({
  selector: 'app-event-attractions',
  imports: [
    HasRoleDirective,
    MatButton,
    MatCard,
    MatCardContent,
    MatCardHeader,
    MatCardTitle,
    MatTableModule,
    NgIf,
    EventAddAttractionsComponent,
    RouterLink
  ],
  templateUrl: './event-attractions.component.html',
  styleUrls: ['./event-attractions.component.css']
})
export class EventAttractionsComponent {

  attractions: AttractionSummaryEventDTO[] = [];
  displayedColumns: string[] = ['attractionId', 'name', 'actions'];

  errorMessage = signal<string | null>(null);
  isLoading = signal(false);
  currentEventId: string | null = null;
  reloadAttractions$ = new Subject<void>();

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

    const obs = this.eventService.getAttractions(eventId).pipe(
      catchError((error: HttpErrorResponse) => {
        this.errorMessage.set(error.error.message);
        console.error(error);
        return of(null);
      }),
      finalize(() => {
        this.isLoading.set(false);
      })
    );

    obs.subscribe(data => {
      this.attractions = data ?? [];
    });

    return obs;
  }

  onAttractionAdded() {
    if (!this.currentEventId) return;
    this.loadAttractions(this.currentEventId).subscribe(data => {
      this.attractions = [...(data ?? [])];
    });
  }

  deleteAttraction(eventId: string, attractionId: string) {
    this.eventService.deleteAttraction(eventId, attractionId).subscribe({
      next: () => {
        this.attractions = this.attractions.filter(a => a.attractionId !== attractionId);
        this.reloadAttractions$.next();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(error.error.message);
        console.error(error);
      }
    });
  }
}
