namespace Prueba_Requene_Aldahir;

public partial class MainPage : ContentPage
{
    Autor? _autorEditando;
    List<Autor> _autores = new();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Cargar();
    }

    void Cargar()
    {
        _autores = Db.Conexion.Table<Autor>().OrderBy(autor => autor.Nombre).ToList();
        foreach (var autor in _autores)
            autor.TotalLibros = Db.Conexion.Table<Libro>().Count(libro => libro.AutorId == autor.Id);

        FiltrarAutores(buscarAutor.Text);
    }

    void BuscarAutor_TextChanged(object sender, TextChangedEventArgs e)
    {
        FiltrarAutores(e.NewTextValue);
    }

    void FiltrarAutores(string? texto)
    {
        var filtro = texto?.Trim() ?? string.Empty;
        lista.ItemsSource = string.IsNullOrEmpty(filtro)
            ? _autores
            : _autores.Where(autor => autor.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    async void Agregar_Clicked(object sender, EventArgs e)
    {
        var nombre = txtNombre.Text?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlert("Aviso", "Escribe el nombre del autor.", "OK");
            return;
        }

        if (_autorEditando is null)
        {
            Db.Conexion.Insert(new Autor { Nombre = nombre });
        }
        else
        {
            _autorEditando.Nombre = nombre;
            Db.Conexion.Update(_autorEditando);
        }

        LimpiarFormulario();
        Cargar();
    }

    async void VerLibros_Clicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is Autor autor)
            await Navigation.PushAsync(new LibrosPage(autor));
    }

    void Editar_Clicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Autor autor)
            return;

        _autorEditando = autor;
        txtNombre.Text = autor.Nombre;
    }

    async void Eliminar_Clicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Autor autor)
            return;

        var confirmar = await DisplayAlert("Eliminar autor",
            $"¿Eliminar a {autor.Nombre} y todos sus libros?", "Sí", "No");
        if (!confirmar)
            return;

        Db.Conexion.RunInTransaction(() =>
        {
            Db.Conexion.Execute("DELETE FROM Libro WHERE AutorId = ?", autor.Id);
            Db.Conexion.Delete(autor);
        });

        if (_autorEditando?.Id == autor.Id)
            LimpiarFormulario();
        Cargar();
    }

    void LimpiarFormulario()
    {
        _autorEditando = null;
        txtNombre.Text = string.Empty;
    }
}
