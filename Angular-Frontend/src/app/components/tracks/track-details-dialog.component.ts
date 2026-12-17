import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Track } from '../../models/track.models';

export interface TrackDetailsDialogData {
  track: Track;
  genreName: string;
  albumName: string;
}

@Component({
  selector: 'app-track-details-dialog',
  standalone: true,
  imports: [MatDialogModule, MatButtonModule, MatIconModule],
  templateUrl: './track-details-dialog.component copy.html',
  styleUrls: ['./track-details-dialog.component copy 2.css']
})
export class TrackDetailsDialogComponent {
  constructor(@Inject(MAT_DIALOG_DATA) public readonly data: TrackDetailsDialogData) {}
}