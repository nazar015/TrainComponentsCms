import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { env } from '../constants/env';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ItemService {
  constructor(private http: HttpClient) { }

  getAll(page: number, size: number, ruleId: number) : Observable<Item[]> {
    const items = this.http.get<Item[]>(`${env.baseUrl}/api/components?$page=${page}&size=${size}&ruleId=${ruleId}`);
    return items;
  }

  get(id: number): Observable<Item> {
    const item = this.http.get<Item>(`${env.baseUrl}/api/components/${id}`);
    return item;
  }
}
