//----------------------------------------------------------------------- 
// Copyright (c) 2019 All rights reserved.
// </copyright>
// <author>Jorge Pertuz Egea/Jpertuz</author>
// <date>Septiembre 2025</date>
//-----------------------------------------------------------------------

using Commons.Dtos.Configurations;
using Infraestructure.Entities;

namespace Interfaces.Interfaces
{
    /// <summary>
    /// Define el contrato para los servicios relacionados con la gestión 
    /// de Pacientes dentro del sistema.
    /// 
    /// Incluye operaciones CRUD (Crear, Leer, Actualizar, Eliminar),
    /// así como listados y búsquedas por identificador.
    /// </summary>
    public interface IPacienteServices
    {
        /// <summary>
        /// Agrega un nuevo Paciente al sistema.
        /// </summary>
        /// <param name="Paciente">
        /// Objeto <see cref="Paciente"/> que contiene la información del
        /// Paciente a registrar.
        /// </param> 
        Task<ResultModel<string>> PacienteAdd(Pacientes Paciente);

        /// <summary>
        /// Obtiene la lista completa de todos los Pacientes disponibles.
        /// </summary> 
        Task<ResultModel<Pacientes[]>> PacienteList();

        /// <summary>
        /// Busca un Paciente por su identificador único.
        /// </summary>
        /// <param name="Id">
        /// Identificador único del Paciente que se desea consultar.
        /// </param> 
        Task<ResultModel<Pacientes>> GetPacienteByPacienteId(int Id);

        /// <summary>
        /// Actualiza los datos de un Paciente existente.
        /// </summary>
        /// <param name="PacienteModel">
        /// Objeto <see cref="Paciente"/> que contiene los datos 
        /// actualizados del Paciente.
        /// </param> 
        Task<ResultModel<string>> PacienteUpdate(Pacientes PacienteModel);

        /// <summary>
        /// Elimina un Paciente del sistema mediante su identificador único.
        /// </summary>
        /// <param name="PacienteId">
        /// Identificador único del Paciente que se desea eliminar.
        /// </param> 
        Task<ResultModel<string>> PacienteDelete(int PacienteId);
    }
}