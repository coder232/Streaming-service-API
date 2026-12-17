export interface GenreLookup {
  id: number;
  name: string;
}

export interface AlbumLookup {
  id: number;
  name: string;
  releaseDate: string | null;
}

export interface MusicianLookup {
  id: number;
  name: string;
  monthlyListeners: number;
}

export interface SubscriptionLookup {
  id: number;
  benefits: string;
  cost: number;
  durationMonths: number;
  hasAds: boolean;
}
