//----------------------------------------------------------------------- 
// Copyright (c) 2019 All rights reserved.
// </copyright>
// <author>Jorge Pertuz Egea/Jpertuz</author>
// <date>Septiembre 2025</date>
//-----------------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace Infraestructure.Entities
{
    /// <summary>
    /// Representa la entidad de base de datos para los Pacientes.
    /// Contiene la información básica de identificación, nombre y estado.
    /// </summary>
    public class Pacientes
    {
        /// <summary>
        /// Identificador único del Paciente.
        /// Corresponde a la clave primaria en la base de datos.
        /// </summary>
        /// 
        [Key]
        public int? PacienteId { get; set; }

        public string? TipoDocumento { get; set; }
        public string? NumeroDcumento { get; set; }
        public string? NombrePaciente { get; set; }
        public string? FechaNacimiento { get; set; }
        public string? Correo { get; set; }
        public string? Genero { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? FechaCreacion { get; set; }
        public string? Estado { get; set; }
        public string? UsuarioCrea { get; set; }
        public string? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }
    }
}