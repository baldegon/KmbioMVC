using KmbioMVC.Models;

namespace KmbioMVC.Data
{
    public class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Si no hay usuarios, los creamos
            if (!context.Usuarios.Any())
            {
                var usuario1 = new Usuario
                {
                    Username = "Leo Messi",
                    Email = "messias@gmail.com",
                    PasswordHash = "hashed123",
                    CurrencyDefault = "ARS"
                };

                var usuario2 = new Usuario
                {
                    Username = "Nicki Nicole",
                    Email = "nickysiono@gmail.com",
                    PasswordHash = "hashed456",
                    CurrencyDefault = "USD"
                };

                context.Usuarios.AddRange(usuario1, usuario2);
                context.SaveChanges();
            }

            var user1 = context.Usuarios.FirstOrDefault(u => u.Email == "messias@gmail.com");
            var user2 = context.Usuarios.FirstOrDefault(u => u.Email == "nickysiono@gmail.com");


            // Métodos de pago
            if (!context.MetodosDePago.Any())
            {
                context.MetodosDePago.AddRange(
                    new MetodoDePago { NombreMetodo = "Efectivo", UserId = user1.Id },
                    new MetodoDePago { NombreMetodo = "Tarjeta Crédito", UserId = user1.Id },
                    new MetodoDePago { NombreMetodo = "Transferencia", UserId = user2?.Id }
                );
                context.SaveChanges();
            }

            // Categorías
            if (!context.Categorias.Any())
            {
                context.Categorias.AddRange(
                    new Categoria { Nombre = "Alimentos", UserId = user1.Id },
                    new Categoria { Nombre = "Transporte", UserId = user1.Id },
                    new Categoria { Nombre = "Entretenimiento", UserId = null } // Global
                );
                context.SaveChanges();
            }

            // Capital inicial
            if (!context.Capitales.Any())
            {
                context.Capitales.AddRange(
                    new Capital { UserId = user1.Id, CapitalTotal = 150000, Currency = "ARS", Note = "Saldo inicial" },
                    new Capital { UserId = user2!.Id, CapitalTotal = 2000, Currency = "USD", Note = "Fondo personal" }
                );
                context.SaveChanges();
            }

            var metodo = context.MetodosDePago.First();
            var categoria = context.Categorias.First();

            // Gastos
            if (!context.Gastos.Any())
            {
                context.Gastos.AddRange(
                    new Gasto
                    {
                        UserId = user1.Id,
                        MetodoPagoId = metodo.Id,
                        Monto = 3500,
                        Currency = "ARS",
                        Descripcion = "Compra supermercado",
                        CategoriaId = categoria.Id
                    },
                    new Gasto
                    {
                        UserId = user1.Id,
                        MetodoPagoId = metodo.Id,
                        Monto = 1200,
                        Currency = "ARS",
                        Descripcion = "Cine con amigos",
                        CategoriaId = categoria.Id
                    }
                );
                context.SaveChanges();
            }

            // Gasto Recurrente
            if (!context.GastosRecurrentes.Any())
            {
                context.GastosRecurrentes.Add(
                    new GastoRecurrente
                    {
                        UserId = user1.Id,
                        Monto = 15000,
                        Currency = "ARS",
                        Descripcion = "Alquiler mensual",
                        FrecuenciaKind = "monthly",
                        Schedule = "0 0 1 * *", // Cada mes
                        CategoriaId = categoria.Id,
                        MetodoPagoId = metodo.Id
                    }
                );
                context.SaveChanges();
            }

            // Recomendaciones
            if (!context.Recomendaciones.Any())
            {
                var capital = context.Capitales.First();
                context.Recomendaciones.Add(
                    new Recomendacion
                    {
                        UserId = user1.Id,
                        PresupuestoId = capital.Id,
                        Balance = 50000,
                        TipoDeInversion = "Plazo Fijo"
                    }
                );
                context.SaveChanges();
            }

            // Convertibilidad
            if (!context.Convertibilidades.Any())
            {
                context.Convertibilidades.AddRange(
                    new Convertibilidad { MonedaOrigen = "ARS", MonedaDestino = "USD", Tasa = 0.0012m },
                    new Convertibilidad { MonedaOrigen = "USD", MonedaDestino = "ARS", Tasa = 850m }
                );
                context.SaveChanges();
            }

            // Merchants
            if (!context.Merchants.Any())
            {
                context.Merchants.AddRange(
                    new Merchant { Nombre = "Carrefour", Categoria = "Supermercado" },
                    new Merchant { Nombre = "YPF", Categoria = "Combustible" }
                );
                context.SaveChanges();
            }

            // Auditoría
            if (!context.Auditorias.Any())
            {
                context.Auditorias.Add(
                    new Auditoria
                    {
                        UserId = user1.Id,
                        Accion = "create_expense",
                        TargetType = "expense",
                        Detalle = "Gasto supermercado registrado",
                        Meta = "{\"monto\":3500,\"categoria\":\"Alimentos\"}"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
