using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestorGastosMobile.Models
{
    public class Gasto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public decimal Valor { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string Categoria { get; set; } = string.Empty;

        public string Nota { get; set; } = string.Empty;
    }
}
