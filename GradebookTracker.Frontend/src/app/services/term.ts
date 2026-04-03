import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface AcademicTerm {
  id: number;
  name: string;
  startDate: string;
  endDate: string;
  isActive: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class TermService {
  private http = inject(HttpClient);
  private apiUrl = 'api/term';

  getTerms(): Observable<AcademicTerm[]> {
    return this.http.get<AcademicTerm[]>(this.apiUrl);
  }

  createTerm(term: Partial<AcademicTerm>): Observable<AcademicTerm> {
    return this.http.post<AcademicTerm>(this.apiUrl, term);
  }

  updateTerm(id: number, term: AcademicTerm): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, term);
  }

  deleteTerm(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
