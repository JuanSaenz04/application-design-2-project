import { Component, inject } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import {GetPointTransactionsResponseDTO, PointTransactionDTO} from '../../models/transaction.model';
import {TransactionService} from '../../services/transaction.service';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from "@angular/material/card";
import {NgIf} from "@angular/common";
import { RankingService } from '../../../ranking/services/ranking.service';
import { catchError, switchMap, of } from 'rxjs';

@Component({
  selector: 'app-transactions-summary',
  imports: [
    MatCard,
    MatCardContent,
    MatCardHeader,
    MatCardTitle,
    MatTableModule,
  ],
  templateUrl: './transactions-summary.component.html',
  styleUrl: './transactions-summary.component.css'
})
export class TransactionsSummaryComponent {
  transactions: PointTransactionDTO[] = [];
  displayedColumns: string[] = ['pointTransactionId', 'points', 'timestamp', 'reason', 'rankingStrategyName'];

  errorMessage: string | null = null;
  isLoading = false;

  private transactionService = inject(TransactionService)
  private rankingService = inject(RankingService);

  ngOnInit() {
    this.loadTransactions();
  }

  loadTransactions() {
    this.isLoading = true;
    this.errorMessage = null;

    this.rankingService.getScoreboard().pipe(
      catchError(() => of(null)), // Ignore the result, we just call this to ensure the scoreboard is up to date
      switchMap(() => this.transactionService.getPointTransactions())
    ).subscribe({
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
