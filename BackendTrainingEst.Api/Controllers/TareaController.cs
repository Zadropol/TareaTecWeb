using BackendTrainingEst.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendTrainingEst.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareaController : ControllerBase
    {
        #region Buscar en List
        private static readonly List<string> Nombres = new()
        {

            "Ana", "Luis", "Carlos", "Marta", "Sofía"
        };

        [HttpGet("{nombre}")]
        public IActionResult BuscarElemento(string nombre)
        {
            var encontrado = Nombres.Contains(nombre);

            if (encontrado)
            {
                return Ok($"El nombre {nombre} fue encontrado en la lista.");
            }
            else
            {
                return NotFound($"El nombre {nombre} no fue encontrado en la lista.");
            }
        }
        #endregion

        #region Filtrar Pares
        [HttpPost("FiltrarPares")]
        public IActionResult FiltrarPares([FromBody] List<int> numeros)
        {
            if (numeros == null || numeros.Count == 0)
            {
                return BadRequest("La lista de números no puede estar vacía.");
            }
            var numerosPares = numeros.Where(n => n % 2 == 0).ToList();
            return Ok(numerosPares);
        }

        #endregion

        #region Traducir Ingles/Espaniol
        private static readonly Dictionary<string, string> Diccionario = new()
        {
            {"hello", "hola"},
            {"world", "mundo" },
            {"cat", "gato" },
            {"dog", "perro" },
            {"house", "casa" },
            {"car", "auto" }
        };


        [HttpGet("traducir/{palabra}")]

        public IActionResult Traducir(string palabra)
        {
            if (string.IsNullOrWhiteSpace(palabra))
            {
                return BadRequest(new { mensaje = "Ingrese una palabra" });
            }
            if (Diccionario.TryGetValue(palabra.ToLower(), out string traduccion))
            {
                return Ok(new { ingles = palabra, espaniol = traduccion });
            }
            else
            {
                return NotFound(new { mensaje = $"La palabra no se encuentra en el diccionario " });
            }
        }
        #endregion

        #region Contador de Palabras
        [HttpPost("ContarPalabras")]
        public IActionResult ContarPalabras([FromBody] string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return BadRequest("El texto no puede estar vacío.");
            }

            var palabras = texto.Split(new[] { ' ', '\n', '\r', '\t', '.', ',', ';', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            int cantidad = palabras.Length;

            return Ok(new { texto, cantidad });
        }
        #endregion

        #region Producto 
        private static readonly List<Producto> productos = new()
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 1500.00m },
            new Producto { Id = 2, Nombre = "Smartphone", Precio = 800.00m },
            new Producto { Id = 3, Nombre = "Tablet", Precio = 400.00m },
            new Producto { Id = 4, Nombre = "Monitor", Precio = 300.00m },

        };
        [HttpGet]

        public IActionResult GetProductos()
        {
            return Ok(productos);
        }
        #endregion

        #region Validar Edad
        [HttpGet("ValidarEdad/{edad}")]
        public IActionResult ValidarEdad(int edad)
        {
            if (edad < 18)
            {
                return BadRequest("La edad debe ser mayor o igual a 18.");
            }
            else
            {
                return Ok("Edad válida.");
            }
        }
        #endregion

        #region Dividir entre cero
        [HttpGet("Dividir/{a}/{b}")]
        public IActionResult FuncionDivisor(int a, int b)
        {
            try
            {
                int resultado = a / b;
                return Ok(new { a, b, resultado });
            }
            catch (DivideByZeroException)
            {
                return BadRequest("Error: División por cero no es permitida.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error inesperado: {ex.Message}");
            }
        }
        #endregion

        #region Listas Ordenadas
        private readonly List<Person> usuarios = new()
        {
            new Person { Id = 1, Name = "Juan", LastName = "Perez", Birthday = new DateTime(1990, 5, 15), Edad = 33 },
            new Person { Id = 2, Name = "Maria", LastName = "Gomez", Birthday = new DateTime(1985, 8, 22), Edad = 38 },
            new Person { Id = 3, Name = "Carlos", LastName = "Lopez", Birthday = new DateTime(2000, 12, 3), Edad = 23 },
            new Person { Id = 4, Name = "Ana", LastName = "Martinez", Birthday = new DateTime(1995, 3, 30), Edad = 28 }
        };

        [HttpGet("Ordenar")]
        public IActionResult OrdenarUsuarios(string orden = "asc")
        {
            IEnumerable<Person> usuariosordenados;
            if (orden.ToLower() == "desc")
            {
                usuariosordenados = usuarios.OrderByDescending(u => u.Edad);
            }
            else
            {
                usuariosordenados = usuarios.OrderBy(u => u.Edad);
            }
            return Ok(usuariosordenados);
        }
        #endregion

        #region Verificar Pares
        private static readonly List<int> numeros = new()
        {
            2,4,6,8,10
        };

        [HttpGet("ExistenPares")]
        public IActionResult ExistenPares()
        {
            bool TodossonPares = numeros.All(n => n % 2 == 0);
            bool AlmenosunoesPar = numeros.Any(n => n % 2 == 0);

            return Ok(new { lista = numeros, TodossonPares, AlmenosunoesPar });
        }
        #endregion

        #region Mayores a 10
        [HttpPost("Filtrar")]
        public IActionResult Filtrar([FromBody] List<int> numeros)
        {
            if (numeros == null || numeros.Count == 0)
            {
                return BadRequest("enviar lista de numeros en el Body");
            }

            var MayoresA10 = numeros.Where(n => n > 10).ToList();

            return Ok(new { Original = numeros, filtrados = MayoresA10 });
        } 
        #endregion

    }
}

