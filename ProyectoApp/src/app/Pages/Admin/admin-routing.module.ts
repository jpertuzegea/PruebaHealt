import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainAdminComponent } from './main-admin.component';
import { AuthenticationGuard } from '../../Guards/authentication.guard'; 
import { PacientesComponent  } from './pacientes/pacientes.component';



const routes: Routes = [
  {
    path: 'Admin', component: MainAdminComponent, canActivate: [AuthenticationGuard],

    children: [
      { path: 'Pacientes', component: PacientesComponent, canActivate: [AuthenticationGuard] },
    ]
  },

  //{ path: '**', redirectTo: 'Securit/home' },  

];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})

export class AdminRoutingModule { }
