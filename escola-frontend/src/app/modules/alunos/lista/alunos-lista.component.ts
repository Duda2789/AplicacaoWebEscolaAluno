import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AlunoService } from '../../../core/services/aluno.service';
import { AuthService } from '../../../core/services/auth.service';
import { Aluno } from '../../../shared/models/models';

@Component({
  selector: 'app-alunos-lista',
  templateUrl: './alunos-lista.component.html',
  styleUrls: ['./alunos-lista.component.css']
})
export class AlunosListaComponent implements OnInit {
  alunos: Aluno[] = [];
  carregando = true;
  erro = '';
  sucesso = '';
  dialogVisivel = false;
  idParaDeletar: number | null = null;
  usuario = this.authService.getUsuario();

  constructor(
    private alunoService: AlunoService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando = true;
    this.alunoService.listar().subscribe({
      next: (data) => {
        this.alunos = data;
        this.carregando = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar alunos.';
        this.carregando = false;
      }
    });
  }

  novo(): void {
    this.router.navigate(['/alunos/novo']);
  }

  editar(id: number): void {
    this.router.navigate(['/alunos/editar', id]);
  }

  confirmarDelete(id: number): void {
    this.idParaDeletar = id;
    this.dialogVisivel = true;
  }

  deletar(): void {
    if (this.idParaDeletar === null) return;
    this.dialogVisivel = false;
    this.alunoService.deletar(this.idParaDeletar).subscribe({
      next: () => {
        this.sucesso = 'Aluno removido com sucesso.';
        this.idParaDeletar = null;
        this.carregar();
        setTimeout(() => this.sucesso = '', 3000);
      },
      error: () => {
        this.erro = 'Erro ao remover aluno.';
        this.idParaDeletar = null;
      }
    });
  }

  cancelarDelete(): void {
    this.dialogVisivel = false;
    this.idParaDeletar = null;
  }

  sair(): void {
    this.authService.logout();
  }

  formatarData(data: string): string {
    return new Date(data).toLocaleDateString('pt-BR');
  }
}
