using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Assignment1.Models
{
    public partial class AngCustDBContext : DbContext
    {
        public AngCustDBContext()
        {
        }

        public AngCustDBContext(DbContextOptions<AngCustDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Customer> Customers { get; set; } = null!;

    }
}
