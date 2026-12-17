import { Component, OnInit, ViewChild, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TracksService } from '../../services/tracks/tracks.service';
import { LookupsService } from '../../services/lookups/lookups.service';
import { AuthService } from '../../services/auth/auth.service';
import { PlayerService } from '../../services/player/player.service';
import { Track, TrackInput } from '../../models/track.models';
import { AlbumLookup, GenreLookup, MusicianLookup } from '../../models/lookup.models';
import { TrackFormDialogComponent } from './track-form-dialog.component';
import { TrackDetailsDialogComponent } from './track-details-dialog.component';

@Component({
  selector: 'app-tracks',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatTableModule,
    MatSortModule,
    MatButtonToggleModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatDialogModule,
    MatSnackBarModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './tracks.component.html',
  styleUrls: ['./tracks.component.css']
})
export class TracksComponent implements OnInit {
  private readonly tracksService = inject(TracksService);
  private readonly lookups = inject(LookupsService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  readonly auth = inject(AuthService);
  readonly player = inject(PlayerService);

  readonly displayedColumns = ['name', 'genreId', 'actions'];
  readonly dataSource = new MatTableDataSource<Track>([]);
  readonly tracks = signal<Track[]>([]);
  readonly genres = signal<GenreLookup[]>([]);
  readonly albums = signal<AlbumLookup[]>([]);
  readonly musicians = signal<MusicianLookup[]>([]);
  readonly viewMode = signal<'table' | 'cards'>('table');
  readonly loading = signal(false);

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly genreFilterControl = new FormControl<number | null>(null);

  @ViewChild(MatSort)
  set matSort(sort: MatSort | undefined) {
    if (sort) {
      this.dataSource.sort = sort;
    }
  }

  ngOnInit(): void {
    this.loadLookups();
    this.loadTracks();

    this.searchControl.valueChanges
      .pipe(debounceTime(300), distinctUntilChanged())
      .subscribe(() => this.loadTracks());

    this.genreFilterControl.valueChanges.subscribe(() => this.loadTracks());
  }

  loadLookups(): void {
    this.lookups.getGenres().subscribe({ next: (g) => this.genres.set(g) });
    this.lookups.getAlbums().subscribe({ next: (a) => this.albums.set(a) });
    this.lookups.getMusicians().subscribe({ next: (m) => this.musicians.set(m) });
  }

  loadTracks(): void {
    this.loading.set(true);
    this.tracksService.getAll(this.genreFilterControl.value, this.searchControl.value).subscribe({
      next: (items) => {
        this.tracks.set(items);
        this.dataSource.data = items;
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.snackBar.open('Не удалось загрузить треки. Проверьте запуск сервера.', 'OK', { duration: 4000 });
      }
    });
  }

  resetFilters(): void {
    this.searchControl.setValue('');
    this.genreFilterControl.setValue(null);
  }

  getGenreName(genreId: number): string {
    return this.genres().find((g) => g.id === genreId)?.name ?? `Жанр #${genreId}`;
  }

  getAlbumName(albumId: number): string {
    return this.albums().find((a) => a.id === albumId)?.name ?? `Альбом #${albumId}`;
  }

  openDetailsDialog(track: Track): void {
    this.dialog.open(TrackDetailsDialogComponent, {
      backdropClass: 'admin-dialog-backdrop',
      panelClass: 'admin-dialog-panel',
      data: {
        track,
        genreName: this.getGenreName(track.genreId),
        albumName: this.getAlbumName(track.albumId)
      }
    });
  }

  playTrack(track: Track): void {
    this.player.playTrack(track);
  }

  openCreateDialog(): void {
    const ref = this.dialog.open(TrackFormDialogComponent, {
      backdropClass: 'admin-dialog-backdrop',
      panelClass: 'admin-dialog-panel',
      data: {
        genres: this.genres(),
        albums: this.albums(),
        musicians: this.musicians()
      }
    });

    ref.afterClosed().subscribe((result?: TrackInput) => {
      if (!result) return;
      this.tracksService.create(result).subscribe({
        next: () => {
          this.snackBar.open('Трек успешно добавлен', 'OK', { duration: 3000 });
          this.loadTracks();
        },
        error: (err) => {
          const msg = typeof err?.error === 'string' ? err.error : 'Ошибка при создании трека';
          this.snackBar.open(msg, 'OK', { duration: 4000 });
        }
      });
    });
  }

  openEditDialog(track: Track, event?: Event): void {
    event?.stopPropagation();
    const ref = this.dialog.open(TrackFormDialogComponent, {
      backdropClass: 'admin-dialog-backdrop',
      panelClass: 'admin-dialog-panel',
      data: {
        track,
        genres: this.genres(),
        albums: this.albums(),
        musicians: this.musicians()
      }
    });

    ref.afterClosed().subscribe((result?: TrackInput) => {
      if (!result) return;
      this.tracksService.update(track.id, result).subscribe({
        next: () => {
          this.snackBar.open('Трек обновлён', 'OK', { duration: 3000 });
          this.loadTracks();
        },
        error: (err) => {
          const msg = typeof err?.error === 'string' ? err.error : 'Ошибка при обновлении трека';
          this.snackBar.open(msg, 'OK', { duration: 4000 });
        }
      });
    });
  }

  deleteTrack(track: Track, event?: Event): void {
    event?.stopPropagation();
    if (!confirm(`Удалить трек «${track.name}»?`)) return;
    this.tracksService.delete(track.id).subscribe({
      next: () => {
        this.snackBar.open('Трек удалён', 'OK', { duration: 3000 });
        this.loadTracks();
      },
      error: () => this.snackBar.open('Ошибка при удалении трека', 'OK', { duration: 4000 })
    });
  }
}