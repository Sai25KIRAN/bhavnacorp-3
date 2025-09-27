import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { SensorApiService } from '../../services/sensor-api.service';
import { FormBuilder, FormGroup } from '@angular/forms';

@Component({
  selector: 'app-sensor-detail',
  templateUrl: './sensor-detail.component.html'
})
export class SensorDetailComponent implements OnInit {
  sensorId!: string;
  latest: any;
  avgResult?: any;
  loadingLatest = false;
  loadingAvg = false;
  error?: string;
  rangeForm: FormGroup;

  constructor(
    private route: ActivatedRoute,
    private api: SensorApiService,
    fb: FormBuilder
  ) {
    this.rangeForm = fb.group({
      from: [''],
      to: ['']
    });
  }

  ngOnInit(): void {
    this.sensorId = this.route.snapshot.paramMap.get('id') || '';
    this.loadLatest();
  }

  loadLatest() {
    this.loadingLatest = true;
    this.api.getLatest(this.sensorId).subscribe({
      next: v => { this.latest = v; this.loadingLatest = false; },
      error: () => { this.error = 'Failed to load latest reading'; this.loadingLatest = false; }
    });
  }

  showAverage() {
    this.avgResult = undefined;
    const from = this.rangeForm.value.from;
    const to = this.rangeForm.value.to;
    if (!from || !to) { this.error = 'Both dates are required'; return; }
    // convert to ISO (UTC) if necessary - assume date inputs produce ISO local; convert to UTC
    const fromIso = new Date(from).toISOString();
    const toIso = new Date(to).toISOString();

    this.loadingAvg = true;
    this.api.getAverage(this.sensorId, fromIso, toIso).subscribe({
      next: r => { this.avgResult = r; this.loadingAvg = false; },
      error: err => { this.error = err?.error?.message || 'Failed to compute average'; this.loadingAvg = false; }
    });
  }
}
