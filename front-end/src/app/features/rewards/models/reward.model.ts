export interface RewardCreationDTO {
  name: string;
  description: string;
  cost: number;
  quantity: number;
  membershipLevelRequired: string;
}

export interface RewardCreatedResponseDTO {
  rewardId: string;
}

export interface RewardSummaryDTO {
  rewardId: string;
  name: string;
}

export interface RewardDetailDTO {
  rewardId: string;
  name: string;
  description: string;
  cost: number;
  quantity: number;
  membershipLevelRequired: string;
}

export interface RewardIdDTO {
  rewardId: string;
}
