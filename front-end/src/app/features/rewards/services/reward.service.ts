import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {RewardCreationDTO, RewardCreatedResponseDTO, RewardIdDTO} from '../models/reward.model';
import {RewardSummaryDTO} from "../models/reward.model";
import {RewardDetailDTO} from "../models/reward.model";
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class RewardService {
  private apiUrl = `${environment.apiUrl}/rewards`;

  constructor(private http: HttpClient) {}

  createReward(dto: RewardCreationDTO): Observable<RewardCreatedResponseDTO> {
    return this.http.post<RewardCreatedResponseDTO>(this.apiUrl, dto);
  }

  getRewards(): Observable<RewardSummaryDTO[]> {
    return this.http.get<RewardSummaryDTO[]>(this.apiUrl);
  }

  getRewardById(rewardId: string): Observable<RewardDetailDTO> {
    return this.http.get<RewardDetailDTO>(`${this.apiUrl}/${rewardId}`);
  }

  addRewardTrade(dto: RewardIdDTO): Observable<void> {
    return this.http.post<void>(`http://localhost:5154/point-transactions`, dto);
  }
}
