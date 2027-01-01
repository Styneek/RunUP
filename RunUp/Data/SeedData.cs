using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RunUp.Models;

namespace RunUp.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            foreach (var role in new[] { "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            await CreateUserAsync(userManager, "admin@test.pl", "Admin123!", "Admin");
            var user = await CreateUserAsync(userManager, "user@test.pl", "User123!", "User");
            var office = await CreateUserAsync(userManager, "biuro@test.pl", "Biuro123!", "User");

            var existing = await context.Races.Select(r => r.Name).ToListAsync();
            var seeds = CreateRaces().Where(s => !existing.Contains(s.Race.Name)).ToList();

            if (seeds.Count > 0)
            {
                context.Races.AddRange(seeds.Select(s => s.Race));
                await context.SaveChangesAsync();

                context.Registrations.AddRange(CreateRegistrations(seeds, office.Id));
                await context.SaveChangesAsync();
            }

            await AddTestUserRegistrationsAsync(context, user.Id);

            var env = services.GetRequiredService<IWebHostEnvironment>();
            await FillRoutesAsync(context, Path.Combine(env.ContentRootPath, "Data", "routes.json"));
        }

        private static async Task FillRoutesAsync(ApplicationDbContext context, string path)
        {
            var missing = await context.Distances.Include(d => d.Race).Where(d => d.RouteJson == null).ToListAsync();
            if (missing.Count == 0 || !File.Exists(path))
                return;

            var routes = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(await File.ReadAllTextAsync(path))!;

            foreach (var distance in missing)
            {
                foreach (var key in RouteKeys(distance.Race!.Name, distance.LengthKm))
                {
                    if (routes.TryGetValue(key, out var points))
                    {
                        distance.RouteJson = points.GetRawText();
                        break;
                    }
                }
            }

            await context.SaveChangesAsync();
        }

        private static IEnumerable<string> RouteKeys(string raceName, double km)
        {
            var kmText = km.ToString("0.####", CultureInfo.InvariantCulture);
            yield return $"{raceName}|{kmText}";
            yield return $"{Regex.Replace(raceName, @"\s\d{4}$", "")}|{kmText}";

            if (raceName.StartsWith("Piątka na Zaspie")) yield return km < 7 ? "zaspa-5" : "zaspa-10";
            if (raceName.StartsWith("Bieg Oliwski")) yield return "oliwa-10";
            if (raceName.StartsWith("Półmaraton Nadmorski")) yield return "nadmorski-21";
            if (raceName.StartsWith("Maraton Zatoki")) yield return km > 30 ? "zatoka-42" : "zatoka-21";
        }

        private static async Task<IdentityUser> CreateUserAsync(UserManager<IdentityUser> userManager,
            string email, string password, string role)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
                return existing;

            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);

            if (result.Succeeded)
                await userManager.AddToRoleAsync(user, role);

            return user;
        }

        private record SeedRace(Race Race, Dictionary<Distance, int> Registered);

        private static SeedRace R(string name, string city, string? district, DateTime start, string description,
            params (string Name, double Km, int Limit, int Fee, int Registered)[] distances)
        {
            var race = new Race { Name = name, City = city, District = district, StartDate = start, Description = description };
            var registered = new Dictionary<Distance, int>();

            foreach (var d in distances)
            {
                var distance = new Distance { Name = d.Name, LengthKm = d.Km, ParticipantLimit = d.Limit, Fee = d.Fee };
                race.Distances.Add(distance);
                registered[distance] = d.Registered;
            }

            return new SeedRace(race, registered);
        }

        private const double Half = 21.0975;
        private const double Full = 42.195;

        private static List<SeedRace> CreateRaces() => new()
        {
            R("Piątka na Zaspie", "Gdańsk", "Zaspa", new DateTime(2027, 3, 14, 10, 0, 0),
                "Płaska pętla po alejach Zaspy, start i meta w parku. Dobra na pierwszy start i na życiówkę.",
                ("5 km", 5, 250, 60, 171), ("10 km", 10, 250, 80, 141)),
            R("Bieg Oliwski", "Gdańsk", "Oliwa", new DateTime(2027, 4, 11, 9, 30, 0),
                "Dziesiątka wokół Parku Oliwskiego, z jednym podbiegiem pod koniec.",
                ("10 km", 10, 800, 90, 794)),
            R("Półmaraton Nadmorski", "Sopot", "Dolny Sopot", new DateTime(2027, 5, 9, 9, 0, 0),
                "Półmaraton wzdłuż zatoki: z Sopotu przez Jelitkowo do Brzeźna i z powrotem.",
                ("Półmaraton", Half, 1200, 140, 1200)),
            R("Maraton Zatoki", "Gdynia", "Śródmieście", new DateTime(2027, 10, 3, 8, 30, 0),
                "Maraton i półmaraton z Gdyni do Gdańska i z powrotem, start na Skwerze Kościuszki.",
                ("Maraton", Full, 1200, 220, 402), ("Półmaraton", Half, 800, 140, 238)),
            R("Półmaraton Nadmorski 2026", "Sopot", "Dolny Sopot", new DateTime(2026, 5, 10, 9, 0, 0),
                "Ubiegłoroczna edycja. Wyniki dostępne w zakładce Wyniki.",
                ("Półmaraton", Half, 1200, 130, 320)),

            R("Piątka Maltańska", "Poznań", "Malta", new DateTime(2027, 3, 21, 11, 0, 0),
                "Jedno okrążenie wokół Jeziora Maltańskiego. Szybka, płaska piątka na otwarcie sezonu.",
                ("5 km", 5, 600, 50, 512)),
            R("Bieg nad Wisłą", "Warszawa", "Powiśle", new DateTime(2027, 4, 18, 9, 0, 0),
                "Bulwary wiślane, Powiśle i Solec. Do wyboru piątka albo dziesiątka.",
                ("5 km", 5, 800, 60, 433), ("10 km", 10, 1500, 80, 1188)),
            R("Maraton Królewski", "Kraków", "Stare Miasto", new DateTime(2027, 4, 25, 9, 0, 0),
                "Start pod Wawelem, pętla przez Stare Miasto, Kazimierz i bulwary Wisły.",
                ("Maraton", Full, 2500, 230, 1874), ("10 km", 10, 1000, 90, 1000)),
            R("Bieg Odrzański", "Wrocław", "Ołbin", new DateTime(2027, 5, 16, 9, 0, 0),
                "Wzdłuż Odry i przez mosty Wrocławia. Dziesiątka i półmaraton na jednej pętli.",
                ("10 km", 10, 1200, 85, 640), ("Półmaraton", Half, 1500, 140, 1402)),
            R("Bieg Pietrynki", "Łódź", "Śródmieście", new DateTime(2027, 5, 23, 10, 0, 0),
                "Dziesiątka po ulicach śródmieścia Łodzi, meta na Piotrkowskiej.",
                ("10 km", 10, 1000, 80, 377)),
            R("Bieg Trzech Stawów", "Katowice", "Dolina Trzech Stawów", new DateTime(2027, 5, 30, 10, 0, 0),
                "Zielona dziesiątka w Dolinie Trzech Stawów, trasa po alejkach parku i okolicznych ulicach.",
                ("10 km", 10, 1200, 85, 1131)),
            R("Półmaraton Ursynowski", "Warszawa", "Ursynów", new DateTime(2027, 6, 6, 8, 30, 0),
                "Półmaraton po szerokich ulicach Ursynowa, z metą przy Lesie Kabackim.",
                ("Półmaraton", Half, 2000, 140, 890)),
            R("Piątka Starówką", "Toruń", "Stare Miasto", new DateTime(2027, 6, 13, 10, 0, 0),
                "Krótka pętla między murami toruńskiej starówki i bulwarem nad Wisłą.",
                ("5 km", 5, 500, 50, 500)),
            R("Nocna Dziesiątka", "Wrocław", "Stare Miasto", new DateTime(2027, 6, 26, 21, 0, 0),
                "Wieczorny bieg po oświetlonym centrum Wrocławia. Start po zachodzie słońca.",
                ("10 km", 10, 1000, 90, 951)),
            R("Bieg Wałami Chrobrego", "Szczecin", "Centrum", new DateTime(2027, 7, 4, 9, 0, 0),
                "Start na Wałach Chrobrego, trasa wzdłuż Odry i przez centrum Szczecina.",
                ("10 km", 10, 800, 80, 286), ("5 km", 5, 400, 55, 154)),
            R("Dycha Nowohucka", "Kraków", "Nowa Huta", new DateTime(2027, 9, 12, 10, 0, 0),
                "Dziesiątka po alejach Nowej Huty, start i meta przy Placu Centralnym.",
                ("10 km", 10, 900, 75, 212)),
            R("Półmaraton Zalewu", "Lublin", "Zemborzyce", new DateTime(2027, 9, 19, 9, 0, 0),
                "Półmaraton wokół Zalewu Zemborzyckiego, częściowo leśnymi drogami.",
                ("Półmaraton", Half, 1000, 130, 164)),
            R("Bieg Pałacowy", "Białystok", "Centrum", new DateTime(2027, 9, 26, 10, 0, 0),
                "Dziesiątka z metą przy ogrodach pałacowych w centrum Białegostoku.",
                ("10 km", 10, 600, 70, 98)),
            R("Maraton Warty", "Poznań", "Rataje", new DateTime(2027, 10, 10, 9, 0, 0),
                "Jesienny maraton wzdłuż Warty i przez osiedla Rataj. Szybka, płaska trasa.",
                ("Maraton", Full, 2000, 220, 356)),

            R("Bieg nad Wisłą 2026", "Warszawa", "Powiśle", new DateTime(2026, 4, 19, 9, 0, 0),
                "Ubiegłoroczna edycja. Wyniki dostępne w zakładce Wyniki.",
                ("10 km", 10, 1500, 75, 1260)),
            R("Maraton Królewski 2026", "Kraków", "Stare Miasto", new DateTime(2026, 4, 26, 9, 0, 0),
                "Ubiegłoroczna edycja. Wyniki dostępne w zakładce Wyniki.",
                ("Maraton", Full, 2500, 210, 1630)),
            R("Nocna Dziesiątka 2026", "Wrocław", "Stare Miasto", new DateTime(2026, 6, 27, 21, 0, 0),
                "Ubiegłoroczna edycja. Wyniki dostępne w zakładce Wyniki.",
                ("10 km", 10, 1000, 85, 874))
        };

        private static readonly string[] WomenFirst = { "Anna", "Marta", "Ewa", "Julia", "Ola", "Kasia", "Zofia", "Magda", "Irena", "Natalia", "Agata", "Karolina" };
        private static readonly string[] MenFirst = { "Tomasz", "Paweł", "Jakub", "Marek", "Adam", "Piotr", "Michał", "Łukasz", "Karol", "Robert", "Bartek", "Krzysztof" };
        private static readonly string[] WomenLast = { "Wiśniewska", "Kowal", "Mazur", "Pawlak", "Sikora", "Wójcik", "Nowak", "Lis", "Zając", "Duda", "Kaczmarek", "Grabowska" };
        private static readonly string[] MenLast = { "Wiśniewski", "Kowal", "Mazur", "Pawlak", "Sikora", "Wójcik", "Nowak", "Lis", "Zając", "Duda", "Kaczmarek", "Grabowski" };
        private static readonly string[] Clubs = { "KB Zaspa", "WKB Praga", "Krakowskie Wilki", "Odra Runners", "Biegacze Malty", "Łódź Biega", "Śląsk Running", "Pomorze Team" };

        private static List<Registration> CreateRegistrations(List<SeedRace> seeds, string officeId)
        {
            var rnd = new Random(2027);
            var list = new List<Registration>();

            foreach (var seed in seeds)
            {
                var finished = seed.Race.StartDate < DateTime.Now;

                foreach (var (distance, count) in seed.Registered)
                {
                    for (int i = 0; i < count; i++)
                    {
                        var female = rnd.Next(100) < 42;
                        list.Add(new Registration
                        {
                            FirstName = female ? WomenFirst[rnd.Next(WomenFirst.Length)] : MenFirst[rnd.Next(MenFirst.Length)],
                            LastName = female ? WomenLast[rnd.Next(WomenLast.Length)] : MenLast[rnd.Next(MenLast.Length)],
                            Sex = female ? Sex.Female : Sex.Male,
                            BirthDate = new DateTime(1960 + rnd.Next(45), 1 + rnd.Next(12), 1 + rnd.Next(28)),
                            Club = rnd.Next(100) < 25 ? Clubs[rnd.Next(Clubs.Length)] : null,
                            EmergencyPhone = $"5{rnd.Next(10000000, 99999999)}",
                            BibNumber = i + 1,
                            FinishTime = finished ? RandomFinish(distance.LengthKm, female, rnd) : null,
                            RegisteredAt = seed.Race.StartDate.AddDays(-rnd.Next(20, 160)),
                            DistanceId = distance.Id,
                            UserId = officeId
                        });
                    }
                }
            }

            return list;
        }

        private static async Task AddTestUserRegistrationsAsync(ApplicationDbContext context, string userId)
        {
            var starts = new (string Race, string Distance, int Bib, TimeSpan? Finish, DateTime RegisteredAt)[]
            {
                ("Bieg nad Wisłą 2026", "10 km", 2014, new TimeSpan(0, 36, 52), new DateTime(2026, 1, 12)),
                ("Maraton Królewski 2026", "Maraton", 2731, new TimeSpan(2, 51, 30), new DateTime(2026, 1, 20)),
                ("Półmaraton Nadmorski 2026", "Półmaraton", 1407, new TimeSpan(1, 18, 45), new DateTime(2026, 2, 3)),
                ("Nocna Dziesiątka 2026", "10 km", 1088, new TimeSpan(0, 35, 58), new DateTime(2026, 5, 4)),
                ("Piątka na Zaspie", "10 km", 342, null, new DateTime(2026, 11, 20))
            };

            foreach (var start in starts)
            {
                var distance = await context.Distances
                    .FirstOrDefaultAsync(d => d.Race!.Name == start.Race && d.Name == start.Distance);
                if (distance == null)
                    continue;

                var alreadyRegistered = await context.Registrations
                    .AnyAsync(r => r.UserId == userId && r.DistanceId == distance.Id);
                if (alreadyRegistered)
                    continue;

                context.Registrations.Add(new Registration
                {
                    FirstName = "Anna", LastName = "Kowal", Sex = Sex.Female, BirthDate = new DateTime(2001, 6, 2),
                    EmergencyPhone = "501234567", Club = "KB Zaspa",
                    BibNumber = start.Bib, FinishTime = start.Finish, RegisteredAt = start.RegisteredAt,
                    DistanceId = distance.Id, UserId = userId
                });
            }

            await context.SaveChangesAsync();
        }

        private static TimeSpan RandomFinish(double km, bool female, Random rnd)
        {
            var paceSeconds = 210 + rnd.Next(0, 240) + (female ? 15 : 0);
            return TimeSpan.FromSeconds(Math.Round(paceSeconds * km));
        }
    }
}
