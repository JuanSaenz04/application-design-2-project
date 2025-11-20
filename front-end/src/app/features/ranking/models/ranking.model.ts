export interface ScoreboardDTO {
    topVisitors: UserScoreDTO[];
}

interface UserScoreDTO {
    userId: string;
    email: string;
    totalScore: number;
}