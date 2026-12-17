import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Playlist, PlaylistDetails, PlaylistInput } from '../../models/playlist.models';

@Injectable({ providedIn: 'root' })
export class PlaylistsService {
  constructor(private readonly http: HttpClient) {}

  getAll(username?: string | null): Observable<Playlist[]> {
    let params = new HttpParams();
    if (username && username.trim()) {
      params = params.set('username', username.trim());
    }
    return this.http.get<Playlist[]>('/api/playlists', { params });
  }

  getById(id: number): Observable<PlaylistDetails> {
    return this.http.get<PlaylistDetails>(`/api/playlists/${id}`);
  }

  create(payload: PlaylistInput): Observable<Playlist> {
    return this.http.post<Playlist>('/api/playlists', payload);
  }

  rename(id: number, payload: PlaylistInput): Observable<void> {
    return this.http.put<void>(`/api/playlists/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`/api/playlists/${id}`);
  }

  addTrack(playlistId: number, trackId: number): Observable<void> {
    return this.http.post<void>(`/api/playlists/${playlistId}/tracks/${trackId}`, {});
  }

  removeTrack(playlistId: number, trackId: number): Observable<void> {
    return this.http.delete<void>(`/api/playlists/${playlistId}/tracks/${trackId}`);
  }
}
