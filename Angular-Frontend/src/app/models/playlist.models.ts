import { Track } from './track.models';

export interface Playlist {
  id: number;
  name: string;
  owner: string;
  tracksNumber: number;
  totalDuration: string;
}

export interface PlaylistDetails {
  id: number;
  name: string;
  owner: string;
  totalDuration: string;
  tracks: Track[];
}

export interface PlaylistInput {
  name: string;
  username?: string;
}
