import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AlunoService } from '../../../core/services/aluno.service';

@Component({
  selector: 'app-aluno-formulario',
  templateUrl: './aluno-formulario.component.html',
  styleUrls: ['./aluno-formulario.component.css']
})
export class AlunoFormularioComponent implements OnInit {
  form: FormGroup;
  editando = false;
  id: number | null = null;
  carregando = false;
  salvando = false;
  erro = '';

  constructor(
    private fb: FormBuilder,
    private alunoService: AlunoService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.form = this.fb.group({
      nome: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]],
      cpf: ['', [Validators.required, Validators.pattern(/^\d{3}\.\d{3}\.\d{3}-\d{2}$/)]],
      dataNascimento: ['', Validators.required],
      telefone: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.editando = true;
      this.id = +idParam;
      this.carregarAluno(this.id);
    }
  }

  get nome() { return this.form.get('nome')!; }
  get email() { return this.form.get('email')!; }
  get cpf() { return this.form.get('cpf')!; }
  get dataNascimento() { return this.form.get('dataNascimento')!; }
  get telefone() { return this.form.get('telefone')!; }

  carregarAluno(id: number): void {
    this.carregando = true;
    this.alunoService.obterPorId(id).subscribe({
      next: (aluno) => {
        const data = aluno.dataNascimento.split('T')[0];
        this.form.patchValue({ ...aluno, dataNascimento: data });
        this.carregando = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar aluno.';
        this.carregando = false;
      }
    });
  }

  salvar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.salvando = true;
    this.erro = '';

    const operacao = this.editando && this.id !== null
      ? this.alunoService.atualizar(this.id, this.form.value)
      : this.alunoService.criar(this.form.value);

    operacao.subscribe({
      next: () => this.router.navigate(['/alunos']),
      error: (err) => {
        this.erro = err.error?.message || 'Erro ao salvar aluno.';
        this.salvando = false;
      }
    });
  }

  voltar(): void {
    this.router.navigate(['/alunos']);
  }
}
