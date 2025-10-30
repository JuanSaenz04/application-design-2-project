import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { EventService } from '../../services/event.service';
import { HttpErrorResponse } from '@angular/common/http';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {ErrorResponse} from '../../../../models/error.model';
import { EventSummaryDTO } from '../../models/event.model';
import {MatMenuItem} from '@angular/material/menu';
import {RouterLink} from '@angular/router';
import {MatIcon} from '@angular/material/icon';

@Component({
  selector: 'app-event-list',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule,
    MatCardHeader,
    MatCardTitle,
    MatCardContent,
    MatCard,
    RouterLink,
    MatIcon
  ],
  templateUrl: './event-list.component.html',
  styleUrls: ['./event-list.component.css']
})
export class EventListComponent implements OnInit {

  events: EventSummaryDTO[] = [];
  displayedColumns: string[] = ['id', 'name', 'actions'];

  errorMessage: string | null = null;
  isLoading = false;

  constructor(private eventService: EventService) {}

  ngOnInit() {
    this.loadEvents();
  }

  loadEvents() {
    this.isLoading = true;
    this.errorMessage = null;

    this.eventService.getEvents().subscribe({
      next: (data: EventSummaryDTO[]) => {
        this.events = data;
        this.isLoading = false;
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse.message;
        console.error(error);
        this.isLoading = false;
      }
    });
  }

  viewEvent(eventId: number) {
    console.log(`Ver detalle del evento ${eventId}`);
  }

  deleteEvent(eventId: string) {
    this.eventService.deleteEvent(eventId).subscribe({
      next: () => {
        this.events = this.events.filter(e => e.eventId !== eventId);
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage = errorResponse.message;
        console.error(error);
      }
    });
  }
}
