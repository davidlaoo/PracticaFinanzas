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

        public float Ingresos => Transacciones.Where(t => t.EsIngreso).Sum(t => t.Cantidad);
        public float Gastos => Transacciones.Where(t => t.EsIngreso == false).Sum(t => t.Cantidad);
        public float SaldoFinal => Ingresos - Gastos;

        public TransaccionViewModel(
            TransaccionRepository transaccionRepository)
        {
            _transaccionRepository = transaccionRepository;

            var transacciones = _transaccionRepository.GetItems();
            Refresh();

        }

        public async Task GuardarAsync()
        {
            await _transaccionRepository.SaveItemAsync(TransaccionActual);
            await RefreshAsync();
        }

        public async Task DeleteItemAsync(TransaccionModel item)
        {
            await _transaccionRepository.DeleteItemAsync(item);
            await RefreshAsync();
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
