
export class UserModel {

  UserId!: number;
  UserNetwork!: string;
  FullName!: string;
  Email!: string;
  Password!: string;

  State!: number;
  NameState!: string;

  FailUserSesion!: number;

  SesionUserStates!: number;
  NameSesionUserStates!: string;

  CreatedDate!: string;
  ExpirationDate!: string;
    
  IdentificationType!: number;
  NameIdentificationType!: string;

  IdentficationNumber!: number;

  DepartamentId!: number;
  NameDepartamentId!: string;

  DependencyId!: number;
  NameDependencyId!: string;

  MunicipalityId!: number;
  NameMunicipalityId!: string;

  Address!: string;
  Telephone1!: number;
  Telephone2!: number;
   
  // Start Avatar
  Image: any;
  ContentType!: string;
  File: any;
  // End Avatar

}






