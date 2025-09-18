public class Juego{

    public List<Palabra> ListaPalabras;
    public List<Usuario> Jugadores;
    Usuario JugadorActual;
    private static Random rnd = new Random();


    private void LlenarListaPalabras(){
       ListaPalabras.Add(new Palabra("gato", 1));
        ListaPalabras.Add(new Palabra("sol", 1));
        ListaPalabras.Add(new Palabra("casa", 1));
        ListaPalabras.Add(new Palabra("flor", 1));
        ListaPalabras.Add(new Palabra("perro", 1));
        ListaPalabras.Add(new Palabra("nube", 1));
        ListaPalabras.Add(new Palabra("luz", 1));
        ListaPalabras.Add(new Palabra("pan", 1));
        ListaPalabras.Add(new Palabra("mar", 1));
        ListaPalabras.Add(new Palabra("tren", 1));

        // Dificultad 2 (media)
        ListaPalabras.Add(new Palabra("bicicleta", 2));
        ListaPalabras.Add(new Palabra("camaleon", 2));
        ListaPalabras.Add(new Palabra("piramide", 2));
        ListaPalabras.Add(new Palabra("volcan", 2));
        ListaPalabras.Add(new Palabra("escalera", 2));
        ListaPalabras.Add(new Palabra("telescopio", 2));
        ListaPalabras.Add(new Palabra("parlamento", 2));
        ListaPalabras.Add(new Palabra("avioneta", 2));
        ListaPalabras.Add(new Palabra("planeta", 2));
        ListaPalabras.Add(new Palabra("carrera", 2));

        // Dificultad 3 (difícil)
        ListaPalabras.Add(new Palabra("hipopotamo", 3));
        ListaPalabras.Add(new Palabra("arqueologia", 3));
        ListaPalabras.Add(new Palabra("circunferencia", 3));
        ListaPalabras.Add(new Palabra("independencia", 3));
        ListaPalabras.Add(new Palabra("esqueleto", 3));
        ListaPalabras.Add(new Palabra("murcielago", 3));
        ListaPalabras.Add(new Palabra("escalofrio", 3));
        ListaPalabras.Add(new Palabra("anfitrion", 3));
        ListaPalabras.Add(new Palabra("huracan", 3));
        ListaPalabras.Add(new Palabra("tormenta", 3));

        // Dificultad 4 (experto)
        ListaPalabras.Add(new Palabra("inconstitucional", 4));
        ListaPalabras.Add(new Palabra("electrodomestico", 4));
        ListaPalabras.Add(new Palabra("fotografia", 4));
        ListaPalabras.Add(new Palabra("biblioteca", 4));
        ListaPalabras.Add(new Palabra("matematicas", 4));
        ListaPalabras.Add(new Palabra("quimica", 4));
        ListaPalabras.Add(new Palabra("astrologia", 4));
        ListaPalabras.Add(new Palabra("microscopio", 4));
        ListaPalabras.Add(new Palabra("tecnologia", 4));
        ListaPalabras.Add(new Palabra("electricidad", 4));
    }

    public void InicializarJuego(string usuario, int dificultad){
        int cantidadIntentos=0;
        string nombreActual = usuario;
        JugadorActual.Nombre=nombreActual;
        JugadorActual.cantidadIntentos=cantidadIntentos;

    }

    private string CargarPalabra(int dificultad){
    
    int inicio = 0, fin = 0;

    switch (dificultad)
    {
        case 1:
            inicio = 0;
            fin = 9;   
            break;
        case 2:
            inicio = 10;
            fin = 19;  
            break;
        case 3:
            inicio = 20;
            fin = 29;  
            break;
        case 4:
            inicio = 30;
            fin = ListaPalabras.Count - 1; 
            break;
        default:
            throw new ArgumentException("La dificultad debe ser 1, 2, 3 o 4.");
    }

    int indice = rnd.Next(inicio, fin + 1);
    
    return ListaPalabras[indice].Texto;
    }

    public void FinJuego(int intentos){
        JugadorActual.cantidadIntentos=intentos;

        Jugadores.Add(JugadorActual);
    }

    public List<Usuario> DevolverListaUsuarios(){
        Jugadores.Sort();
        return Jugadores;
    }



}