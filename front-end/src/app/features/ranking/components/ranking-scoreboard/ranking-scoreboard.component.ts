import { Component, OnInit } from '@angular/core';
import { ScoreboardDTO } from '../../models/ranking.model';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import { RankingService } from '../../services/ranking.service';

@Component({
  selector: 'app-ranking-scoreboard',
  templateUrl: './ranking-scoreboard.component.html',
  styleUrls: ['./ranking-scoreboard.component.css'],
  standalone: true,
  imports: [CommonModule]
})
export class RankingScoreboardComponent implements OnInit {
  scoreboard$!: Observable<ScoreboardDTO>;

  constructor(private rankingService: RankingService) { }

  ngOnInit(): void {
    this.scoreboard$ = this.rankingService.getScoreboard();
  }
}