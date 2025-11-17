import { Component } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import {GetPointTransactionsResponseDTO, PointTransactionDTO} from '../../models/transaction.model';
import {TransactionService} from '../../services/transaction.service';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from "@angular/material/card";
import {NgIf} from "@angular/common";

@Component({
  selector: 'app-transactions-summary',
  imports: [
    MatCard,
    MatCardContent,
    MatCardHeader,
    MatCardTitle,
    MatTableModule,
    NgIf
  ],
  templateUrl: './transactions-summary.component.html',
  styleUrl: './transactions-summary.component.css'
})
export class TransactionsSummaryComponent {
  transactions: PointTransactionDTO[] = [];
  displayedColumns: string[] = ['pointTransactionId', 'points', 'timestamp', 'reason', 'rankingStrategyName'];

  errorMessage: string | null = null;
  isLoading = false;

  constructor(private transactionService: TransactionService) {}

  ngOnInit() {
    this.loadTransactions();
  }

  loadTransactions() {
    this.isLoading = true;
    this.errorMessage = null;

    this.transactionService.getPointTransactions().subscribe({
      next: (data: GetPointTransactionsResponseDTO) => {
        this.transactions = data.transactions;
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
}
