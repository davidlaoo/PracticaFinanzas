using PracticaFinanzas.MVVM.Models;
using PracticaFinanzas.Repositories;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PracticaFinanzas.MVVM.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class TransaccionViewModel
    {
        private readonly TransaccionRepository _transaccionRepository;
        public List<TransaccionModel> Transacciones { get; set; }
        public TransaccionModel TransaccionActual { get; set; } = new TransaccionModel();

        public float Ingresos => Transacciones.Where(t => t.Cantidad > 0).Sum(t => t.Cantidad);
        public float Gastos => Transacciones.Where(t => t.Cantidad < 0).Sum(t => t.Cantidad);
        public float SaldoFinal => Ingresos + Gastos;

        public TransaccionViewModel(
            TransaccionRepository transaccionRepository)
        {
            _transaccionRepository = transaccionRepository;

            var transacciones = _transaccionRepository.GetItems();
            Refresh();

        }

        private void Refresh()
        {
            Transacciones = _transaccionRepository.GetItemsWithChildren();
        }

        private async Task RefreshAsync()
        {
            Transacciones = await _transaccionRepository.GetItemsWithChildrenAsync();
        }
    }
}
