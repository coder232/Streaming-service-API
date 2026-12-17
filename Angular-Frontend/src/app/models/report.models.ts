export interface PlaylistSummary {
  id: number;
  playlist: string;
  owner: string;
  ownerEmail: string;
  subscription: string;
  tracksCount: number;
  totalDuration: string;
}

export interface TrackDetails {
  id: number;
  track: string;
  duration: string;
  genre: string;
  album: string | null;
  artists: string[];
}

export interface TopMusician {
  id: number;
  name: string;
  monthlyListeners: number;
  isPopular: boolean;
  tracksCount: number;
  bands: string[];
}

export interface UserSubscription {
  username: string;
  email: string;
  role: string;
  subscription: string;
  hasAds: boolean;
  monthlyCost: number;
  playlistsCount: number;
  canCreatePlaylist: boolean;
}

export interface GenreStat {
  genre: string;
  tracksCount: number;
  totalDuration: string;
}
