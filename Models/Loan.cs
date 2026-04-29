using System;
using System.Collections.Generic;

namespace LibraryStore.Models;

public partial class Loan
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateOnly DateStart { get; set; }

    public DateOnly DateEnd { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<LoanBook> LoanBooks { get; set; } = new List<LoanBook>();

    public virtual User User { get; set; } = null!;
}
