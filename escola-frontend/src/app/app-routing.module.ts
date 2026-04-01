import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./modules/auth/auth.module').then(m => m.AuthModule)
  },
  {
    path: 'alunos',
    loadChildren: () =>
      import('./modules/alunos/alunos.module').then(m => m.AlunosModule),
    canActivate: [AuthGuard]
  },
  { path: '', redirectTo: '/alunos', pathMatch: 'full' },
  { path: '**', redirectTo: '/alunos' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
