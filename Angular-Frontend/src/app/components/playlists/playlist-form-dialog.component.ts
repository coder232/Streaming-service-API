import { Component, Inject, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { Playlist, PlaylistInput } from '../../models/playlist.models';
import { AuthService } from '../../services/auth/auth.service';

export interface PlaylistDialogData {
  playlist?: Playlist;
}

@Component({
  selector: 'app-playlist-form-dialog',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './playlist-form-dialog.component.html',
  styleUrls: ['./playlist-form-dialog.component.css']
})
export class PlaylistFormDialogComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly dialogRef = inject(MatDialogRef<PlaylistFormDialogComponent>);
  private readonly auth = inject(AuthService);

  readonly isEdit = signal(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    username: ['', [Validators.required]]
  });

  constructor(@Inject(MAT_DIALOG_DATA) public readonly data: PlaylistDialogData) {}

  ngOnInit(): void {
    if (this.data.playlist) {
      this.isEdit.set(true);
      this.form.patchValue({
        name: this.data.playlist.name,
        username: this.data.playlist.owner
      });
      this.form.controls.username.disable();
    } else {
      this.form.patchValue({
        username: this.auth.currentUser()?.username ?? 'demo'
      });
    }
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const payload: PlaylistInput = {
      name: raw.name.trim(),
      username: this.isEdit() ? undefined : raw.username.trim()
    };
    this.dialogRef.close(payload);
  }
}
