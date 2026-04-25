using System.ComponentModel.DataAnnotations;

namespace CakeStore.Api.Dtos;

public record class CreateCakeDto(
    [Required][StringLength(50)] string Name,
    [Range(1,50)] int CakeTypeId,
    [Range(10,100)] decimal Price, //price per one piece
    DateOnly ReleaseDate
);

