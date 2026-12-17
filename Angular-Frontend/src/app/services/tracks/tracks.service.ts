import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Track, TrackInput } from '../../models/track.models';

@Injectable({ providedIn: 'root' })
export class TracksService {
  constructor(private readonly http: HttpClient) {}

  getAll(genreId?: number | null, search?: string | null): Observable<Track[]> {
    let params = new HttpParams();
    if (genreId !== undefined && genreId !== null) {
      params = params.set('genreId', genreId.toString());
    }
    if (search && search.trim()) {
      params = params.set('search', search.trim());
    }
    return this.http.get<Track[]>('/api/tracks', { params });
  }

  getById(id: number): Observable<Track> {
    return this.http.get<Track>(`/api/tracks/${id}`);
  }

  create(payload: TrackInput): Observable<Track> {
    return this.http.post<Track>('/api/tracks', payload);
  }

  update(id: number, payload: TrackInput): Observable<void> {
    return this.http.put<void>(`/api/tracks/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`/api/tracks/${id}`);
  }
}
