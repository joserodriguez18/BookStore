using System.ComponentModel.DataAnnotations;

namespace LibraryStore.ViewModels;

public class CreateLoanViewModel
{
    [Required(ErrorMessage = "Debe seleccionar un usuario")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un libro")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Debe ingresar la cantidad")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Debe ingresar fecha inicial")]
    [DataType(DataType.Date)]
    public DateTime DateStart { get; set; }

    [Required(ErrorMessage = "Debe ingresar fecha final")]
    [DataType(DataType.Date)]
    public DateTime DateEnd { get; set; }
}