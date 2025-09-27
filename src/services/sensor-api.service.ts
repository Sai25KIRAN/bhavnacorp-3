import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Sensor {
  id: string;
  name: string;
  location: string;
}

export interface SensorData {
  sensorId: string;
  timestampUtc: string;
  temperatureC: number;
}

@Injectable({ providedIn: 'root' })
export class SensorApiService {
  private base = 'https://localhost:7086/api/sensors';

  constructor(private http: HttpClient) {}

  getSensors(): Observable<Sensor[]> {
    return this.http.get<Sensor[]>(this.base);
  }

  getLatest(sensorId: string) {
    return this.http.get<SensorData>(`${this.base}/${sensorId}/latest`);
  }

  // from and to should be ISO strings (UTC)
  getAverage(sensorId: string, fromIso: string, toIso: string) {
    const params = new HttpParams().set('from', fromIso).set('to', toIso);
    return this.http.get<any>(`${this.base}/${sensorId}/average`, { params });
  }

  getReadings(sensorId: string) {
    return this.http.get<SensorData[]>(`${this.base}/${sensorId}/readings`, {}); // optional if you want all samples (not implemented in backend)
  }
}
