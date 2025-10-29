import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { RewardService } from '../../services/reward.service';
import { Observable } from 'rxjs';
import { switchMap } from 'rxjs/operators';
import { CommonModule } from '@angular/common';
import { RewardDetailDTO } from '../../models/reward.model';

@Component({
  selector: 'app-reward-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './reward-detail.component.html',
  styleUrls: ['./reward-detail.component.css']
})
export class RewardDetailComponent implements OnInit {
  reward$!: Observable<RewardDetailDTO>;

  constructor(
    private route: ActivatedRoute,
    private rewardService: RewardService
  ) { }

  ngOnInit(): void {
    this.reward$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if (id) {
          return this.rewardService.getRewardById(id);
        }
        return new Observable<RewardDetailDTO>();
      })
    );
  }
}
