namespace CakeStore.Api.Models;

public class Cake
{
 public int Id {get; set;}

 public required string Name {get; set;}

 public CakeType? CakeType {get; set;} // nullable

 public int CakeTypeId {get; set;}

 public decimal Price {get; set;}

 public DateOnly ReleaseDate {get; set;}

}
