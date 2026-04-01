import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../../shared/shared.module';
import { AlunosListaComponent } from './lista/alunos-lista.component';
import { AlunoFormularioComponent } from './formulario/aluno-formulario.component';

const routes: Routes = [
  { path: '', component: AlunosListaComponent },
  { path: 'novo', component: AlunoFormularioComponent },
  { path: 'editar/:id', component: AlunoFormularioComponent }
];

@NgModule({
  declarations: [AlunosListaComponent, AlunoFormularioComponent],
  imports: [SharedModule, RouterModule.forChild(routes)]
})
export class AlunosModule {}
