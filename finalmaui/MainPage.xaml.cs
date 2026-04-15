using finalmaui.dts;
using System;

namespace finalmaui
{
    public partial class MainPage : ContentPage
    {
        DatabaseService _db = new DatabaseService();
        public MainPage()
        {
            InitializeComponent();
            Cargar();
        }
        async void Cargar() => lista.ItemsSource = await _db.Get();
        async void OnSave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(entNombre.Text)) return;
            await _db.Save(new Empleado { Nombre = entNombre.Text, Cargo = entCargo.Text });
            entNombre.Text = entCargo.Text = "";
            Cargar();
        }
    }
}