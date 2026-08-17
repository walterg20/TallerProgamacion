using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using TallerProgamacion.Presentacion;
using TallerProgramacion.Domain.Entities;
using TallerProgramacion.Presentacion.Pantallas;
using TallerProgramacion.Presentacion.ViewModels;
using TallerProgrmacion.Application.DTOs;

namespace TallerProgamacion
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IMapper _mapper;
        public MainWindow(IMapper mapper)
        {
            InitializeComponent();
            _mapper = mapper;
        }
        // Menú Cliente
        private void MenuItem_Click_Cliente(object sender, RoutedEventArgs e)
        {
            var ctlCliente = App.ServiceProvider.GetRequiredService<CtlCliente>();
            ctlCliente.DataContext = App.ServiceProvider.GetRequiredService<ClienteViewModel>();
            AgregarPagina(ctlCliente);
        }

        // Menú Vehículo
        private void MenuItem_Click_Vehiculo(object sender, RoutedEventArgs e)
        {
            var ctlVehiculo = App.ServiceProvider.GetRequiredService<CtlVehiculo>();
            ctlVehiculo.DataContext = App.ServiceProvider.GetRequiredService<VehiculoViewModel>();
            AgregarPagina(ctlVehiculo);
        }

        // Menú Modelo
        private void MenuItem_Click_Modelo(object sender, RoutedEventArgs e)
        {
            var ctlModelo = App.ServiceProvider.GetRequiredService<CtlModelo>();
            ctlModelo.DataContext = App.ServiceProvider.GetRequiredService<ModeloViewModel>();
            AgregarPagina(ctlModelo);
        }

        // Menú Marca
        private void MenuItem_Click_Marca(object sender, RoutedEventArgs e)
        {
            var ctlMarca = App.ServiceProvider.GetRequiredService<CtlMarca>();
            ctlMarca.DataContext = App.ServiceProvider.GetRequiredService<MarcaViewModel>();
            AgregarPagina(ctlMarca);
        }
        private void AgregarPagina(UserControl userControl)
        {
            // Reemplaza el contenido actual por el UserControl proporcionado
            this.grdContenido.Children.Clear();
            // Asegurar que el control ocupe todas las columnas del grid
            Grid.SetColumn(userControl, 0);
            Grid.SetColumnSpan(userControl, this.grdContenido.ColumnDefinitions.Count);
            this.grdContenido.Children.Add(userControl);
        }
    }
}