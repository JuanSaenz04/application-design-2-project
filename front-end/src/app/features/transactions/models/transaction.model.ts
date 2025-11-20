export interface PointTransactionDTO {
  pointTransactionId : string,
  userId : string,
  points : number,
  timestamp : Date,
  reason : string,
  rankingStrategyName : string
}

export interface GetPointTransactionsResponseDTO {
  transactions : PointTransactionDTO[]
}
