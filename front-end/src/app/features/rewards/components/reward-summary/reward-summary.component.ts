import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { RewardService } from '../../services/reward.service';
import { HttpErrorResponse } from '@angular/common/http';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {ErrorResponse} from '../../../../models/error.model';
import { RewardSummaryDTO } from '../../models/reward.model';
import {RouterLink} from '@angular/router';
import { ErrorMessageService } from '../../../../core/services/error-message.service';
import { RankingService } from '../../../ranking/services/ranking.service';
import { catchError, of, switchMap } from 'rxjs';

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

  private rewardService = inject(RewardService);
  private errorMessageService = inject(ErrorMessageService);
  private rankingService = inject(RankingService);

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
    this.rankingService.getScoreboard().pipe(
        catchError(() => of(null)), // Ignore the result, we just call this to ensure the scoreboard is up to date
        switchMap(() => this.rewardService.addRewardTrade({ rewardId: rewardId }))
    ).subscribe({
        next: () => {
            this.successMessage.set(`Recompensa con ID: ${rewardId} comprada exitosamente`);
            this.buyingErrorMessage.set(null);
        },
      error: (error: HttpErrorResponse) => {
        const errorResponse: ErrorResponse = error.error;
        if (error.status === 409) {
            switch (errorResponse.message) {
                case 'User does not have the membership level required to trade for reward':
                    this.buyingErrorMessage.set(this.errorMessageService.getMessage('INSUFFICIENT_MEMBERSHIP_LEVEL'));
                    break;
                case 'User does not have enough points to trade for reward':
                    this.buyingErrorMessage.set(this.errorMessageService.getMessage('INSUFFICIENT_POINTS'));
                    break;
                case 'There are no rewards left to trade':
                    this.buyingErrorMessage.set(this.errorMessageService.getMessage('NO_REWARDS_AVAILABLE'));
                    break;
            }
        } else {
            this.buyingErrorMessage.set(this.errorMessageService.getGenericMessage(error.status));
        }

        if (error.status >= 500 && error.status < 600) {
            console.error(`error`);
        }
        this.successMessage.set(null);
      }
    })
  }
}
