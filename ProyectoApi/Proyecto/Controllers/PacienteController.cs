//----------------------------------------------------------------------- 
// Copyright (c) 2019 All rights reserved.
// </copyright>
// <author>Jorge Pertuz Egea/Jpertuz</author>
// <date>Septiembre 2025</date>
//-----------------------------------------------------------------------

using Commons.Dtos.Configurations;
using Infraestructure.Entities;
using Interfaces.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto.Controllers
{
    [Route("api/Paciente")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class PacienteController : ControllerBase
    {

        private readonly IPacienteServices IPacienteServices;

        public PacienteController(IPacienteServices IPacienteervices)
        {
            this.IPacienteServices = IPacienteervices;
        }


        /// <summary>
        /// Lista todos los pacientes 
        /// </summary>
        [HttpGet("PacienteList")]
        public async Task<ActionResult<ResultModel<Pacientes[]>>> Paciente()
        {
            return await IPacienteServices.PacienteList();
        }


        /// <summary>
        /// Agrega un paciente nuevo
        /// </summary>
        [HttpPost("PacienteAdd")]
        public async Task<ActionResult<ResultModel<string>>> PacienteAdd([FromBody()] Pacientes Paciente)
        {
            return await IPacienteServices.PacienteAdd(Paciente);
        }


        /// <summary>
        /// Obtiene un paciente por id 
        /// </summary>
        [HttpPost("GetPacienteByPacienteId")]
        public async Task<ActionResult<ResultModel<Pacientes>>> GetPacienteByPacienteId([FromBody] int PacienteId)
        {
            return await IPacienteServices.GetPacienteByPacienteId(PacienteId);
        }


        /// <summary>
        /// Actualiza un paciente
        /// </summary>

        [HttpPut("PacienteUpdt")]
        public async Task<ActionResult<ResultModel<string>>> PacienteUpdt([FromBody] Pacientes Paciente)
        {
            return await IPacienteServices.PacienteUpdate(Paciente);
        }


        /// <summary>
        /// Elimina paciente
        /// </summary>
        [HttpDelete("PacienteDelete/{PacienteId}")]
        public async Task<ActionResult<ResultModel<string>>> PacienteDelete(int PacienteId)
        {
            return await IPacienteServices.PacienteDelete(PacienteId);
        }

    }
}