import { Component, OnInit } from '@angular/core';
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

  rewards: RewardSummaryDTO[] = [];
  displayedColumns: string[] = ['name', 'actions'];

  errorMessage: string | null = null;
  isLoading = false;

  constructor(private rewardService: RewardService) {}

  ngOnInit() {
    this.loadRewards();
  }

  loadRewards() {
    this.isLoading = true;
    this.errorMessage = null;

    this.rewardService.getRewards().subscribe({
      next: (data: RewardSummaryDTO[]) => {
        this.rewards = data;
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

  viewReward(rewardId: number) {
    console.log(`Ver detalle de la recompensa ${rewardId}`);
  }
}
