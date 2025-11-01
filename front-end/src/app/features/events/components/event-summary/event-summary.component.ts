import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { EventService } from '../../services/event.service';
import { HttpErrorResponse } from '@angular/common/http';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {ErrorResponse} from '../../../../models/error.model';
import { EventSummaryDTO } from '../../models/event.model';
import {RouterLink} from '@angular/router';
import {HasRoleDirective} from '../../../auth/directives/has-role.directive';

@Component({
  selector: 'app-event-summary',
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
    HasRoleDirective,
  ],
  templateUrl: './event-summary.component.html',
  styleUrls: ['./event-summary.component.css']
})
export class EventSummaryComponent implements OnInit {

  events: EventSummaryDTO[] = [];
  displayedColumns: string[] = ['name', 'actions'];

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
