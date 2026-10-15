using KochetovStreaming.Models;
using KochetovStreaming.Services;
using Microsoft.AspNetCore.Identity;

namespace KochetovStreaming.Data;

/// <summary>Начальные данные: тарифы, админ, демо-пользователь и немного музыки.</summary>
public static class SeedData
{
    public static void Seed(AppDbContext db)
    {
        if (db.Subscriptions.Any()) return;

        var free = new Subscription { DurationMonths = 1, HasAds = true, Benefits = "Базовый тариф с рекламой", Cost = 0 };
        var premium = new Subscription { DurationMonths = 1, HasAds = false, Benefits = "Без рекламы, офлайн-режим", Cost = 9.99m };
        var yearly = new Subscription { DurationMonths = 12, HasAds = false, Benefits = "Годовой премиум", Cost = 99m };

        var admin = new User
        {
            Username = "admin",
            Email = "admin@kochetov.local",
            Role = "Admin",
            PswdHash = PasswordHasher.Hash("Admin123!"),
            Subscription = premium
        };
        var demo = new User
        {
            Username = "demo",
            Email = "demo@kochetov.local",
            Role = "User",
            PswdHash = PasswordHasher.Hash("Demo123!"),
            Subscription = free
        };

        var rock = new Genre { Name = "Rock" };
        var pop = new Genre { Name = "Pop" };
        var hip = new Genre { Name = "Hip-Hop" };

        var album1 = new Album { Name = "Greatest Hits", ReleaseDate = new DateOnly(2020, 5, 1), Genres = { rock, pop } };
        var album2 = new Album { Name = "The Dark Side of the Moon", ReleaseDate = new DateOnly(2022, 9, 15), Genres = { rock } };

        var alice = new Musician { Name = "Alice Cooper", MonthlyListeners = 1_500_000 };
        var bob = new Musician { Name = "Bob Marley", MonthlyListeners = 300_000 };
        var victor = new Musician { Name = "Viktor Tsoi", MonthlyListeners = 2_200_000 };

        var band = new Band { Name = "Nautilus Pompilius", MonthlyListeners = 900_000 };
        band.AddMember(bob);
        band.AddMember(victor);

        var t1 = new Track { Name = "Kazanova", Duration = TimeSpan.FromSeconds(215), ReleaseDate = new DateOnly(2020, 5, 1), Genre = rock, Album = album1, Musicians = { alice }, Bands = { band } };
        var t2 = new Track { Name = "Razluka", Duration = TimeSpan.FromSeconds(342), ReleaseDate = new DateOnly(2020, 5, 1), Genre = rock, Album = album1, Bands = { band } };
        var t3 = new Track { Name = "Nyet", Duration = TimeSpan.FromSeconds(190), ReleaseDate = new DateOnly(2022, 9, 15), Genre = hip, Album = album2, Musicians = { alice, victor } };
        var t4 = new Track { Name = "Mama Anarchia", Duration = TimeSpan.FromSeconds(260), ReleaseDate = new DateOnly(2022, 9, 15), Genre = rock, Album = album2, Musicians = { victor } };

        var pl = new Playlist { Name = "Для работы", User = demo };
        pl.AddTrack(t1); pl.AddTrack(t3); pl.AddTrack(t4);
        var pl2 = new Playlist { Name = "Рок-классика", User = admin };
        pl2.AddTrack(t1); pl2.AddTrack(t2);

        db.AddRange(free, premium, yearly, admin, demo, rock, pop, hip, album1, album2,
                    alice, bob, victor, band, t1, t2, t3, t4, pl, pl2);
        db.SaveChanges();
    }
}
