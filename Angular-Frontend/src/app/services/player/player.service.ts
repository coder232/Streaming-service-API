import { Injectable, signal } from '@angular/core';
import { Track } from '../../models/track.models';

@Injectable({ providedIn: 'root' })
export class PlayerService {
  readonly currentTrack = signal<Track | null>(null);
  readonly isPlaying = signal(false);

  playTrack(track: Track): void {
    this.currentTrack.set(track);
    this.isPlaying.set(true);
  }

  togglePlay(): void {
    this.isPlaying.update((v) => !v);
  }

  stopPlayback(): void {
    this.isPlaying.set(false);
    this.currentTrack.set(null);
  }
}
