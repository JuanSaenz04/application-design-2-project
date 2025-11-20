import { Component, inject, OnInit, signal } from '@angular/core';
import { ScoreboardDTO } from '../../models/ranking.model';
import { CommonModule } from '@angular/common';
import { catchError, EMPTY, Observable } from 'rxjs';
import { RankingService } from '../../services/ranking.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ErrorMessageService } from '../../../../core/services/error-message.service';

@Component({
  selector: 'app-ranking-scoreboard',
  templateUrl: './ranking-scoreboard.component.html',
  styleUrls: ['./ranking-scoreboard.component.css'],
  standalone: true,
  imports: [CommonModule]
})
export class RankingScoreboardComponent implements OnInit {
  scoreboard$!: Observable<ScoreboardDTO>;
  errorMessage = signal<string | null>(null);
  errorMessageService = inject(ErrorMessageService);

  constructor(private rankingService: RankingService) { }

  ngOnInit(): void {
    this.scoreboard$ = this.rankingService.getScoreboard().pipe(
        catchError((error: HttpErrorResponse) => {
          this.errorMessage.set(this.errorMessageService.getGenericMessage(error.status));
          return EMPTY;
        }));
  }
}