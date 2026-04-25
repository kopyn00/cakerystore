namespace CakeStore.Api.Dtos;

public record class CakeSummaryDto(
    int Id,
    string Name,
    string CakeType,
    decimal Price, //price per one piece
    DateOnly ReleaseDate
);
