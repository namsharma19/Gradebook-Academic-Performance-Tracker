import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AuditLogItem {
  id: number;
  eventType: string;
  referenceType: string;
  referenceId?: number;
  originalValue?: string;
  newValue?: string;
  timestamp: string;
  actorId: number;
}

export interface AuditLogResponse {
  totalCount: number;
  page: number;
  pageSize: number;
  data: AuditLogItem[];
}

export interface AuditSummary {
  total: number;
  last7Days: number;
  byType: { eventType: string; count: number }[];
}

@Injectable({
  providedIn: 'root'
})
export class AuditService {
  private http = inject(HttpClient);
  private apiUrl = '/api/Audit';

  getLogs(
    eventType?: string,
    referenceType?: string,
    refId?: number,
    start?: string,
    end?: string,
    studentId?: number,
    subjectId?: number,
    page = 1,
    pageSize = 50
  ): Observable<AuditLogResponse> {
    let params = new HttpParams();
    if (eventType) params = params.set('eventType', eventType);
    if (referenceType) params = params.set('referenceType', referenceType);
    if (refId) params = params.set('referenceId', refId.toString());
    if (start) params = params.set('startDate', start);
    if (end) params = params.set('endDate', end);
    if (studentId) params = params.set('studentId', studentId.toString());
    if (subjectId) params = params.set('subjectId', subjectId.toString());
    params = params.set('page', page.toString());
    params = params.set('pageSize', pageSize.toString());

    return this.http.get<AuditLogResponse>(`${this.apiUrl}/logs`, { params });
  }

  getSummary(): Observable<AuditSummary> {
    return this.http.get<AuditSummary>(`${this.apiUrl}/summary`);
  }
}
