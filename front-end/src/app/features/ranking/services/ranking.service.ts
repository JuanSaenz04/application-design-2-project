import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ScoreboardDTO } from "../models/ranking.model";

@Injectable({
    providedIn: 'root'
})
export class RankingService {
    private apiUrl = 'http://localhost:5154/ranking';

    constructor(private http: HttpClient) {}

    getScoreboard(): Observable<ScoreboardDTO> {
        return this.http.get<ScoreboardDTO>(this.apiUrl);
    }
}