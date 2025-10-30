import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { GetTimeDTO, SetTimeRequest } from "../models/time.model";

@Injectable({
    providedIn: 'root'
})
export class TimeService {
    private apiUrl = "http://localhost:5154/time";
    http = inject(HttpClient);

    getTime(): Observable<GetTimeDTO> {
        return this.http.get<GetTimeDTO>(this.apiUrl);
    }

    setTime(time: SetTimeRequest): Observable<void> {
        return this.http.put<void>(this.apiUrl, time);
    }
}