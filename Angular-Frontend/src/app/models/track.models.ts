export interface Track {
  id: number;
  name: string;
  duration: string;
  durationSeconds: number;
  releaseDate: string | null;
  genreId: number;
  albumId: number;
  artists?: string[];
}

export interface TrackInput {
  name: string;
  durationSeconds: number;
  releaseDate?: string | null;
  genreId: number;
  albumId: number;
  musicianIds?: number[];
}
