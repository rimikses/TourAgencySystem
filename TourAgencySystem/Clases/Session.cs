namespace TourAgencySystem
{
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
        public static bool IsWorker => CurrentUser?.Role == UserRole.Worker;
        public static bool IsClient => CurrentUser?.Role == UserRole.Client;

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}