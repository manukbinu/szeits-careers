import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Skill } from './skill.model';

const BASE_URL = '/api/v1/skills';

@Injectable({ providedIn: 'root' })
export class SkillsService {
  private readonly http = inject(HttpClient);

  search(term?: string): Observable<Skill[]> {
    return this.http.get<Skill[]>(BASE_URL, { params: term ? { term } : {} });
  }

  create(name: string, category: string | null = null): Observable<Skill> {
    return this.http.post<Skill>(BASE_URL, { name, category });
  }
}
