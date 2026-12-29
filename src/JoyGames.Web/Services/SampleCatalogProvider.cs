using JoyGames.Core.Enums;
using JoyGames.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JoyGames.Web.Services
{
    public static class SampleCatalogProvider
    {
        private static readonly List<CategoryItemViewModel> Categories =
        [
            new CategoryItemViewModel { Id = (int)CategoryEnum.Platforms, Name = "Plataformas", GameCount = 2 },
        new CategoryItemViewModel { Id = (int)CategoryEnum.Adventures, Name = "Aventuras", GameCount = 1 }
        ];

        private static readonly List<CompanyItemViewModel> Companies =
        [
            new CompanyItemViewModel { Id = 1, Name = "Nintendo", Country = "Japón", GameCount = 2 },
        new CompanyItemViewModel { Id = 2, Name = "Extremely OK Games", Country = "Canadá", GameCount = 1 }
        ];

        private static readonly List<GameDetailsViewModel> Games =
        [
            new GameDetailsViewModel
        {
            Id = Guid.Parse("019394a1-1000-7000-8000-000000000001"),
            Title = "Super Mario Odyssey",
            Description = "Acompaña a Mario y a su aliado Cappy en una aventura en 3D a través de reinos variados para rescatar a la princesa Peach de los planes de boda de Bowser.",
            CategoryId = (int)CategoryEnum.Platforms,
            CategoryName = "Plataformas",
            CompanyId = 1,
            CompanyName = "Nintendo",
            ReleaseDate = new DateTime(2017, 10, 27),
            SoldCopies = 28500000,
            TrailerUrl = "https://www.youtube.com/embed/wGQHQc_3ycE"
        },
        new GameDetailsViewModel
        {
            Id = Guid.Parse("019394a1-1000-7000-8000-000000000002"),
            Title = "The Legend of Zelda: Breath of the Wild",
            Description = "Explora un extenso mundo abierto en Hyrule sin rutas impuestas, resuelve santuarios basados en físicas y enfréntate a Ganon tras un siglo de letargo.",
            CategoryId = (int)CategoryEnum.Adventures,
            CategoryName = "Aventuras",
            CompanyId = 1,
            CompanyName = "Nintendo",
            ReleaseDate = new DateTime(2017, 3, 3),
            SoldCopies = 32290000,
            TrailerUrl = "https://www.youtube.com/embed/zw47_q9wbBE"
        },
        new GameDetailsViewModel
        {
            Id = Guid.Parse("019394a1-1000-7000-8000-000000000003"),
            Title = "Celeste",
            Description = "Ayuda a Madeline a sobrevivir a sus demonios internos en su ascenso a la cima de la montaña Celeste a lo largo de cientos de pantallas de plataformas.",
            CategoryId = (int)CategoryEnum.Platforms,
            CategoryName = "Plataformas",
            CompanyId = 2,
            CompanyName = "Extremely OK Games",
            ReleaseDate = new DateTime(2018, 1, 25),
            SoldCopies = 4000000,
            TrailerUrl = "https://www.youtube.com/embed/70d9irlxiB4"
        }
        ];

        private static readonly List<ContactItemViewModel> Contacts =
        [
            new ContactItemViewModel
        {
            Id = Guid.Parse("019394a2-2000-7000-8000-000000000001"),
            Email = "jugador1@correo.com",
            Message = "Hola equipo de JoyGames, me gustaría solicitar que agreguen Super Mario Galaxy 2 al catálogo.",
            State = ContactState.Pending,
            SentAt = DateTime.UtcNow.AddHours(-5)
        },
        new ContactItemViewModel
        {
            Id = Guid.Parse("019394a2-2000-7000-8000-000000000002"),
            Email = "soporte.estudio@correo.com",
            Message = "Confirmamos la actualización de cifras de ventas oficiales para nuestro estudio.",
            State = ContactState.Answered,
            SentAt = DateTime.UtcNow.AddDays(-2)
        }
        ];

        private static readonly List<UserItemViewModel> Users =
        [
            new UserItemViewModel
        {
            Id = Guid.Parse("019394a3-3000-7000-8000-000000000001"),
            Name = "Emanuel Admin",
            Email = "admin@joygames.local",
            UserName = "emanuelmath",
            UserRole = UserRole.Admin,
            UserState = UserState.Active
        },
        new UserItemViewModel
        {
            Id = Guid.Parse("019394a3-3000-7000-8000-000000000002"),
            Name = "Operador Catálogo",
            Email = "operador@joygames.local",
            UserName = "operator01",
            UserRole = UserRole.Operator,
            UserState = UserState.Active
        }
        ];

        public static IReadOnlyList<SelectListItem> GetCategories(int? selectedId = null)
        {
            return Categories
                .Select(category => new SelectListItem(category.Name, category.Id.ToString(), selectedId == category.Id))
                .ToList();
        }

        public static IReadOnlyList<SelectListItem> GetCompanies(int? selectedId = null)
        {
            return Companies
                .Select(company => new SelectListItem(company.Name, company.Id.ToString(), selectedId == company.Id))
                .ToList();
        }

        public static SpotlightGameViewModel? GetSpotlight()
        {
            var game = Games.FirstOrDefault();
            if (game is null)
            {
                return null;
            }

            return new SpotlightGameViewModel
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                CategoryId = game.CategoryId,
                CategoryName = game.CategoryName,
                CompanyName = game.CompanyName,
                ReleaseDate = game.ReleaseDate,
                ImageUrl = game.ImageUrl
            };
        }

        public static IReadOnlyList<GameCardViewModel> GetRecentCards()
        {
            return Games
                .OrderByDescending(game => game.ReleaseDate)
                .Select(ToCard)
                .ToList();
        }

        public static IReadOnlyList<GameCardViewModel> SearchCards(CatalogFilterViewModel filter)
        {
            IEnumerable<GameDetailsViewModel> query = Games;

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim();
                query = query.Where(game =>
                    game.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    game.CompanyName.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(game => game.CategoryId == filter.CategoryId.Value);
            }

            if (filter.CompanyId.HasValue)
            {
                query = query.Where(game => game.CompanyId == filter.CompanyId.Value);
            }

            query = filter.SortBy switch
            {
                "title_asc" => query.OrderBy(game => game.Title),
                "title_desc" => query.OrderByDescending(game => game.Title),
                "popular" => query.OrderByDescending(game => game.SoldCopies),
                _ => query.OrderByDescending(game => game.ReleaseDate)
            };

            return query.Select(ToCard).ToList();
        }

        public static IReadOnlyList<GameAdminItemViewModel> GetAllGamesForAdmin()
        {
            return Games
                .OrderBy(game => game.Title)
                .Select(game => new GameAdminItemViewModel
                {
                    Id = game.Id,
                    Title = game.Title,
                    CategoryName = game.CategoryName,
                    CompanyName = game.CompanyName,
                    ReleaseDate = game.ReleaseDate,
                    SoldCopies = game.SoldCopies,
                    ImageUrl = game.ImageUrl
                })
                .ToList();
        }

        public static GameDetailsViewModel? GetDetails(Guid id)
        {
            var game = Games.FirstOrDefault(item => item.Id == id);
            if (game is null)
            {
                return null;
            }

            var related = Games
                .Where(item => item.Id != game.Id && item.CategoryId == game.CategoryId)
                .Select(ToCard)
                .ToList();

            return new GameDetailsViewModel
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                CategoryId = game.CategoryId,
                CategoryName = game.CategoryName,
                CompanyId = game.CompanyId,
                CompanyName = game.CompanyName,
                ReleaseDate = game.ReleaseDate,
                SoldCopies = game.SoldCopies,
                ImageUrl = game.ImageUrl,
                TrailerUrl = game.TrailerUrl,
                RelatedGames = related
            };
        }

        public static GameFormViewModel? GetGameForEdit(Guid id)
        {
            var game = Games.FirstOrDefault(item => item.Id == id);
            if (game is null)
            {
                return null;
            }

            return new GameFormViewModel
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                CategoryId = (CategoryEnum)game.CategoryId,
                CompanyId = game.CompanyId,
                ReleaseDate = game.ReleaseDate,
                SoldCopies = game.SoldCopies,
                ImageUrl = game.ImageUrl,
                TrailerUrl = game.TrailerUrl,
                Categories = GetCategories(game.CategoryId),
                Companies = GetCompanies(game.CompanyId)
            };
        }

        public static void AddGame(GameFormViewModel form, string? resolvedImageUrl)
        {
            var category = Categories.FirstOrDefault(c => c.Id == (int)form.CategoryId);
            var company = Companies.FirstOrDefault(c => c.Id == form.CompanyId);

            Games.Add(new GameDetailsViewModel
            {
                Id = Guid.CreateVersion7(),
                Title = form.Title.Trim(),
                Description = form.Description.Trim(),
                CategoryId = (int)form.CategoryId,
                CategoryName = category?.Name ?? form.CategoryId.ToString(),
                CompanyId = form.CompanyId,
                CompanyName = company?.Name ?? "Sin compañía",
                ReleaseDate = form.ReleaseDate,
                SoldCopies = form.SoldCopies,
                ImageUrl = resolvedImageUrl,
                TrailerUrl = string.IsNullOrWhiteSpace(form.TrailerUrl) ? null : form.TrailerUrl.Trim()
            });
        }

        public static bool UpdateGame(GameFormViewModel form, string? resolvedImageUrl)
        {
            if (!form.Id.HasValue)
            {
                return false;
            }

            var index = Games.FindIndex(item => item.Id == form.Id.Value);
            if (index < 0)
            {
                return false;
            }

            var category = Categories.FirstOrDefault(c => c.Id == (int)form.CategoryId);
            var company = Companies.FirstOrDefault(c => c.Id == form.CompanyId);

            Games[index] = new GameDetailsViewModel
            {
                Id = form.Id.Value,
                Title = form.Title.Trim(),
                Description = form.Description.Trim(),
                CategoryId = (int)form.CategoryId,
                CategoryName = category?.Name ?? form.CategoryId.ToString(),
                CompanyId = form.CompanyId,
                CompanyName = company?.Name ?? "Sin compañía",
                ReleaseDate = form.ReleaseDate,
                SoldCopies = form.SoldCopies,
                ImageUrl = resolvedImageUrl,
                TrailerUrl = string.IsNullOrWhiteSpace(form.TrailerUrl) ? null : form.TrailerUrl.Trim()
            };

            return true;
        }

        public static bool DeleteGame(Guid id)
        {
            var game = Games.FirstOrDefault(item => item.Id == id);
            return game is not null && Games.Remove(game);
        }

        public static bool ExistsGameTitleForCompany(string title, int companyId, Guid? excludeGameId = null)
        {
            var normalized = title.Trim();
            return Games.Any(game =>
                game.CompanyId == companyId &&
                game.Title.Equals(normalized, StringComparison.OrdinalIgnoreCase) &&
                (!excludeGameId.HasValue || game.Id != excludeGameId.Value));
        }

        public static IReadOnlyList<CategoryItemViewModel> GetAllCategories()
        {
            return Categories
                .Select(category => new CategoryItemViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    GameCount = Games.Count(game => game.CategoryId == category.Id)
                })
                .ToList();
        }

        public static (bool Success, int StatusCode, string Message, CategoryItemViewModel? Item) SaveCategory(CategoryFormViewModel form)
        {
            var normalizedName = form.Name.Trim();

            if (Categories.Any(c =>
                c.Id != form.Id &&
                c.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, 409, "Ya existe una categoría con ese nombre.", null);
            }

            if (form.Id > 0)
            {
                var index = Categories.FindIndex(c => c.Id == form.Id);
                if (index < 0)
                {
                    return (false, 404, "La categoría no existe.", null);
                }

                var updatedItem = new CategoryItemViewModel
                {
                    Id = form.Id,
                    Name = normalizedName,
                    GameCount = Games.Count(game => game.CategoryId == form.Id)
                };

                Categories[index] = updatedItem;

                for (var i = 0; i < Games.Count; i++)
                {
                    if (Games[i].CategoryId == form.Id)
                    {
                        Games[i] = CloneGameWithNames(Games[i], normalizedName, Games[i].CompanyName);
                    }
                }

                return (true, 200, "Categoría actualizada correctamente.", updatedItem);
            }

            var nextId = Categories.Count == 0 ? 1 : Categories.Max(c => c.Id) + 1;
            var createdItem = new CategoryItemViewModel
            {
                Id = nextId,
                Name = normalizedName,
                GameCount = 0
            };

            Categories.Add(createdItem);
            return (true, 200, "Categoría registrada correctamente.", createdItem);
        }

        public static (bool Success, int StatusCode, string Message) DeleteCategory(int id)
        {
            var category = Categories.FirstOrDefault(c => c.Id == id);
            if (category is null)
            {
                return (false, 404, "La categoría no existe.");
            }

            if (Games.Any(game => game.CategoryId == id))
            {
                return (false, 409, "No puedes eliminar una categoría que tiene videojuegos asociados.");
            }

            Categories.Remove(category);
            return (true, 200, "Categoría eliminada correctamente.");
        }

        public static IReadOnlyList<CompanyItemViewModel> GetAllCompanies()
        {
            return Companies
                .Select(company => new CompanyItemViewModel
                {
                    Id = company.Id,
                    Name = company.Name,
                    Country = company.Country,
                    GameCount = Games.Count(game => game.CompanyId == company.Id)
                })
                .ToList();
        }

        public static (bool Success, int StatusCode, string Message, CompanyItemViewModel? Item) SaveCompany(CompanyFormViewModel form)
        {
            var normalizedName = form.Name.Trim();
            var normalizedCountry = form.Country.Trim();

            if (Companies.Any(c =>
                c.Id != form.Id &&
                c.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, 409, "Ya existe una compañía con ese nombre.", null);
            }

            if (form.Id > 0)
            {
                var index = Companies.FindIndex(c => c.Id == form.Id);
                if (index < 0)
                {
                    return (false, 404, "La compañía no existe.", null);
                }

                var updatedItem = new CompanyItemViewModel
                {
                    Id = form.Id,
                    Name = normalizedName,
                    Country = normalizedCountry,
                    GameCount = Games.Count(game => game.CompanyId == form.Id)
                };

                Companies[index] = updatedItem;

                for (var i = 0; i < Games.Count; i++)
                {
                    if (Games[i].CompanyId == form.Id)
                    {
                        Games[i] = CloneGameWithNames(Games[i], Games[i].CategoryName, normalizedName);
                    }
                }

                return (true, 200, "Compañía actualizada correctamente.", updatedItem);
            }

            var nextId = Companies.Count == 0 ? 1 : Companies.Max(c => c.Id) + 1;
            var createdItem = new CompanyItemViewModel
            {
                Id = nextId,
                Name = normalizedName,
                Country = normalizedCountry,
                GameCount = 0
            };

            Companies.Add(createdItem);
            return (true, 200, "Compañía registrada correctamente.", createdItem);
        }

        public static (bool Success, int StatusCode, string Message) DeleteCompany(int id)
        {
            var company = Companies.FirstOrDefault(c => c.Id == id);
            if (company is null)
            {
                return (false, 404, "La compañía no existe.");
            }

            if (Games.Any(game => game.CompanyId == id))
            {
                return (false, 409, "No puedes eliminar una compañía que tiene videojuegos asociados.");
            }

            Companies.Remove(company);
            return (true, 200, "Compañía eliminada correctamente.");
        }

        private static GameDetailsViewModel CloneGameWithNames(GameDetailsViewModel source, string categoryName, string companyName)
        {
            return new GameDetailsViewModel
            {
                Id = source.Id,
                Title = source.Title,
                Description = source.Description,
                CategoryId = source.CategoryId,
                CategoryName = categoryName,
                CompanyId = source.CompanyId,
                CompanyName = companyName,
                ReleaseDate = source.ReleaseDate,
                SoldCopies = source.SoldCopies,
                ImageUrl = source.ImageUrl,
                TrailerUrl = source.TrailerUrl
            };
        }

        public static IReadOnlyList<ContactItemViewModel> GetAllContacts()
        {
            return Contacts.OrderByDescending(c => c.SentAt).ToList();
        }

        public static void AddContact(ContactFormViewModel form)
        {
            Contacts.Add(new ContactItemViewModel
            {
                Id = Guid.CreateVersion7(),
                Email = form.Email.Trim(),
                Message = form.Message.Trim(),
                State = ContactState.Pending,
                SentAt = DateTime.UtcNow
            });
        }

        public static bool MarkContactAnswered(Guid id)
        {
            var index = Contacts.FindIndex(c => c.Id == id);
            if (index < 0)
            {
                return false;
            }

            var current = Contacts[index];
            Contacts[index] = new ContactItemViewModel
            {
                Id = current.Id,
                Email = current.Email,
                Message = current.Message,
                State = ContactState.Answered,
                SentAt = current.SentAt
            };
            return true;
        }

        public static IReadOnlyList<UserItemViewModel> GetAllUsers() => Users.ToList();

        public static bool UpdateUserAccess(UserAccessFormViewModel form)
        {
            var index = Users.FindIndex(u => u.Id == form.Id);
            if (index < 0)
            {
                return false;
            }

            var current = Users[index];
            Users[index] = new UserItemViewModel
            {
                Id = current.Id,
                Name = current.Name,
                Email = current.Email,
                UserName = current.UserName,
                UserRole = form.UserRole,
                UserState = form.UserState
            };
            return true;
        }

        private static GameCardViewModel ToCard(GameDetailsViewModel game)
        {
            return new GameCardViewModel
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                ImageUrl = game.ImageUrl,
                CategoryName = game.CategoryName,
                CompanyName = game.CompanyName,
                ReleaseDate = game.ReleaseDate,
                SoldCopies = game.SoldCopies
            };
        }

        private static readonly Dictionary<Guid, string> UserPasswords = new()
        {
            [Guid.Parse("019394a3-3000-7000-8000-000000000001")] = "Admin123!",
            [Guid.Parse("019394a3-3000-7000-8000-000000000002")] = "Operator123!"
        };

        public static (UserItemViewModel? User, string? ErrorMessage) AuthenticateUser(string identifier, string password)
        {
            var normalized = identifier.Trim();
            var user = Users.FirstOrDefault(u =>
                u.Email.Equals(normalized, StringComparison.OrdinalIgnoreCase) ||
                u.UserName.Equals(normalized, StringComparison.OrdinalIgnoreCase));

            if (user is null)
            {
                return (null, "Credenciales incorrectas.");
            }

            if (user.UserState != UserState.Active)
            {
                return (null, "Tu cuenta no se encuentra activa. Contacta a un administrador.");
            }

            if (!UserPasswords.TryGetValue(user.Id, out var storedPassword) || storedPassword != password)
            {
                return (null, "Credenciales incorrectas.");
            }

            return (user, null);
        }

        public static (UserItemViewModel? User, string? ErrorField, string? ErrorMessage) RegisterUser(RegisterViewModel model)
        {
            var normalizedEmail = model.Email.Trim();
            var normalizedUserName = model.UserName.Trim();

            if (Users.Any(u => u.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase)))
            {
                return (null, nameof(RegisterViewModel.Email), "Ya existe una cuenta registrada con ese correo electrónico.");
            }

            if (Users.Any(u => u.UserName.Equals(normalizedUserName, StringComparison.OrdinalIgnoreCase)))
            {
                return (null, nameof(RegisterViewModel.UserName), "Ese nombre de usuario ya está en uso.");
            }

            var created = new UserItemViewModel
            {
                Id = Guid.CreateVersion7(),
                Name = model.Name.Trim(),
                Email = normalizedEmail,
                UserName = normalizedUserName,
                UserRole = UserRole.User,
                UserState = UserState.Active
            };

            Users.Add(created);
            UserPasswords[created.Id] = model.Password;

            return (created, null, null);
        }
    }
}