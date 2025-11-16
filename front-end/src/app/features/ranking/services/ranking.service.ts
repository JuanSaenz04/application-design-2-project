import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ScoreboardDTO } from "../models/ranking.model";
import { environment } from "../../../../environments/environment";

@Injectable({
    providedIn: 'root'
})
export class RankingService {
    private apiUrl = `${environment.apiUrl}/ranking`;

    constructor(private http: HttpClient) {}

    getScoreboard(): Observable<ScoreboardDTO> {
        return this.http.get<ScoreboardDTO>(this.apiUrl);
    }
}