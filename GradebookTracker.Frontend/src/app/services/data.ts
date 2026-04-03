import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class DataService {
  subjects = [
    { id: 1, name: 'Mathematics' },
    { id: 2, name: 'Science' },
    { id: 3, name: 'History' },
    { id: 4, name: 'English Literature' }
  ];

  students = [
    { id: 1, name: 'Student 1' },
    { id: 2, name: 'Student 2' }
  ];

  getSubjects() { return this.subjects; }
  getStudents() { return this.students; }
}
