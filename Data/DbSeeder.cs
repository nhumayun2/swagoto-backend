using Microsoft.EntityFrameworkCore;
using SwagotoPortfolio.Api.Models;
using SwagotoPortfolio.Api.Services;

namespace SwagotoPortfolio.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(PortfolioDbContext db, PasswordService passwordService)
    {
        if (!await db.AdminUsers.AnyAsync())
        {
            var (hash, salt) = passwordService.HashPassword("ChangeMe@2026!");
            db.AdminUsers.Add(new AdminUser
            {
                Username = "swagoto",
                DisplayName = "Swagoto Mahbub",
                Email = "mswagoto@gmail.com",
                PasswordHash = hash,
                Salt = salt,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        if (!await db.SiteProfiles.AnyAsync())
        {
            db.SiteProfiles.Add(new SiteProfile
            {
                FullName = "Swagoto Mahbub",
                RoleHeadline = "3D Animator • Film Director • Dhaka, Bangladesh",
                Tagline = "Crafting atmospheric Dhaka night cityscapes, volumetric storytelling, Ghibli-inspired cel worlds, and high-impact commercial 3D films.",
                Location = "Dhaka, Bangladesh",
                AvailabilityText = "Available for client works, commercial productions, collaboration & recruitment",
                ShowreelTitle = "Official Animation Showreel",
                ShowreelYearRange = "2021 — 2024",
                ShowreelRuntime = "01:36 • 24.00 FPS",
                ShowreelYoutubeId = "DvJAkQg5w1k",
                ShowreelThumbnailUrl = "https://static.wixstatic.com/media/6bcc0d_6867116d3e6d4618937ad9abd545d17b~mv2.jpg/v1/fill/w_1280,h_1333,al_c,q_85,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_6867116d3e6d4618937ad9abd545d17b~mv2.jpg",
                BioHeading = "An Electrical Engineer from Dhaka directing complete 3D worlds.",
                BioParagraph1 = "While earning my BSc in Electrical and Electronic Engineering, my passion for watching animated cinema grew into an obsession with directing it — starting with frame-by-frame motion graphics before diving deep into 3D filmmaking.",
                BioParagraph2 = "Over two years of dedicated creation in Blender, I taught myself every craft in the pipeline: modeling, rigging, sculpting, simulations, texturing, compositing, editing, and sound design — working toward directing animated short films, series, and commercial productions.",
                CvUrl = "https://f6aa2f1d-2160-4c45-aa5c-2b107f737278.filesusr.com/ugd/6bcc0d_23fe3b0494ec453d8dae724b0940e19c.pdf",
                Email = "mswagoto@gmail.com",
                Phone = "+880 1534-617348",
                YoutubeUrl = "https://youtube.com/@swagotomahbub",
                LinkedinUrl = "https://www.linkedin.com/in/swagoto/",
                FacebookUrl = "https://www.facebook.com/SwagotoMahbub/",
                DiscordUrl = "http://discordapp.com/users/234374707669893140",
                MarqueeItemsJson = DtoMapper.Serialize(new List<string>
                {
                    "Blender 3D",
                    "Cycles Volumetrics",
                    "Ghibli Cel Shading",
                    "Dhaka Metro",
                    "550K+ Views on \"এক | One\"",
                    "Solo Full-Pipeline",
                    "24.00 FPS Cinema"
                }),
                MetricsJson = DtoMapper.Serialize(new List<MetricItemDto>
                {
                    new("550K+", "Viral Views • \"এক | One\"", "#e63946"),
                    new("7.7K+", "Organic Shares", "#e8a849"),
                    new("10", "Completed 3D Films", "#f2efe9"),
                    new("100%", "Solo End-to-End Pipeline", "#f2efe9")
                }),
                BookingHeading = "Roll credits on your next 3D production.",
                BookingSubtext = "Available for client commissions, commercial product films, animated shorts, and full-time studio roles. Always open to talk cinema and 3D.",
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        if (!await db.Projects.AnyAsync())
        {
            db.Projects.AddRange(
                new ProjectItem
                {
                    Slug = "dhaka-metro",
                    Title = "Dhaka Metro",
                    Category = "Personal",
                    IsFeatured = true,
                    IsFlagship = true,
                    ShowInHero = true,
                    SortOrder = 1,
                    TypeLabel = "3D Animated Short Film",
                    ReleaseDateLabel = "January 2024",
                    Location = "Dhaka, Bangladesh",
                    LensMeta = "35MM ANAMORPHIC • f/1.4 • NIGHT RAIN",
                    AccentHex = "#e63946",
                    AccentRgb = "230, 57, 70",
                    AtmosphereType = "rain",
                    ThemeKey = "dhaka",
                    Summary = "A short film following how a rookie biker finds their way into the neon-lit Dhaka night racing scene.",
                    Description = "Ever wondered what unfolds on the streets of Dhaka at night?\nA short film based on how a rookie biker finds their way into the Dhaka racing scene.\n\nIt was my first story short film and features Dhaka city—balancing wet asphalt reflections, dynamic bike camera rigs, and cinematic color grading.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Photoshop", "Premiere Pro", "After Effects" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_8f429ba6ccb74523ab24c8bfb1c57022~mv2.jpg/v1/fit/w_505,h_284,q_90,enc_avif,quality_auto/6bcc0d_8f429ba6ccb74523ab24c8bfb1c57022~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_53db37623fcf40dfad397d9b4f118928~mv2.jpg/v1/fit/w_505,h_233,q_90,enc_avif,quality_auto/6bcc0d_53db37623fcf40dfad397d9b4f118928~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_d0438ef8c2db467a8d56954cd211e3e3~mv2.jpg/v1/fill/w_293,h_124,al_c,q_80,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_d0438ef8c2db467a8d56954cd211e3e3~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_1d5724ae14aa40cbba3e742146f1537d~mv2.jpg/v1/fill/w_1050,h_1080,q_90,enc_avif,quality_auto/6bcc0d_1d5724ae14aa40cbba3e742146f1537d~mv2.jpg"
                    }),
                    YoutubeId = "7VAmExk9AGk",
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "indefinite-wait",
                    Title = "Indefinite Wait",
                    Category = "Personal",
                    IsFeatured = true,
                    IsFlagship = true,
                    ShowInHero = true,
                    SortOrder = 2,
                    TypeLabel = "Volumetric 3D Short Film",
                    ReleaseDateLabel = "February 2023",
                    Location = "Dhaka, Bangladesh",
                    LensMeta = "50MM PRIME • f/2.0 • VOLUMETRIC FOG",
                    AccentHex = "#e8a849",
                    AccentRgb = "232, 168, 73",
                    AtmosphereType = "fog",
                    ThemeKey = "train",
                    Summary = "A local man waits beside an endless intercity train amidst misty volumetric station lighting.",
                    Description = "We all wait for something, someone, or some moment that will resolve everything; the indefinite wait.\n\nA local man staring towards an intercity train, not knowing what he is actually looking for. The carts of the train do not seem to end, making his wait indefinite.\n\nA deep dive into realistic environments with atmospheric volumetrics, character movements, and visual storytelling.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Volumetrics", "Character Animation" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_3572f394335847a2b56df7475641dad8~mv2.jpg/v1/fill/w_1280,h_1280,al_c,q_85,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_3572f394335847a2b56df7475641dad8~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_17a6a61214504696a340b6e4b24315a7~mv2.jpg/v1/fit/w_505,h_382,q_90,enc_avif,quality_auto/6bcc0d_17a6a61214504696a340b6e4b24315a7~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_2b104d076f854e58a4f6e7efe6dba8bd~mv2.jpg/v1/fit/w_505,h_264,q_90,enc_avif,quality_auto/6bcc0d_2b104d076f854e58a4f6e7efe6dba8bd~mv2.jpg"
                    }),
                    YoutubeId = "2X3q_BOrPzc",
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "ek-one",
                    Title = "এক | One",
                    Category = "Personal",
                    IsFeatured = false,
                    IsFlagship = true,
                    ShowInHero = true,
                    SortOrder = 3,
                    TypeLabel = "Symbolic 3D Film • 550K+ Views",
                    ReleaseDateLabel = "August 2024",
                    Location = "Dhaka, Bangladesh",
                    LensMeta = "28MM WIDE • f/1.8 • PROTEST ARCHIVE",
                    AccentHex = "#dc2626",
                    AccentRgb = "220, 38, 38",
                    AtmosphereType = "embers",
                    ThemeKey = "one",
                    Summary = "Created during the 2024 Reform Protest in Bangladesh — garnered 550K+ views and 7.7K+ shares.",
                    Description = "এখনই সময় \" ১ \" হওয়ার।\nTime to be united.\n\nThis animation was created during the 2024 Reform Protest in Bangladesh, honoring the martyrs and serving as a testament to unity. It garnered over 550k views and 7.7k shares on Facebook during the movement, inspiring thousands of people.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "After Effects", "Sound Design" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_59c844a57de84366933042334c3e6bd5~mv2.jpg/v1/fit/w_1440,h_735,q_90,enc_avif,quality_auto/6bcc0d_59c844a57de84366933042334c3e6bd5~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_96986c8f7a6f4950865ec9513f0ae161~mv2.jpg/v1/fit/w_480,h_270,q_90,enc_avif,quality_auto/6bcc0d_96986c8f7a6f4950865ec9513f0ae161~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_4ed4cbf054b744d48c4eaf2e38cc7f46~mv2.jpg/v1/fit/w_480,h_270,q_90,enc_avif,quality_auto/6bcc0d_4ed4cbf054b744d48c4eaf2e38cc7f46~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_f26ff4b04c2849d2b642554b33ac9b6b~mv2.jpg/v1/fit/w_480,h_270,q_90,enc_avif,quality_auto/6bcc0d_f26ff4b04c2849d2b642554b33ac9b6b~mv2.jpg"
                    }),
                    ExternalLink = "https://www.facebook.com/share/v/Dvdj59evzZyx99hY/",
                    ExternalLabel = "Watch Viral Post (550K+ Views)",
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "microtech-nardo-v2",
                    Title = "MicroTech Nardo V2",
                    Category = "Commercial",
                    IsFeatured = false,
                    IsFlagship = true,
                    ShowInHero = true,
                    SortOrder = 4,
                    TypeLabel = "Commercial Product Film",
                    ReleaseDateLabel = "February 2024",
                    Location = "Dhaka, Bangladesh",
                    LensMeta = "85MM MACRO • f/2.8 • STUDIO KEY",
                    AccentHex = "#60a5fa",
                    AccentRgb = "96, 165, 250",
                    AtmosphereType = "dust",
                    ThemeKey = "mouse",
                    Summary = "Sleek commercial product reveal and advertisement showcasing three hardware variants.",
                    Description = "\"MicroTech Nardo V2 — The all-new Nardo from MicroTech. Contains all the features you can ask for. Available in three variants.\"\n\nA studio-lit commercial product showcase, mechanical reveal, and advertisement built for portfolio demonstration.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Product Lighting", "After Effects" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_032ddce4e59c4443a519634ee0445186~mv2.jpg/v1/fill/w_278,h_160,al_c,q_80,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_032ddce4e59c4443a519634ee0445186~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_323bf1fa835847a7be84b33244c90cce~mv2.jpg/v1/fit/w_505,h_284,q_90,enc_avif,quality_auto/6bcc0d_323bf1fa835847a7be84b33244c90cce~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_d75550797a9c4e49a1333d9f529cc990~mv2.jpg/v1/fit/w_505,h_284,q_90,enc_avif,quality_auto/6bcc0d_d75550797a9c4e49a1333d9f529cc990~mv2.jpg"
                    }),
                    YoutubeId = "fH0Zkj6uDLw",
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "cozy-study-table",
                    Title = "Cozy Study Table",
                    Category = "Personal",
                    IsFeatured = true,
                    IsFlagship = false,
                    ShowInHero = true,
                    SortOrder = 5,
                    TypeLabel = "3D Toon • Ghibli Style",
                    ReleaseDateLabel = "September 2021",
                    Location = "Dhaka",
                    LensMeta = "40MM CEL • TOON SHADER • LINE ART",
                    AccentHex = "#eab308",
                    AccentRgb = "234, 179, 8",
                    AtmosphereType = "dust",
                    ThemeKey = "ghibli",
                    Summary = "Pandemic-era study desk rendered with Studio Ghibli-inspired cel shaders and line art.",
                    Description = "Cozy study table during the pandemic, when online classes were going on and we were stuck at home. Inspired by Studio Ghibli films, built using Blender toon shading and Grease Pencil line art.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Toon Shading", "Line Art" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_824f11079b214e0c960db256be93cff5~mv2.png/v1/fill/w_293,h_160,al_c,q_85,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_824f11079b214e0c960db256be93cff5~mv2.png",
                        "https://static.wixstatic.com/media/6bcc0d_87f3ba7561ef418abc9f3780d64787e4~mv2.png/v1/fit/w_505,h_494,q_90,enc_avif,quality_auto/6bcc0d_87f3ba7561ef418abc9f3780d64787e4~mv2.png"
                    }),
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "shadhinota",
                    Title = "স্বাধীনতা | Shadhinota",
                    Category = "Personal",
                    IsFeatured = false,
                    IsFlagship = false,
                    ShowInHero = false,
                    SortOrder = 6,
                    TypeLabel = "Realistic Environment • Glitch",
                    ReleaseDateLabel = "March 2023",
                    Location = "Dhaka",
                    ThemeKey = "shadhinota",
                    Summary = "A Dhaka street signboard flickering metaphorically from \"Independence\" to \"Dependence\".",
                    Description = "A random street of Dhaka city with a glitched signboard created for Independence Day. The sign reads \"Shadhinota (স্বাধীনতা)\" — Independence — before glitching into \"Odhinota (অধীনতা)\" — Dependence.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Shader Glitch", "Rain Sim" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_8959272242114f6fab4c87b5008eb7c3~mv2.jpg/v1/fill/w_1050,h_1080,q_90/6bcc0d_8959272242114f6fab4c87b5008eb7c3~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_989912f059ef47a182e3ad2f7621644a~mv2.jpg/v1/fit/w_505,h_227,q_90,enc_avif,quality_auto/6bcc0d_989912f059ef47a182e3ad2f7621644a~mv2.jpg"
                    }),
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "the-broken-stairway",
                    Title = "The Broken Stairway",
                    Category = "Personal",
                    IsFeatured = false,
                    IsFlagship = false,
                    ShowInHero = false,
                    SortOrder = 7,
                    TypeLabel = "Surreal Environment",
                    ReleaseDateLabel = "August 2024",
                    Location = "Dhaka",
                    ThemeKey = "stairway",
                    Summary = "A surreal desert stairway ascending toward mystery — an environment practice study.",
                    Description = "A stairway in the middle of the desert — legend has it that it leads to something great or something far worse. Many have tried to reach its top, but is everyone worthy of the climb?",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Terrain Sculpting", "Atmospherics" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_5ea5d85319d14307b9d2938c287fbe98~mv2.jpg/v1/fill/w_1050,h_1080,q_90,enc_avif,quality_auto/6bcc0d_5ea5d85319d14307b9d2938c287fbe98~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_47783a2439e6452183dfb7bdd3cbd2fa~mv2.jpg/v1/fit/w_505,h_213,q_90,enc_avif,quality_auto/6bcc0d_47783a2439e6452183dfb7bdd3cbd2fa~mv2.jpg"
                    }),
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "a-lone-robot",
                    Title = "A Lone Robot (H-Bot 048)",
                    Category = "Personal",
                    IsFeatured = false,
                    IsFlagship = false,
                    ShowInHero = false,
                    SortOrder = 8,
                    TypeLabel = "Character • Realistic Story",
                    ReleaseDateLabel = "May 2022",
                    Location = "Dhaka",
                    ThemeKey = "robot",
                    Summary = "An abandoned service robot wandering open fields, questioning whether its purpose was fulfilled.",
                    Description = "H-Bot 048: A robot abandoned after its services, wandering through open fields wondering if its purpose was ever fulfilled. Focused on realistic environment textures, robot rigging, and cinematic camera movement.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Rigging", "Texturing", "Camera" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_f1119362fc65477a97fb81b0c8e2a10c~mv2.jpg/v1/fill/w_1050,h_1080,q_90,enc_avif,quality_auto/6bcc0d_f1119362fc65477a97fb81b0c8e2a10c~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_d86d9077e7824e378b690de6078fa4c0~mv2.png/v1/fit/w_505,h_284,q_90,enc_avif,quality_auto/6bcc0d_d86d9077e7824e378b690de6078fa4c0~mv2.png"
                    }),
                    YoutubeId = "va8fut-t-kE",
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "mohakashjan-003",
                    Title = "মহাকাশযান ০০৩ | Mohakashjan 003",
                    Category = "Personal",
                    IsFeatured = false,
                    IsFlagship = false,
                    ShowInHero = false,
                    SortOrder = 9,
                    TypeLabel = "Cel-Shaded Sci-Fi Short",
                    ReleaseDateLabel = "August 2022",
                    Location = "Dhaka",
                    ThemeKey = "space",
                    Summary = "Spaceship 003 traversing stylized cel-shaded cosmos in search of habitable worlds.",
                    Description = "\"Mohakashjan (মহাকাশযান)\" is Bangla for Spaceship — the 3rd vessel of its kind searching for habitable planets. Built as a stylized cel-shaded / toon-outline exploration.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Cel Shading", "Outlines" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_1727a00fe1ae4676ac848e716a593e65~mv2.jpg/v1/fill/w_1050,h_1080,q_90,enc_avif,quality_auto/6bcc0d_1727a00fe1ae4676ac848e716a593e65~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_7800894fd9f84e64a8b3746484999bd5~mv2.jpg/v1/fit/w_505,h_284,q_90,enc_avif,quality_auto/6bcc0d_7800894fd9f84e64a8b3746484999bd5~mv2.jpg"
                    }),
                    IsPublished = true
                },
                new ProjectItem
                {
                    Slug = "purpose-of-a-flowerbot",
                    Title = "Purpose of a Flowerbot",
                    Category = "Personal",
                    IsFeatured = false,
                    IsFlagship = false,
                    ShowInHero = false,
                    SortOrder = 10,
                    TypeLabel = "Narrative 3D Animation",
                    ReleaseDateLabel = "May 2021",
                    Location = "Dhaka",
                    ThemeKey = "flowerbot",
                    Summary = "First long-form narrative animation about a routine Flowerbot facing an unexpected moment.",
                    Description = "In modern times, robots handle everyday routines. A single Flowerbot performs simple tasks daily — until one day it encounters an unusual circumstance. My first long-form story animation.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender", "Storyboarding", "Animation" }),
                    ImagesJson = DtoMapper.Serialize(new[]
                    {
                        "https://static.wixstatic.com/media/6bcc0d_62c8f1f4f7734affa563273e4b8c4ac3~mv2.jpg/v1/fill/w_1050,h_1080,q_90,enc_avif,quality_auto/6bcc0d_62c8f1f4f7734affa563273e4b8c4ac3~mv2.jpg",
                        "https://static.wixstatic.com/media/6bcc0d_4af3e9a7c61245f8ae878ac8ebb2d677~mv2.png/v1/fit/w_505,h_284,q_90,enc_avif,quality_auto/6bcc0d_4af3e9a7c61245f8ae878ac8ebb2d677~mv2.png"
                    }),
                    IsPublished = true
                }
            );
        }

        if (!await db.StoryboardActs.AnyAsync())
        {
            db.StoryboardActs.AddRange(
                new StoryboardAct
                {
                    SortOrder = 1,
                    ActNumber = "01.",
                    ShortLabel = "Model",
                    BadgeText = "ACT 01 // ASSET & SET BUILDING",
                    Title = "World & Asset Modeling",
                    Description = "Every film begins inside Blender viewport — sculpting Dhaka rooftops, railway tracks, motorcycles, robots, and commercial hardware from scratch with clean UV topology.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Blender Sub-D", "Sculpting", "Hard-Surface", "UV Layout" }),
                    IllustrationKey = "modeling"
                },
                new StoryboardAct
                {
                    SortOrder = 2,
                    ActNumber = "02.",
                    ShortLabel = "Rig & Sim",
                    BadgeText = "ACT 02 // MOTION & PHYSICS",
                    Title = "Rigging & Character Motion",
                    Description = "Building custom armatures, onion-skinning walk cycles, calibrating motorcycle camera rigs, and simulating rain droplets and cloth physics for grounded realism.",
                    ToolsJson = DtoMapper.Serialize(new[] { "IK/FK Armatures", "Keyframe Curves", "Rain & Cloth Sim", "Camera Rigging" }),
                    IllustrationKey = "rigging"
                },
                new StoryboardAct
                {
                    SortOrder = 3,
                    ActNumber = "03.",
                    ShortLabel = "Lighting",
                    BadgeText = "ACT 03 // ATMOSPHERE & LOOKDEV",
                    Title = "Lighting & Stylization",
                    Description = "Shifting seamlessly between moody Cycles volumetric fog and wet asphalt reflections for realistic drama, or Studio Ghibli cel-shading with Grease Pencil ink outlines.",
                    ToolsJson = DtoMapper.Serialize(new[] { "Cycles Volumetrics", "Toon / Cel Shaders", "Grease Pencil", "PBR Materials" }),
                    IllustrationKey = "lighting"
                },
                new StoryboardAct
                {
                    SortOrder = 4,
                    ActNumber = "04.",
                    ShortLabel = "Final Cut",
                    BadgeText = "ACT 04 // COMPOSITING & SOUND",
                    Title = "Color Grade & Sound Mix",
                    Description = "Finishing multi-pass renders in After Effects, cutting tight rhythmic edits in Premiere Pro, designing textures in Photoshop, and layering foley & music in Audacity.",
                    ToolsJson = DtoMapper.Serialize(new[] { "After Effects", "Premiere Pro", "Photoshop", "Audacity SFX" }),
                    IllustrationKey = "compositing"
                }
            );
        }

        if (!await db.CraftItems.AnyAsync())
        {
            db.CraftItems.AddRange(
                new CraftItem
                {
                    SortOrder = 1,
                    Title = "3D FILM DIRECTION",
                    ToolsText = "Storyboarding • Camera Blocking • Pacing",
                    PreviewImageUrl = "https://static.wixstatic.com/media/6bcc0d_8f429ba6ccb74523ab24c8bfb1c57022~mv2.jpg/v1/fit/w_505,h_284,q_90,enc_avif,quality_auto/6bcc0d_8f429ba6ccb74523ab24c8bfb1c57022~mv2.jpg",
                    PreviewCaption = "Dhaka Metro — Night Racing Short Film",
                    ThemeKey = "dhaka"
                },
                new CraftItem
                {
                    SortOrder = 2,
                    Title = "ENVIRONMENT & VOLUMETRICS",
                    ToolsText = "Rain • Mist • Realistic Dhaka Streets",
                    PreviewImageUrl = "https://static.wixstatic.com/media/6bcc0d_3572f394335847a2b56df7475641dad8~mv2.jpg/v1/fill/w_1280,h_1280,al_c,q_85,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_3572f394335847a2b56df7475641dad8~mv2.jpg",
                    PreviewCaption = "Indefinite Wait — Volumetric Station",
                    ThemeKey = "train"
                },
                new CraftItem
                {
                    SortOrder = 3,
                    Title = "GHIBLI TOON & CEL SHADING",
                    ToolsText = "Blender Toon Shaders • Grease Pencil",
                    PreviewImageUrl = "https://static.wixstatic.com/media/6bcc0d_824f11079b214e0c960db256be93cff5~mv2.png/v1/fill/w_293,h_160,al_c,q_85,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_824f11079b214e0c960db256be93cff5~mv2.png",
                    PreviewCaption = "Cozy Study Table — Anime Cel Study",
                    ThemeKey = "ghibli"
                },
                new CraftItem
                {
                    SortOrder = 4,
                    Title = "COMMERCIAL PRODUCT SPOTS",
                    ToolsText = "Studio Lighting • Variant Reveals • Motion Ads",
                    PreviewImageUrl = "https://static.wixstatic.com/media/6bcc0d_032ddce4e59c4443a519634ee0445186~mv2.jpg/v1/fill/w_278,h_160,al_c,q_80,usm_0.66_1.00_0.01,enc_avif,quality_auto/6bcc0d_032ddce4e59c4443a519634ee0445186~mv2.jpg",
                    PreviewCaption = "MicroTech Nardo V2 — Product Ad",
                    ThemeKey = "mouse"
                },
                new CraftItem
                {
                    SortOrder = 5,
                    Title = "RIGGING & SIMULATIONS",
                    ToolsText = "Character Rigs • Physics • Sculpting",
                    PreviewImageUrl = "https://static.wixstatic.com/media/6bcc0d_f1119362fc65477a97fb81b0c8e2a10c~mv2.jpg/v1/fill/w_1050,h_1080,q_90,enc_avif,quality_auto/6bcc0d_f1119362fc65477a97fb81b0c8e2a10c~mv2.jpg",
                    PreviewCaption = "H-Bot 048 — Rigged Robot Character",
                    ThemeKey = "robot"
                },
                new CraftItem
                {
                    SortOrder = 6,
                    Title = "COMPOSITING & SOUND DESIGN",
                    ToolsText = "After Effects • Premiere Pro • Photoshop • Audacity",
                    PreviewImageUrl = "https://static.wixstatic.com/media/6bcc0d_59c844a57de84366933042334c3e6bd5~mv2.jpg/v1/fit/w_1440,h_735,q_90,enc_avif,quality_auto/6bcc0d_59c844a57de84366933042334c3e6bd5~mv2.jpg",
                    PreviewCaption = "এক | One — 550K+ Views Post-Production",
                    ThemeKey = "one"
                }
            );
        }

        await db.SaveChangesAsync();
    }
}
