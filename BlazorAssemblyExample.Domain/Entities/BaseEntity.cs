namespace BlazorAssemblyExample.Domain.Entities;

/// <summary>
/// Entidade base com identidade e auditoria simples.
/// </summary>
public abstract class BaseEntity
{
  public Guid Id { get; protected set; } = Guid.NewGuid();
  public DateTime CriadoEm { get; protected set; } = DateTime.UtcNow;
  public DateTime? AtualizadoEm { get; protected set; }

  protected void MarcarComoAtualizado() => AtualizadoEm = DateTime.UtcNow;
}
