using System.Collections.Generic;

namespace LivePass.Services
{
    public static class FavoritesService
    {
        private static HashSet<int> _favoriteIds = new HashSet<int>();

        public static IReadOnlyCollection<int> AllIds => _favoriteIds;

        public static bool IsFavorite(int id) => _favoriteIds.Contains(id);

        public static void Toggle(int id)
        {
            if (_favoriteIds.Contains(id)) _favoriteIds.Remove(id);
            else _favoriteIds.Add(id);
        }
    }
}
