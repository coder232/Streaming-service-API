import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  GenreStat,
  PlaylistSummary,
  TopMusician,
  TrackDetails,
  UserSubscription
} from '../../models/report.models';

@Injectable({ providedIn: 'root' })
export class ReportsService {
  constructor(private readonly http: HttpClient) {}

  getPlaylistsSummary(minTracks = 0): Observable<PlaylistSummary[]> {
    const params = new HttpParams().set('minTracks', minTracks.toString());
    return this.http.get<PlaylistSummary[]>('/api/reports/playlists-summary', { params });
  }

  getTracksDetails(genre?: string | null, minSeconds = 0): Observable<TrackDetails[]> {
    let params = new HttpParams().set('minSeconds', minSeconds.toString());
    if (genre && genre.trim()) {
      params = params.set('genre', genre.trim());
    }
    return this.http.get<TrackDetails[]>('/api/reports/tracks-details', { params });
  }

  getTopMusicians(count = 5): Observable<TopMusician[]> {
    const params = new HttpParams().set('count', count.toString());
    return this.http.get<TopMusician[]>('/api/reports/top-musicians', { params });
  }

  getUsersSubscriptions(withoutAds?: boolean | null): Observable<UserSubscription[]> {
    let params = new HttpParams();
    if (withoutAds !== undefined && withoutAds !== null) {
      params = params.set('withoutAds', String(withoutAds));
    }
    return this.http.get<UserSubscription[]>('/api/reports/users-subscriptions', { params });
  }

  getGenreStats(): Observable<GenreStat[]> {
    return this.http.get<GenreStat[]>('/api/reports/genre-stats');
  }
}
