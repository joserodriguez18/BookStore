using System;
using System.Collections.Generic;

namespace LibraryStore.Models;

public partial class LoanBook
{
    public int Id { get; set; }

    public int LoanId { get; set; }

    public int BookId { get; set; }

    public int Quantity { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Loan Loan { get; set; } = null!;
}
