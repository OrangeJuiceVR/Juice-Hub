/*
 * Juice Hub
 * Portions Copyright (C) 2025–2026 Goldentrophy Software
 * Licensed under GNU GPL v3.0-or-later — see LICENSE and NOTICE.
 * This file is part of a derivative work; see NOTICE for attribution
 * and modification history. Do not remove this notice.
 */

namespace iiMenu
{
    public class PluginInfo
    {
        public const string GUID = "com.orangejuicevr.gorillatag.juicehub";
        public const string Name = "Juice Hub";
        public const string Description = "A Gorilla Tag mod menu.";
        public const string BuildTimestamp = "2026-12-07T04:00:00Z";
        public const string Version = "1.2.9";

        public const string BaseDirectory = "JuiceHub";
        public const string LegacyBaseDirectory = "iisStupidMenu"; // Juice Hub has no affiliation with nor endorsement by Goldentrophy Software or its name, "ii's Stupid Menu". this is purely a database migration path
        public const string ClientResourcePath = "iiMenu.Resources.Client";
        public const string ServerResourcePath = "https://raw.githubusercontent.com/OrangeJuiceVR/Juice-Hub/main/Resources/Server";

        public const string DiscordAppId = "";

        public const string DiscordLargeImageKey = "juicelogo";
        public const string DiscordSmallImageKeyOnline = "";
        public const string DiscordSmallImageKeyOffline = "";
        
        public const string Logo = @"
••  ┳┓  ┓       
┓┓  ┣┫┏┓┣┓┏┓┏┓┏┓
┗┗  ┛┗┗ ┗┛┗┛┛ ┛┗
                ";

        public static bool BetaBuild = false;
    }
}
