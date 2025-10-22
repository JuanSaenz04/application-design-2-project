export interface Attraction {
    id: string;
    name: string;
    description: string;
}

export interface CreateAttractionDTO {
    name: string;
    description: string;
}