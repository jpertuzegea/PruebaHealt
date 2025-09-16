import { AfterViewInit, Component, OnDestroy, OnInit, ViewChild, inject } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { DataTableDirective } from 'angular-datatables';
import { ToastrService } from 'ngx-toastr';
import { Subject } from 'rxjs';
import { PacienteModel } from '../../../Models/PacienteModel';
import { ResultModel } from '../../../Models/ResultModel';
import { SelectListModel } from '../../../Models/SelectListModel';
import { AuthenticationService } from '../../../Services/authentication.service';
import { PacientesService } from '../../../Services/pacientes.service';

@Component({
  selector: 'app-pacientes',
  templateUrl: './pacientes.component.html',
  styleUrls: ['./pacientes.component.css']
})
export class PacientesComponent implements OnDestroy, OnInit, AfterViewInit {

  // Inyeccion de dependencias
  private authenticationService = inject(AuthenticationService);
  private formBuilder = inject(FormBuilder);
  private toast = inject(ToastrService);
  private pacienteService = inject(PacientesService);

  dtOptions: DataTables.Settings = {};
  dtTrigger: Subject<any> = new Subject<any>();
  @ViewChild(DataTableDirective, { static: false })
  dtElement: DataTableDirective | undefined;
  isDtInitialized: boolean = false;

  form!: FormGroup;
  List!: PacienteModel[];

  Registro: string = "Registro";
  Modificacion: string = "Modificacion";

  Action = this.Registro;

  showModal = false;
  ListStates!: SelectListModel[];
  TipoDocumento!: SelectListModel[];
  Permisions: any[] = [];



  ngOnInit(): void {
    this.ListStates = [
      { Value: 'Activo', Text: 'Activo' },
      { Value: 'Inactivo', Text: 'Inactivo' },
    ];

    this.TipoDocumento = [
      { Value: 'Cedula', Text: 'Cedula' },
      { Value: 'Pasaporte', Text: 'Pasaporte' },
      { Value: 'Cedula Extranjeria', Text: 'Cedula Extranjeria' },
    ];


    this.dtOptions = { // Configuracion DataTables
      pagingType: 'full_numbers',
      language: { url: 'https://cdn.datatables.net/plug-ins/1.13.4/i18n/es-ES.json', }, // esta linea es para idioma español,
      responsive: true,
      destroy: true
    };

    this.form = this.formBuilder.group(
      {
        PacienteId: '',
        TipoDocumento: '',
        NumeroDcumento: '',
        NombrePaciente: '',
        FechaNacimiento: '',
        Correo: '',
        Genero: '',
        Direccion: '',
        Telefono: '',
        FechaCreacion: '',
        Estado: '',
        UsuarioCrea: '',
        FechaModificacion: '',
        UsuarioModificacion: '',

      }
    );
    this.Permisions = this.authenticationService.GetUserPermisionsByToken();
    this.ListAllPacientes();
  }


  // DataTables
  ngOnDestroy(): void {
    this.dtTrigger.unsubscribe();
  }

  ngAfterViewInit(): void {
    this.dtTrigger.next(true);
  }


  ListAllPacientes() {
    this.pacienteService.GetAllPacientes().subscribe(

      ResultModel => {
        let Resu = ResultModel as ResultModel;

        if (!Resu.HasError) {

          let Array = Resu.Data as PacienteModel[]
          if (Resu.Data) {
            this.List = Array;

            if (this.isDtInitialized) {
              this.dtElement!.dtInstance.then((dtInstance: DataTables.Api) => {
                dtInstance.destroy();
                this.dtTrigger.next(Resu.Data);
              });
            } else {
              this.isDtInitialized = true;
              this.dtTrigger.next(Resu.Data);
            }

          } else {
            console.log('sin datos para mostrar')
          }
        } else {
          this.toast.error(Resu.Messages, "ERROR");
        }
      }, error => {
        console.log(error);
        if (error.status == 401) {
          this.toast.error("No Autorizado", "ERROR");
        } else {
          this.toast.error(JSON.stringify(error), "ERROR");
        }
      }
    );
  }


  ShowModal(View: boolean, Action: string) {
    if (!View) {
      this.CleanFields();
    }
    this.showModal = View;
    this.Action = Action;
  }


  CleanFields() {
    this.form.controls['PacienteId'].setValue("");
    this.form.controls['TipoDocumento'].setValue("");
    this.form.controls['NumeroDcumento'].setValue("");
    this.form.controls['NombrePaciente'].setValue("");
    this.form.controls['FechaNacimiento'].setValue("");
    this.form.controls['Correo'].setValue("");
    this.form.controls['Genero'].setValue("");
    this.form.controls['Direccion'].setValue("");
    this.form.controls['Telefono'].setValue("");
    this.form.controls['FechaCreacion'].setValue("");
    this.form.controls['Estado'].setValue("");
    this.form.controls['UsuarioCrea'].setValue("");
    this.form.controls['FechaModificacion'].setValue("");
    this.form.controls['UsuarioModificacion'].setValue("");

  }


  SaveChanges() {
    if (this.ValidateForm()) {
      return false;
    };

    if (this.Action == "Registro") {
      this.SavePaciente();
    }

    if (this.Action == "Modificacion") {
      this.UpdatePaciente();
    }
    return false;
  }


  ValidateForm() {
    let HasError = false;
    let Data = this.GetFields();

    if (this.Action == "Registro") {


      if (Data.TipoDocumento === null || JSON.stringify(Data.TipoDocumento).length == 2) {
        this.toast.error("TipoDocumento es obligatorio", "ERROR");
        return true;
      }

      if (Data.NumeroDcumento === null || Data.NumeroDcumento.length < 3) {
        this.toast.error("NumeroDcumento es obligatorio", "ERROR");
        HasError = true;
      }

      if (Data.NombrePaciente === null || Data.NombrePaciente.length < 3) {
        this.toast.error("NombrePaciente es obligatorio", "ERROR");
        HasError = true;
      }
      if (Data.Correo === null || Data.Correo.length < 3) {
        this.toast.error("Correo es obligatorio", "ERROR");
        HasError = true;
      }
      if (Data.Telefono === null || Data.Telefono.length < 3) {
        this.toast.error("Telefono es obligatorio", "ERROR");
        HasError = true;
      }

    }

    if (this.Action == "Modificacion") {

      if (Data.TipoDocumento === null || JSON.stringify(Data.TipoDocumento).length == 2) {
        this.toast.error("TipoDocumento es obligatorio", "ERROR");
        return true;
      }

      if (Data.NumeroDcumento === null || Data.NumeroDcumento.length < 3) {
        this.toast.error("NumeroDcumento es obligatorio", "ERROR");
        HasError = true;
      }

      if (Data.NombrePaciente === null || Data.NombrePaciente.length < 3) {
        this.toast.error("NombrePaciente es obligatorio", "ERROR");
        HasError = true;
      }
      if (Data.Correo === null || Data.Correo.length < 3) {
        this.toast.error("Correo es obligatorio", "ERROR");
        HasError = true;
      }
      if (Data.Telefono === null || Data.Telefono.length < 3) {
        this.toast.error("Telefono es obligatorio", "ERROR");
        HasError = true;
      }
    }

    return HasError;
  }


  GetFields() {
    let Field = new PacienteModel();
    Field.PacienteId = this.form.get("PacienteId")!.value;
    Field.TipoDocumento = this.form.get("TipoDocumento")!.value;
    Field.NumeroDcumento = this.form.get("NumeroDcumento")!.value;
    Field.NombrePaciente = this.form.get("NombrePaciente")!.value;
    Field.FechaNacimiento = this.form.get("FechaNacimiento")!.value;
    Field.Correo = this.form.get("Correo")!.value;
    Field.Genero = this.form.get("Genero")!.value;
    Field.Direccion = this.form.get("Direccion")!.value;
    Field.Telefono = this.form.get("Telefono")!.value;
    Field.FechaCreacion = this.form.get("FechaCreacion")!.value;
    Field.Estado = this.form.get("Estado")!.value;
    Field.UsuarioCrea = this.form.get("UsuarioCrea")!.value;
    Field.FechaModificacion = this.form.get("FechaModificacion")!.value;
    Field.UsuarioModificacion = this.form.get("UsuarioModificacion")!.value;

    return Field;
  }


  SetFields(Paciente: PacienteModel) {
    this.form.controls['PacienteId'].setValue(Paciente.PacienteId);
    this.form.controls['TipoDocumento'].setValue(Paciente.TipoDocumento);
    this.form.controls['NumeroDcumento'].setValue(Paciente.NumeroDcumento);
    this.form.controls['NombrePaciente'].setValue(Paciente.NombrePaciente);
    this.form.controls['FechaNacimiento'].setValue(Paciente.FechaNacimiento);
    this.form.controls['Correo'].setValue(Paciente.Correo);
    this.form.controls['Genero'].setValue(Paciente.Genero);
    this.form.controls['Direccion'].setValue(Paciente.Direccion);
    this.form.controls['Telefono'].setValue(Paciente.Telefono);
    this.form.controls['FechaCreacion'].setValue(Paciente.FechaCreacion);
    this.form.controls['Estado'].setValue(Paciente.Estado);
    this.form.controls['UsuarioCrea'].setValue(Paciente.UsuarioCrea);
    this.form.controls['FechaModificacion'].setValue(Paciente.FechaModificacion);
    this.form.controls['UsuarioModificacion'].setValue(Paciente.UsuarioModificacion);

  }


  ViewPaciente(id: number) {
    this.ShowModal(true, "Modificacion");
    this.GetPacienteByPacienteId(id);
  }


  GetPacienteByPacienteId(id: number) {
    this.pacienteService.GetPacienteByPacienteId(id).subscribe(
      ResultModel => {
        let Resu = ResultModel as ResultModel;

        if (!Resu.HasError) {
          let Paciente = Resu.Data as PacienteModel;
          this.SetFields(Paciente);
        }
      }, error => {
        console.log(error);
        if (error.status == 401) {
          this.toast.error("No Autorizado", "ERROR");
        } else {
          this.toast.error(JSON.stringify(error), "ERROR");
        }
      }
    );
  }


  SavePaciente() {
    let Fields = this.GetFields();
    this.pacienteService.SavePaciente(Fields).subscribe(
      ResultModel => {
        let Resu = ResultModel as ResultModel;
        if (!Resu.HasError) {
          this.toast.success(Resu.Messages, "OK");
          this.ListAllPacientes();
          this.ShowModal(false, "Registro");
        } else {
          this.toast.error(Resu.Messages, "ERROR");
        }
      }, error => {
        console.log(error);

        if (error.status == 401) {
          this.toast.error("No Autorizado", "ERROR");
        } else {
          this.toast.error(JSON.stringify(error), "ERROR");
        }

      }
    );
  }


  UpdatePaciente() {
    let Fields = this.GetFields();
    this.pacienteService.UpdatePaciente(Fields).subscribe(
      ResultModel => {
        let Resu = ResultModel as ResultModel;
        if (!Resu.HasError) {
          this.toast.success(Resu.Messages, 'OK');
          this.ListAllPacientes();
          this.ShowModal(false, "Registro");
        } else {
          this.toast.error(Resu.Messages, "ERROR");
        }
      }, error => {
        console.log(error);
        if (error.status == 401) {
          this.toast.error("No Autorizado", "ERROR");
        } else {
          this.toast.error(JSON.stringify(error), "ERROR");
        }
      }
    );
  }

}
