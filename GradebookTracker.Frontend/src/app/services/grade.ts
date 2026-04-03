import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface WeightingRequest {
  assessmentType: string;
  weightPercentage: number;
}

export interface GradeEntryRequest {
  studentId: number;
  subjectId: number;
  termId: number;
  assessmentType: string;
  score: number;
}

@Injectable({
  providedIn: 'root'
})
export class GradeService {
  private http = inject(HttpClient);
  private apiUrl = '/api/Grade';
  private authUrl = '/api/Auth';

  getStudents(): Observable<any[]> {
    return this.http.get<any[]>(`${this.authUrl}/students`);
  }

  getDashboard(): Observable<any> {
    return this.http.get(`${this.apiUrl}/dashboard`);
  }

  getWeightings(subjectId: number, termId?: number): Observable<any> {
    const url = termId ? `${this.apiUrl}/weightings/${subjectId}?termId=${termId}` : `${this.apiUrl}/weightings/${subjectId}`;
    return this.http.get<any>(url);
  }

  getEntries(subjectId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/entries/${subjectId}`);
  }

  setWeightings(subjectId: number, weightings: WeightingRequest[], termId?: number): Observable<any> {
    const url = termId ? `${this.apiUrl}/weightings/${subjectId}?termId=${termId}` : `${this.apiUrl}/weightings/${subjectId}`;
    return this.http.post(url, weightings);
  }

  createEntry(entry: GradeEntryRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/entry`, entry);
  }

  updateEntry(id: number, entry: GradeEntryRequest): Observable<any> {
    return this.http.put(`${this.apiUrl}/entry/${id}`, entry);
  }

  deleteEntry(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/entry/${id}`);
  }

  publishGrades(subjectId: number, entryIds?: number[]): Observable<any> {
    return this.http.post(`${this.apiUrl}/publish/${subjectId}`, entryIds || []);
  }

  updateThresholds(subjectId: number, thresholds: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/thresholds/${subjectId}`, thresholds);
  }

  getHistoryTerms(): Observable<any[]> {
    return this.http.get<any[]>('/api/GradeHistory/terms');
  }

  getHistoricalGrades(termId: number, subjectId?: number, studentName?: string): Observable<any[]> {
    let url = `/api/GradeHistory/query?termId=${termId}`;
    if (subjectId) url += `&subjectId=${subjectId}`;
    if (studentName) url += `&studentName=${encodeURIComponent(studentName)}`;
    return this.http.get<any[]>(url);
  }
}
