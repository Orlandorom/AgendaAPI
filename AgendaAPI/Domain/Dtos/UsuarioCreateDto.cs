namespace AgendaAPI.Domain.Dtos
{
    public record UsuarioCreateDto
    {
       public required string Nombre { get; init; }
       public required string Telefono { get; init; }
       public required string Pais { get; init; }
       public required string Departamento { get; init; }
       public required string Municipio { get; init; }
       public required string Direccion { get; init; }

}
}
