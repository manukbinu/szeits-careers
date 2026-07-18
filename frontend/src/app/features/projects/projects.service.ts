import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProjectRequest, Project, ProjectListItem, UpdateProjectRequest } from './project.model';

const BASE_URL = '/api/v1/projects';

@Injectable({ providedIn: 'root' })
export class ProjectsService {
  private readonly http = inject(HttpClient);

  getAll(): Observable<ProjectListItem[]> {
    return this.http.get<ProjectListItem[]>(BASE_URL);
  }

  getById(id: number): Observable<Project> {
    return this.http.get<Project>(`${BASE_URL}/${id}`);
  }

  create(request: CreateProjectRequest): Observable<Project> {
    return this.http.post<Project>(BASE_URL, request);
  }

  update(id: number, request: UpdateProjectRequest): Observable<Project> {
    return this.http.put<Project>(`${BASE_URL}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/${id}`);
  }
}
