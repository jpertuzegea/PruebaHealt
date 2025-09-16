//----------------------------------------------------------------------- 
// Copyright (c) 2019 All rights reserved.
// </copyright>
// <author>Jorge Pertuz Egea/Jpertuz</author>
// <date>Septiembre 2025</date>
//-----------------------------------------------------------------------

using AutoMapper;
using Commons.Dtos.Configurations;
using Infraestructure.Entities;
using Infraestructure.Interfaces;
using Interfaces.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Services.Resources;
using Services.Utilities;



namespace Services.Services
{
    public class PacienteService : IPacienteServices
    {
        private readonly IConfiguration configuration;
        private readonly IUnitOfWork unitofwork;
        private readonly IMemoryCache memoryCache;

        public PacienteService(IConfiguration _configuration, IUnitOfWork _unitofwork, IMemoryCache _memoryCache)
        {
            configuration = _configuration;
            unitofwork = _unitofwork;
            memoryCache = _memoryCache;
        }

        /// <inheritdoc />
        public async Task<ResultModel<Pacientes[]>> PacienteList()
        {
            return await memoryCache.GetOrCreateAsync(CachingList.ListaPacientes, async cacheEntry =>
            {
                Cache cacheSettings = configuration.GetSection("Cache").Get<Cache>() ?? new Cache { ExpirationCacheInHours = 1 };
                cacheEntry.SetAbsoluteExpiration(TimeSpan.FromHours(cacheSettings.ExpirationCacheInHours));
                cacheEntry.SetPriority(CacheItemPriority.Normal);

                try
                {
                    IEnumerable<Pacientes> Pacientes = await unitofwork.GetRepository<Pacientes>().Get();

                    return new ResultModel<Pacientes[]>
                    {
                        HasError = false,
                        Data = Pacientes.ToArray(),
                        Messages = "Pacientes listed successfully"
                    };
                }
                catch (Exception ex)
                {
                    return new ResultModel<Pacientes[]>
                    {
                        HasError = true,
                        Messages = "Technical error listing Pacientes",
                        Data = Array.Empty<Pacientes>(),
                        ExceptionMessage = ex.ToString()
                    };
                }
            });
        }

        /// <inheritdoc />
        public async Task<ResultModel<string>> PacienteAdd(Pacientes Paciente)
        {
            try
            {

                Paciente.UsuarioCrea = "Mariley Chacon";
                // Paciente.FechaCreacion = UtilitiesDate.GetCurrentHourAndDateLocalString();

                unitofwork.GetRepository<Pacientes>().Add(Paciente);

                int rowsAffected = await unitofwork.SaveChangesAsync();
                if (rowsAffected <= 0)
                {
                    return new ResultModel<string>
                    {
                        HasError = true,
                        Messages = "Paciente could not be created",
                        Data = string.Empty
                    };
                }

                memoryCache.Remove(CachingList.ListaPacientes);

                return new ResultModel<string>
                {
                    HasError = false,
                    Messages = "Paciente successfully created",
                    Data = string.Empty
                };
            }
            catch (Exception ex)
            {
                return new ResultModel<string>
                {
                    HasError = true,
                    Messages = $"Technical error creating Paciente: {ex.Message}",
                    ExceptionMessage = ex.ToString(),
                    Data = string.Empty
                };
            }
        }

        /// <inheritdoc />
        public async Task<ResultModel<Pacientes>> GetPacienteByPacienteId(int id)
        {
            if (id <= 0)
            {
                return new ResultModel<Pacientes>
                {
                    HasError = true,
                    Messages = "Invalid Paciente ID",
                    ExceptionMessage = string.Empty,
                    Data = null
                };
            }

            try
            {
                ResultModel<Pacientes[]>? cachedList = memoryCache.Get<ResultModel<Pacientes[]>>(CachingList.ListaPacientes);

                if (cachedList?.Data != null && !cachedList.HasError)
                {
                    Pacientes? cachedPaciente = cachedList.Data.FirstOrDefault(x => x.PacienteId == id);

                    return new ResultModel<Pacientes>
                    {
                        HasError = false,
                        Messages = cachedPaciente != null ? "Paciente found" : "Paciente not found",
                        ExceptionMessage = string.Empty,
                        Data = cachedPaciente
                    };
                }

                Pacientes? Paciente = await unitofwork.GetRepository<Pacientes>().Find(d => d.PacienteId == id);

                if (Paciente == null)
                {
                    return new ResultModel<Pacientes>
                    {
                        HasError = false,
                        Messages = "Paciente not found",
                        ExceptionMessage = string.Empty,
                        Data = null
                    };
                }

                return new ResultModel<Pacientes>
                {
                    HasError = false,
                    Messages = "Paciente found successfully",
                    ExceptionMessage = string.Empty,
                    Data = Paciente
                };
            }
            catch (Exception ex)
            {
                return new ResultModel<Pacientes>
                {
                    HasError = true,
                    Messages = $"Technical error retrieving Paciente: {ex.Message}",
                    ExceptionMessage = ex.ToString(),
                    Data = null
                };
            }
        }

        /// <inheritdoc />
        public async Task<ResultModel<string>> PacienteUpdate(Pacientes PacienteModel)
        {
            try
            {
                if (PacienteModel?.PacienteId <= 0)
                    return new ResultModel<string>
                    {
                        HasError = true,
                        Messages = "Invalid Paciente ID",
                        ExceptionMessage = string.Empty,
                        Data = null
                    };

                if (string.IsNullOrWhiteSpace(PacienteModel?.NombrePaciente))
                    return new ResultModel<string>
                    {
                        HasError = true,
                        Messages = "Paciente name is required",
                        ExceptionMessage = string.Empty,
                        Data = null
                    };

                Pacientes? Paciente = await unitofwork.GetRepository<Pacientes>().Find(d => d.PacienteId == PacienteModel.PacienteId);

                if (Paciente == null)
                    return new ResultModel<string>
                    {
                        HasError = false,
                        Messages = "Paciente not found",
                        ExceptionMessage = string.Empty,
                        Data = null
                    };
                 

                Paciente.TipoDocumento = PacienteModel.TipoDocumento;
                Paciente.NumeroDcumento = PacienteModel.NumeroDcumento;
                Paciente.NombrePaciente = PacienteModel.NombrePaciente;
                Paciente.FechaNacimiento = PacienteModel.FechaNacimiento;
                Paciente.Correo = PacienteModel.Correo;
                Paciente.Genero = PacienteModel.Genero;
                Paciente.Direccion = PacienteModel.Direccion;
                Paciente.Telefono = PacienteModel.Telefono;
                Paciente.Estado = PacienteModel.Estado;
                // Paciente.FechaModificacion = UtilitiesDate.GetCurrentHourAndDateLocalString();
              //  Paciente.UsuarioModificacion = "Jorge Pertuz Egea";

                int rowsAffected = await unitofwork.SaveChangesAsync();
                if (rowsAffected <= 0)
                    return new ResultModel<string>
                    {
                        HasError = true,
                        Messages = "Failed to update Paciente",
                        ExceptionMessage = string.Empty,
                        Data = null
                    };

                memoryCache.Remove(CachingList.ListaPacientes);

                return new ResultModel<string>
                {
                    HasError = false,
                    Messages = "Paciente updated successfully",
                    ExceptionMessage = string.Empty,
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResultModel<string>
                {
                    HasError = true,
                    Messages = $"Technical error updating Paciente: {ex.Message}",
                    ExceptionMessage = ex.ToString(),
                    Data = null
                };
            }
        }

        /// <inheritdoc />
        public async Task<ResultModel<string>> PacienteDelete(int PacienteId)
        {
            try
            {
                if (PacienteId <= 0)
                    return new ResultModel<string>
                    {
                        HasError = true,
                        Messages = "Invalid Paciente ID",
                        ExceptionMessage = string.Empty,
                        Data = null
                    };

                Pacientes Paciente = new Pacientes { PacienteId = PacienteId };

                unitofwork.GetRepository<Pacientes>().Remove(Paciente);

                int rowsAffected = await unitofwork.SaveChangesAsync();

                if (rowsAffected == 0)
                {
                    return new ResultModel<string>
                    {
                        HasError = false,
                        Messages = "Paciente not found",
                        ExceptionMessage = string.Empty,
                        Data = null
                    };
                }

                memoryCache.Remove(CachingList.ListaPacientes);

                return new ResultModel<string>
                {
                    HasError = false,
                    Messages = "Paciente deleted successfully",
                    ExceptionMessage = string.Empty,
                    Data = null
                };
            }
            catch (DbUpdateConcurrencyException)
            {
                return new ResultModel<string>
                {
                    HasError = false,
                    Messages = "Paciente was already deleted or does not exist",
                    ExceptionMessage = string.Empty,
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResultModel<string>
                {
                    HasError = true,
                    Messages = $"Technical error deleting Paciente: {ex.Message}",
                    ExceptionMessage = ex.ToString(),
                    Data = null
                };
            }
        }
    }
}