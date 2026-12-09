using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using PracticaFinanzas.Data;
using PracticaFinanzas.MVVM.Models;
using SQLITEDemo.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaFinanzas.Repositories
{
    public class TransaccionRepository : BaseRepository<TransaccionModel>
    {
        public TransaccionRepository(IDbContextFactory<AppDbContext> contextFactory)
               : base(contextFactory)
        {
        }

        // metodos extra para interaccionar
    }
}
