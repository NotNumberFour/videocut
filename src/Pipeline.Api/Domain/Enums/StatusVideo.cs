namespace Pipeline.Domain.Enums;

public enum StatusVideo
{
    Detectado = 0,
    Baixando = 1,
    Baixado = 2,
    Transcrevendo = 3,
    Transcrito = 4,
    Analisando = 5,
    Analisado = 6,
    Renderizando = 7,
    Renderizado = 8,
    GerandoMetadados = 9,
    Pronto = 10,
    Publicado = 11,
    Erro = 99
}
