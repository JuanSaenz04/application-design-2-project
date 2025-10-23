export interface UserSignupDTO {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    birthDate: Date;
}

export interface CreationResponseDTO {
    userId: string;
}