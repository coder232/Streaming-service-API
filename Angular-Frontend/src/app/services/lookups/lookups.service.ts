import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  AlbumLookup,
  GenreLookup,
  MusicianLookup,
  SubscriptionLookup
} from '../../models/lookup.models';

@Injectable({ providedIn: 'root' })
export class LookupsService {
  constructor(private readonly http: HttpClient) {}

  getGenres(): Observable<GenreLookup[]> {
    return this.http.get<GenreLookup[]>('/api/lookups/genres');
  }

  getAlbums(): Observable<AlbumLookup[]> {
    return this.http.get<AlbumLookup[]>('/api/lookups/albums');
  }

  getMusicians(): Observable<MusicianLookup[]> {
    return this.http.get<MusicianLookup[]>('/api/lookups/musicians');
  }

  getSubscriptions(): Observable<SubscriptionLookup[]> {
    return this.http.get<SubscriptionLookup[]>('/api/lookups/subscriptions');
  }
}
