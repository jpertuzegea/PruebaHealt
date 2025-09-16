import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { PacienteModel } from '../Models/PacienteModel';
import { ResultModel } from '../Models/ResultModel';

@Injectable({
  providedIn: 'root'
})
export class PacientesService {


  // Inyeccion de dependencias
  private http = inject(HttpClient);

  public GetAllPacientes(): Observable<ResultModel> {
    return this.http.get<ResultModel>(environment.BaseUrl + "api/Paciente/PacienteList");
  }

  public SavePaciente(Paciente: PacienteModel) {
    console.log(Paciente);
    return this.http.post(environment.BaseUrl + "api/Paciente/PacienteAdd", Paciente);
  }

  public GetPacienteByPacienteId(id: number) {
    return this.http.post(environment.BaseUrl + "api/Paciente/GetPacienteByPacienteId", id);
  }

  public UpdatePaciente(Paciente: PacienteModel) {
    return this.http.put(environment.BaseUrl + "api/Paciente/PacienteUpdt", Paciente);
  }

  public PacienteSelect(): Observable<ResultModel> {
    return this.http.get<ResultModel>(environment.BaseUrl + "api/Paciente/PacienteListSelect");
  }


}
