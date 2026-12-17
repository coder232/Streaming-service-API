import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { PlaylistsService } from '../../services/playlists/playlists.service';
import { TracksService } from '../../services/tracks/tracks.service';
import { AuthService } from '../../services/auth/auth.service';
import { PlaylistDetails } from '../../models/playlist.models';
import { Track } from '../../models/track.models';

@Component({
  selector: 'app-playlist-details',
  standalone: true,
  imports: [
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatFormFieldModule,
    MatSelectModule,
    MatSnackBarModule
  ],
  templateUrl: './playlist-details.component.html',
  styleUrls: ['./playlist-details.component.css']
})
export class PlaylistDetailsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly playlistsService = inject(PlaylistsService);
  private readonly tracksService = inject(TracksService);
  private readonly snackBar = inject(MatSnackBar);
  readonly auth = inject(AuthService);

  readonly playlist = signal<PlaylistDetails | null>(null);
  readonly allTracks = signal<Track[]>([]);
  readonly selectedTrackId = new FormControl<number | null>(null, Validators.required);
  readonly displayedColumns = ['id', 'name', 'duration', 'releaseDate', 'actions'];

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.loadDetails(id);
    }
    this.tracksService.getAll().subscribe({ next: (t) => this.allTracks.set(t) });
  }

  loadDetails(id: number): void {
    this.playlistsService.getById(id).subscribe({
      next: (data) => this.playlist.set(data),
      error: () => this.snackBar.open('Плейлист не найден', 'OK', { duration: 3000 })
    });
  }

  addTrack(): void {
    const current = this.playlist();
    const trackId = this.selectedTrackId.value;
    if (!current || !trackId) return;

    this.playlistsService.addTrack(current.id, trackId).subscribe({
      next: () => {
        this.snackBar.open('Трек добавлен в плейлист', 'OK', { duration: 2500 });
        this.selectedTrackId.reset();
        this.loadDetails(current.id);
      },
      error: (err) => {
        const msg = typeof err?.error === 'string' ? err.error : 'Не удалось добавить трек';
        this.snackBar.open(msg, 'OK', { duration: 3500 });
      }
    });
  }

  removeTrack(trackId: number): void {
    const current = this.playlist();
    if (!current) return;

    this.playlistsService.removeTrack(current.id, trackId).subscribe({
      next: () => {
        this.snackBar.open('Трек удалён из плейлиста', 'OK', { duration: 2500 });
        this.loadDetails(current.id);
      },
      error: () => this.snackBar.open('Ошибка удаления трека', 'OK', { duration: 3000 })
    });
  }
}
