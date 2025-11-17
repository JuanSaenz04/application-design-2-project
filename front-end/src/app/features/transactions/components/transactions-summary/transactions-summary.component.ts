import { Component } from '@angular/core';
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
import {GetPointTransactionsResponseDTO, PointTransactionDTO} from '../../models/transaction.model';
import {TransactionService} from '../../services/transaction.service';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';

@Component({
  selector: 'app-transactions-summary',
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
  templateUrl: './transactions-summary.component.html',
  styleUrl: './transactions-summary.component.css'
})
export class TransactionsSummaryComponent {
  transactions: PointTransactionDTO[] = [];
  displayedColumns: string[] = ['name', 'actions'];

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
