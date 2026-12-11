using PropertyChanged;
using SQLITEDemo.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PracticaFinanzas.MVVM.Models
{
    [AddINotifyPropertyChangedInterface]
    [Table("Transacciones")]
    public class TransaccionModel : TableData
    {
        [Column("identifier")]
        public int Identificador { get; set; }

        [Column("nombre")]
        public String Nombre { get; set; }

        [Column("cantidad")]
        public float Cantidad { get; set; }

        [Column("fecha")]
        public DateTime Fecha { get; set; }
        [Column("es_ingreso")]
        public bool EsIngreso { get; set; }

        public TransaccionModel Self => this;

        public TransaccionModel() { }

        public TransaccionModel(String nombre, float cantidad, DateTime fecha, bool esIngreso)
        {
            Nombre = nombre;
            Cantidad = cantidad;
            Fecha = fecha;
            EsIngreso = esIngreso;
        }
    }
}
