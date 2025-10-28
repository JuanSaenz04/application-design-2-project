import { RoleDTO } from "./role.model";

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

export interface UserSummaryDTO {
    userId: string;
    email: string;
}

export interface UserDetailDTO {
    userId: string;
    firstName: string;
    lastName: string;
    email: string;
    roles: RoleDTO[];
    birthDate?: Date;
    membershipLevel?: string;
}

export interface UserModificationDTO {
    firstName: string;
    lastName: string;
    email: string;
}

export interface UserCreationDTO {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    roles: string[];
    birthDate?: Date;
    membershipType?: string;
}