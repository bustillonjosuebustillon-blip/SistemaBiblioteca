Libro libro1 = new Libro();
libro1.Titulo = "Rayuela";
libro1.Autor = "Julio CortAzar";
libro1.AñoPublicacion = 1963;

Libro libro2 = new Libro();
libro2.Titulo = "Ficciones";
libro2.Autor = "Jorge Luis Borges";
libro2.AñoPublicacion = 1944;

Libro libro3 = new Libro();
libro3.Titulo = "Pedro Paramo";
libro3.Autor = "Juan Rulfo";
libro3.AñoPublicacion = 1955;

Persona persona1 = new Persona();
persona1.Nombre = "Valeria";
persona1.Apellido = "martinez";
persona1.Edad = 22;

Persona persona2 = new Persona();
persona2.Nombre = "Diego";
persona2.Apellido = "Hernandez";
persona2.Edad = 28;

Estante estante = new Estante();
estante.NumeroEstante = 1;
estante.Capacidadmaxima = 5;
estante.LibrosEnEstante = new List<Libro>();

estante.LibrosEnEstante.Add(libro1);
estante.LibrosEnEstante.Add(libro2);
estante.LibrosEnEstante.Add(libro3);

Console.WriteLine("===LIBROS===");
libro1.MostrarInformacion();
libro2.MostrarInformacion();
libro3.MostrarInformacion();

Console.WriteLine("===PERSONAS===");
persona1.Saludar();
persona2.Saludar();

Console.WriteLine("===ESTANTE===");
estante.MostrarContenido();

Console.ReadKey();