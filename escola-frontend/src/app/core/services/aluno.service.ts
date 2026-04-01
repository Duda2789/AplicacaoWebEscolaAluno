import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Aluno, AlunoForm } from '../../shared/models/models';

@Injectable({ providedIn: 'root' })
export class AlunoService {
  private readonly url = `${environment.apiUrl}/alunos`;

  constructor(private http: HttpClient) {}

  listar(): Observable<Aluno[]> {
    return this.http.get<Aluno[]>(this.url);
  }

  obterPorId(id: number): Observable<Aluno> {
    return this.http.get<Aluno>(`${this.url}/${id}`);
  }

  criar(form: AlunoForm): Observable<Aluno> {
    return this.http.post<Aluno>(this.url, form);
  }

  atualizar(id: number, form: AlunoForm): Observable<Aluno> {
    return this.http.put<Aluno>(`${this.url}/${id}`, form);
  }

  deletar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
