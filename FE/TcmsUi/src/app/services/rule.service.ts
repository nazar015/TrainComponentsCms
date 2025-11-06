import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { env } from '../constants/env';

@Injectable({
  providedIn: 'root',
})
export class RuleService {
  constructor(private http: HttpClient) { }

  getAll(page: number, size: number, search: string | null) : Observable<Rule[]> {
    const rules = this.http.get<Rule[]>(`${env.baseUrl}/api/rules?$page=${page}&size=${size}&search=${search}`);
    return rules;
  }

  get(id: number): Observable<Rule> {
    const rule = this.http.get<Rule>(`${env.baseUrl}/api/rules/${id}`);
    return rule;
  }
}
