import {Component, EventEmitter, Input, Output, signal, SimpleChanges} from '@angular/core';
import {AttractionSummaryEventDTO} from '../../models/event.model';
import {HttpErrorResponse} from '@angular/common/http';
import {catchError, of, Subject} from 'rxjs';
import {AttractionService} from '../../../attractions/services/attraction.service';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {MatButton} from '@angular/material/button';
import {MatFormField, MatLabel} from '@angular/material/form-field';
import {MatSelect} from '@angular/material/select';
import {MatOption} from '@angular/material/core';
import {EventService} from '../../services/event.service';
import {NgForOf, NgIf} from '@angular/common';

@Component({
  selector: 'app-event-add-attractions',
  imports: [
    MatFormField,
    MatLabel,
    MatOption,
    MatSelect,
    ReactiveFormsModule,
    MatButton,
    FormsModule,
    NgIf,
    NgForOf
  ],
  templateUrl: './event-add-attractions.component.html',
  styleUrls: ['./event-add-attractions.component.css']
})
export class EventAddAttractionsComponent {
  availableAttractions: AttractionSummaryEventDTO[] = [];
  selectedAttractionId: string | null = null;
  errorMessage = signal<string | null>(null);
  @Input() currentEventId!: string;
  @Input() reloadTrigger?: Subject<void>;
  @Input() currentAttractions: AttractionSummaryEventDTO[] = [];
  @Output() attractionAdded = new EventEmitter<void>();

  constructor(private attractionService: AttractionService, private eventService: EventService) {}

  ngOnInit() {
    this.loadAvailableAttractions();

    if (this.reloadTrigger) {
      this.reloadTrigger.subscribe(() => {
        this.loadAvailableAttractions();
      });
    }
  }

  loadAvailableAttractions() {
    this.attractionService.getAttractions().pipe(
      catchError((error: HttpErrorResponse) => {
        this.errorMessage.set(error.error.message);
        console.error(error);
        return of([]);
      })
    ).subscribe(data => {
      const existingIds = new Set(this.currentAttractions.map(a => a.attractionId));
      this.availableAttractions = data.filter(a => !existingIds.has(a.attractionId));
    });
  }

  addAttraction() {
    if (!this.currentEventId || !this.selectedAttractionId) {
      this.errorMessage.set('Event ID or Attraction ID is missing.');
      return;
    }

    this.eventService.addAttraction(this.currentEventId, { attractionId: this.selectedAttractionId }).pipe(
      catchError((error: HttpErrorResponse) => {
        this.errorMessage.set(error.error.message);
        console.error(error);
        return of(null);
      })
    ).subscribe({
      next: () => {
        this.attractionAdded.emit();
        this.availableAttractions = this.availableAttractions.filter(a => a.attractionId !== this.selectedAttractionId);
        this.selectedAttractionId = null;
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(error.error.message);
        console.error(error);
      }
    });
  }
}
