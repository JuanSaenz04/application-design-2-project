import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { AvailableStrategiesDTO, SetRankingStrategyDTO } from "../models/strategy.model";
import { environment } from "../../../../environments/environment";

@Injectable({
    providedIn: 'root'
})
export class StrategyService {
    private apiUrl = `${environment.apiUrl}/strategies`;

    constructor(private http: HttpClient) {}
    
    getAvailableStrategies(): Observable<AvailableStrategiesDTO> {
        return this.http.get<AvailableStrategiesDTO>(this.apiUrl);
    }

    setStrategy(strategyName: string): Observable<void> {
        var dto: SetRankingStrategyDTO = {
            strategyName
        }
        return this.http.put<void>(`${this.apiUrl}/active`, dto);
    }
}