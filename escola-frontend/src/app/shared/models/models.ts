export interface Aluno {
  id: number;
  nome: string;
  email: string;
  cpf: string;
  dataNascimento: string;
  telefone: string;
  dataCriacao: string;
}

export interface AlunoForm {
  nome: string;
  email: string;
  cpf: string;
  dataNascimento: string;
  telefone: string;
}

export interface AuthResponse {
  token: string;
  nome: string;
  email: string;
}

export interface LoginForm {
  email: string;
  senha: string;
}

export interface RegisterForm {
  nome: string;
  email: string;
  senha: string;
}
