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
