import { Component, OnInit, ViewChild, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PlaylistsService } from '../../services/playlists/playlists.service';
import { AuthService } from '../../services/auth/auth.service';
import { Playlist, PlaylistInput } from '../../models/playlist.models';
import { PlaylistFormDialogComponent } from './playlist-form-dialog.component';

@Component({
  selector: 'app-playlists',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink,
    MatTableModule,
    MatSortModule,
    MatButtonToggleModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatDialogModule,
    MatSnackBarModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './playlists.component.html',
  styleUrls: ['./playlists.component.css']
})
export class PlaylistsComponent implements OnInit {
  private readonly playlistsService = inject(PlaylistsService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  readonly auth = inject(AuthService);

  readonly displayedColumns = ['id', 'name', 'owner', 'tracksNumber', 'totalDuration', 'actions'];
  readonly dataSource = new MatTableDataSource<Playlist>([]);
  readonly playlists = signal<Playlist[]>([]);
  readonly viewMode = signal<'table' | 'cards'>('table');
  readonly loading = signal(false);

  readonly ownerFilter = new FormControl('', { nonNullable: true });

  @ViewChild(MatSort)
  set matSort(sort: MatSort | undefined) {
    if (sort) {
      this.dataSource.sort = sort;
    }
  }

  ngOnInit(): void {
    this.loadPlaylists();
    this.ownerFilter.valueChanges
      .pipe(debounceTime(300), distinctUntilChanged())
      .subscribe(() => this.loadPlaylists());
  }

  loadPlaylists(): void {
    this.loading.set(true);
    this.playlistsService.getAll(this.ownerFilter.value).subscribe({
      next: (items) => {
        this.playlists.set(items);
        this.dataSource.data = items;
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.snackBar.open('Не удалось загрузить плейлисты', 'OK', { duration: 4000 });
      }
    });
  }

  openCreateDialog(): void {
    const ref = this.dialog.open(PlaylistFormDialogComponent, {
      backdropClass: 'admin-dialog-backdrop',
      panelClass: 'admin-dialog-panel',
      data: {}
    });
    ref.afterClosed().subscribe((result?: PlaylistInput) => {
      if (!result) return;
      this.playlistsService.create(result).subscribe({
        next: () => {
          this.snackBar.open('Плейлист создан', 'OK', { duration: 3000 });
          this.loadPlaylists();
        },
        error: (err) => {
          const msg = typeof err?.error === 'string' ? err.error : 'Ошибка создания плейлиста';
          this.snackBar.open(msg, 'OK', { duration: 4000 });
        }
      });
    });
  }

  openRenameDialog(playlist: Playlist): void {
    const ref = this.dialog.open(PlaylistFormDialogComponent, {
      backdropClass: 'admin-dialog-backdrop',
      panelClass: 'admin-dialog-panel',
      data: { playlist }
    });
    ref.afterClosed().subscribe((result?: PlaylistInput) => {
      if (!result) return;
      this.playlistsService.rename(playlist.id, { name: result.name }).subscribe({
        next: () => {
          this.snackBar.open('Плейлист переименован', 'OK', { duration: 3000 });
          this.loadPlaylists();
        },
        error: (err) => {
          const msg = typeof err?.error === 'string' ? err.error : 'Ошибка переименования';
          this.snackBar.open(msg, 'OK', { duration: 4000 });
        }
      });
    });
  }

  deletePlaylist(playlist: Playlist): void {
    if (!confirm(`Удалить плейлист «${playlist.name}»?`)) return;
    this.playlistsService.delete(playlist.id).subscribe({
      next: () => {
        this.snackBar.open('Плейлист удалён', 'OK', { duration: 3000 });
        this.loadPlaylists();
      },
      error: () => this.snackBar.open('Ошибка удаления плейлиста', 'OK', { duration: 4000 })
    });
  }
}
