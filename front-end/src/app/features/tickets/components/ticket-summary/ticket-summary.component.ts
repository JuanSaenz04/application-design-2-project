import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { TicketService } from '../../services/ticket.service';
import { TicketSummaryDTO } from '../../models/ticket.model';
import { HttpErrorResponse } from '@angular/common/http';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {ErrorResponse} from '../../../../models/error.model';

@Component({
  selector: 'app-ticket-summary',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule,
    MatCardHeader,
    MatCardTitle,
    MatCardContent,
    MatCard
  ],
  templateUrl: './ticket-summary.component.html',
  styleUrls: ['./ticket-summary.component.css']
})
export class TicketSummaryComponent implements OnInit {

  tickets: TicketSummaryDTO[] = [];
  displayedColumns: string[] = ['id', 'date', 'eventId', 'actions'];

  errorMessage: string | null = null;
  isLoading = false;

  constructor(private ticketService: TicketService) {}

  ngOnInit() {
    this.loadTickets();
  }

  loadTickets() {
    this.isLoading = true;
    this.errorMessage = null;

    this.ticketService.getTickets().subscribe({
      next: (data: TicketSummaryDTO[]) => {
        this.tickets = data;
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

  viewTicket(ticketId: number) {
    console.log(`Ver detalle del ticket ${ticketId}`);
  }
}
