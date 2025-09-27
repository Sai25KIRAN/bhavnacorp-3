import { Component, OnInit } from '@angular/core';
import { SensorApiService, Sensor } from '../../services/sensor-api.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-sensor-list',
  templateUrl: './sensor-list.component.html'
})
export class SensorListComponent implements OnInit {
  sensors: Sensor[] = [];
  loading = false;
  error?: string;

  constructor(private api: SensorApiService, private router: Router) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.loading = true;
    this.error = undefined;
    this.api.getSensors().subscribe({
      next: s => { this.sensors = s; this.loading = false; },
      error: err => { this.error = 'Failed to load sensors'; this.loading = false; console.error(err); }
    });
  }

  open(sensor: Sensor) {
    this.router.navigate(['/sensor', sensor.id]);
  }
}
