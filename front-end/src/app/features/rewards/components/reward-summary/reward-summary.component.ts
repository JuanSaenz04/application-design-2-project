import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { RewardService } from '../../services/reward.service';
import { HttpErrorResponse } from '@angular/common/http';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {ErrorResponse} from '../../../../models/error.model';
import { RewardSummaryDTO } from '../../models/reward.model';
import {RouterLink} from '@angular/router';

@Component({
  selector: 'app-reward-summary',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatButtonModule,
    MatCardHeader,
    MatCardTitle,
    MatCardContent,
    MatCard,
    RouterLink
  ],
  templateUrl: './reward-summary.component.html',
  styleUrls: ['./reward-summary.component.css']
})
export class RewardSummaryComponent implements OnInit {

  rewards = signal<RewardSummaryDTO[]>([]);
  displayedColumns: string[] = ['name', 'actions'];

  errorMessage = signal<string | null>(null);
  buyingErrorMessage = signal<string | null>(null);
  successMessage = signal<string | null>(null);
  isLoading = signal(false);

  constructor(private rewardService: RewardService) {}

  ngOnInit() {
    this.loadRewards();
  }

  loadRewards() {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.buyingErrorMessage.set(null);
    this.successMessage.set(null);

    this.rewardService.getRewards().subscribe({
      next: (data: RewardSummaryDTO[]) => {
        this.rewards.set(data);
        this.isLoading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.errorMessage.set(errorResponse.message);
        console.error(error);
        this.isLoading.set(false);
      }
    });
  }

  addRewardTrade(rewardId: string) {
    this.rewardService.addRewardTrade({ rewardId: rewardId }).subscribe({
      next: () => {
        this.successMessage.set(`Recompensa con ID: ${rewardId} comprada exitosamente`);
        this.buyingErrorMessage.set(null);
      },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        this.buyingErrorMessage.set(errorResponse.message);
        console.error(error);
        this.successMessage.set(null);
      }
    });
  }
}
