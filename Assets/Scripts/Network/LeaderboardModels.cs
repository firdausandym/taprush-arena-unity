using System;
using System.Collections.Generic;

namespace TapRush.Network
{
    [Serializable]
    public class LeaderboardEntry
    {
        public string playerName;
        public int score;
    }

    [Serializable]
    public class LeaderboardPayload
    {
        public string title;
        public int body;
        public int userId = 1;
    }

    [Serializable]
    public class LeaderboardListWrapper
    {
        public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    }
}