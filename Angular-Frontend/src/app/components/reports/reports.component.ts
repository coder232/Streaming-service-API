import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ReportsService } from '../../services/reports/reports.service';
import {
  GenreStat,
  PlaylistSummary,
  TopMusician,
  TrackDetails,
  UserSubscription
} from '../../models/report.models';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatTabsModule,
    MatTableModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatSnackBarModule
  ],
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.css']
})
export class ReportsComponent implements OnInit {
  private readonly reportsService = inject(ReportsService);
  private readonly snackBar = inject(MatSnackBar);

  readonly playlistsSummary = signal<PlaylistSummary[]>([]);
  readonly tracksDetails = signal<TrackDetails[]>([]);
  readonly topMusicians = signal<TopMusician[]>([]);
  readonly usersSubscriptions = signal<UserSubscription[]>([]);
  readonly genreStats = signal<GenreStat[]>([]);

  readonly minTracksControl = new FormControl(0, { nonNullable: true });
  readonly genreControl = new FormControl('', { nonNullable: true });
  readonly minSecondsControl = new FormControl(0, { nonNullable: true });
  readonly countControl = new FormControl(5, { nonNullable: true });
  readonly withoutAdsControl = new FormControl<boolean | null>(null);

  readonly playlistCols = ['playlist', 'owner', 'subscription', 'tracksCount', 'totalDuration'];
  readonly trackCols = ['track', 'duration', 'genre', 'album', 'artists'];
  readonly musicianCols = ['name', 'monthlyListeners', 'isPopular', 'tracksCount', 'bands'];
  readonly userCols = ['username', 'email', 'role', 'subscription', 'monthlyCost', 'playlistsCount'];
  readonly genreCols = ['genre', 'tracksCount', 'totalDuration'];

  ngOnInit(): void {
    this.loadAllReports();
  }

  loadAllReports(): void {
    this.loadPlaylistsSummary();
    this.loadTracksDetails();
    this.loadTopMusicians();
    this.loadUsersSubscriptions();
    this.loadGenreStats();
  }

  loadPlaylistsSummary(): void {
    this.reportsService.getPlaylistsSummary(this.minTracksControl.value || 0).subscribe({
      next: (d) => this.playlistsSummary.set(d),
      error: () => this.showError()
    });
  }

  loadTracksDetails(): void {
    this.reportsService
      .getTracksDetails(this.genreControl.value, this.minSecondsControl.value || 0)
      .subscribe({
        next: (d) => this.tracksDetails.set(d),
        error: () => this.showError()
      });
  }

  loadTopMusicians(): void {
    this.reportsService.getTopMusicians(this.countControl.value || 5).subscribe({
      next: (d) => this.topMusicians.set(d),
      error: () => this.showError()
    });
  }

  loadUsersSubscriptions(): void {
    this.reportsService.getUsersSubscriptions(this.withoutAdsControl.value).subscribe({
      next: (d) => this.usersSubscriptions.set(d),
      error: () => this.showError()
    });
  }

  loadGenreStats(): void {
    this.reportsService.getGenreStats().subscribe({
      next: (d) => this.genreStats.set(d),
      error: () => this.showError()
    });
  }

  private showError(): void {
    this.snackBar.open('Ошибка загрузки отчёта. Проверьте авторизацию.', 'OK', { duration: 3500 });
  }
}
