import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { GetTimeDTO, SetTimeRequest } from "../models/time.model";
import { environment } from "../../../../environments/environment";

@Injectable({
    providedIn: 'root'
})
export class TimeService {
    private apiUrl = `${environment.apiUrl}/time`;
    http = inject(HttpClient);

    getTime(): Observable<GetTimeDTO> {
        return this.http.get<GetTimeDTO>(this.apiUrl);
    }

    setTime(time: SetTimeRequest): Observable<void> {
        return this.http.put<void>(this.apiUrl, time);
    }
}