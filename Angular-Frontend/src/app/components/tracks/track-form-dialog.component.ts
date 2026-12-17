import { Component, Inject, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { Track, TrackInput } from '../../models/track.models';
import { AlbumLookup, GenreLookup, MusicianLookup } from '../../models/lookup.models';

export interface TrackDialogData {
  track?: Track;
  genres: GenreLookup[];
  albums: AlbumLookup[];
  musicians: MusicianLookup[];
}

@Component({
  selector: 'app-track-form-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule
  ],
  templateUrl: './track-form-dialog.component.html',
  styleUrls: ['./track-form-dialog.component.css']
})
export class TrackFormDialogComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly dialogRef = inject(MatDialogRef<TrackFormDialogComponent>);

  readonly isEdit = signal(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    durationSeconds: [180, [Validators.required, Validators.min(1), Validators.max(86399)]],
    releaseDate: [''],
    genreId: [0, [Validators.required, Validators.min(1)]],
    albumId: [0, [Validators.required, Validators.min(1)]],
    musicianIds: [[] as number[]]
  });

  constructor(@Inject(MAT_DIALOG_DATA) public readonly data: TrackDialogData) {}

  ngOnInit(): void {
    if (this.data.track) {
      this.isEdit.set(true);
      this.form.patchValue({
        name: this.data.track.name,
        durationSeconds: this.data.track.durationSeconds,
        releaseDate: this.data.track.releaseDate ?? '',
        genreId: this.data.track.genreId,
        albumId: this.data.track.albumId
      });
    } else {
      this.form.patchValue({
        genreId: this.data.genres[0]?.id ?? 1,
        albumId: this.data.albums[0]?.id ?? 1
      });
    }
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const payload: TrackInput = {
      name: raw.name.trim(),
      durationSeconds: Number(raw.durationSeconds),
      releaseDate: raw.releaseDate ? raw.releaseDate : null,
      genreId: Number(raw.genreId),
      albumId: Number(raw.albumId),
      musicianIds: raw.musicianIds.length > 0 ? raw.musicianIds : undefined
    };

    this.dialogRef.close(payload);
  }
}
