using System;
using SaludTotal.Application.DTOs.Common;

namespace SaludTotal.Application.DTOs.Requests;

public class PacienteFiltroRequest : PaginacionRequest
{
    public string? Busqueda { get; set; }
}
