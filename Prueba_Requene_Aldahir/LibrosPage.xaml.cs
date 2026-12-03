namespace Prueba_Requene_Aldahir;

public partial class LibrosPage : ContentPage
{
    readonly Autor _autor;
    Libro? _libroEditando;
    List<Libro> _libros = new();

    public LibrosPage(Autor autorSeleccionado)
    {
        InitializeComponent();
        _autor = autorSeleccionado;
        Title = "Libros";
        lblAutor.Text = "Libros de: " + _autor.Nombre;
        Cargar();
    }

    async void VolverAutores_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    void Cargar()
    {
        _libros = Db.Conexion.Table<Libro>()
            .Where(libro => libro.AutorId == _autor.Id)
            .ToList();
        AplicarFiltros();
    }

    void BuscarLibro_TextChanged(object sender, TextChangedEventArgs e)
    {
        AplicarFiltros();
    }

    void OrdenarPor_Changed(object sender, EventArgs e)
    {
        AplicarFiltros();
    }

    void AplicarFiltros()
    {
        var filtro = buscarLibro.Text?.Trim() ?? string.Empty;
        var librosFiltrados = string.IsNullOrEmpty(filtro)
            ? _libros
            : _libros.Where(libro => libro.Titulo.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();

        lista.ItemsSource = ordenarPor.SelectedIndex == 1
            ? librosFiltrados.OrderBy(libro => libro.Anio).ThenBy(libro => libro.Titulo).ToList()
            : librosFiltrados.OrderBy(libro => libro.Titulo).ToList();
    }

    async void Agregar_Clicked(object sender, EventArgs e)
    {
        var titulo = txtTitulo.Text?.Trim();
        var genero = txtGenero.Text?.Trim();
        if (string.IsNullOrWhiteSpace(titulo))
        {
            await DisplayAlert("Aviso", "Escribe el título del libro.", "OK");
            return;
        }

        if (!int.TryParse(txtAnio.Text, out var anio) || anio < 1000 || anio > DateTime.Now.Year)
        {
            await DisplayAlert("Aviso", "Escribe un año válido.", "OK");
            return;
        }

        if (_libroEditando is null)
        {
            Db.Conexion.Insert(new Libro
            {
                AutorId = _autor.Id,
                Titulo = titulo,
                Anio = anio,
                Genero = genero ?? string.Empty
            });
        }
        else
        {
            _libroEditando.Titulo = titulo;
            _libroEditando.Anio = anio;
            _libroEditando.Genero = genero ?? string.Empty;
            Db.Conexion.Update(_libroEditando);
        }

        LimpiarFormulario();
        Cargar();
    }

    void Editar_Clicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Libro libro)
            return;

        _libroEditando = libro;
        txtTitulo.Text = libro.Titulo;
        txtAnio.Text = libro.Anio.ToString();
        txtGenero.Text = libro.Genero;
    }

    async void Eliminar_Clicked(object sender, EventArgs e)
    {
        if ((sender as Button)?.BindingContext is not Libro libro)
            return;

        var confirmar = await DisplayAlert("Eliminar libro",
            $"¿Eliminar '{libro.Titulo}'?", "Sí", "No");
        if (!confirmar)
            return;

        Db.Conexion.Delete(libro);
        if (_libroEditando?.Id == libro.Id)
            LimpiarFormulario();
        Cargar();
    }

    void LimpiarFormulario()
    {
        _libroEditando = null;
        txtTitulo.Text = string.Empty;
        txtAnio.Text = string.Empty;
        txtGenero.Text = string.Empty;
    }
}
