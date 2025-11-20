import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {Observable} from 'rxjs';
import {GetPointTransactionsResponseDTO} from '../models/transaction.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TransactionService {
  private apiUrl = `${environment.apiUrl}/point-transactions`;

  constructor(private http: HttpClient) {}

  getPointTransactions(): Observable<GetPointTransactionsResponseDTO> {
    return this.http.get<GetPointTransactionsResponseDTO>(this.apiUrl);
  }
}
