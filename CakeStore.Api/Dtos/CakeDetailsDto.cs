namespace CakeStore.Api.Dtos;

public record class CakeDetailsDto(
    int Id,
    string Name,
    int CakeTypeId,
    decimal Price, //price per one piece
    DateOnly ReleaseDate
);
