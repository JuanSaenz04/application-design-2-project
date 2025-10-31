import {ChangeDetectionStrategy, Component, OnInit} from '@angular/core';
import {ActivatedRoute, RouterLink} from '@angular/router';
import { RewardService } from '../../services/reward.service';
import {BehaviorSubject, catchError, finalize, Observable, of, tap} from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import { RewardDetailDTO } from '../../models/reward.model';
import {MatButton} from '@angular/material/button';
import {MatCard, MatCardContent, MatCardHeader, MatCardTitle} from '@angular/material/card';
import {MatProgressSpinner} from '@angular/material/progress-spinner';
import {HttpErrorResponse} from '@angular/common/http';
import {ErrorResponse} from '../../../../models/error.model';

@Component({
  selector: 'app-reward-detail',
  standalone: true,
  imports: [CommonModule, MatButton, MatCard, MatCardContent, MatCardHeader, MatCardTitle, MatProgressSpinner, RouterLink],
  templateUrl: './reward-detail.component.html',
  styleUrls: ['./reward-detail.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RewardDetailComponent implements OnInit {
  reward$!: Observable<RewardDetailDTO | null>;
  isLoading$ = new BehaviorSubject(false);
  errorMessage$ = new BehaviorSubject<string | null>(null);

  constructor(
    private route: ActivatedRoute,
    private rewardService: RewardService
  ) { }

  ngOnInit(): void {
    this.reward$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (!id) {
          this.isLoading$.next(false);
          return of(null);
        }

        this.isLoading$.next(true);
        this.errorMessage$.next(null);

        return this.rewardService.getRewardById(id).pipe(
          tap(() => {
            this.errorMessage$.next(null);
          }),
          catchError((error: HttpErrorResponse) => {
            this.errorMessage$.next(error.error.message);
            console.error(error);
            return of(null);
          }),
          finalize(() => {
            this.isLoading$.next(false);
          })
        );
      })
    );
  }
}
