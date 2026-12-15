public static class Analytics
{
    //public static IAnalyticsService Service { get; private set; } = new FirebaseAnalyticsService();
    public static void SetService(IAnalyticsService service) => Service = service;
    public static IAnalyticsService Service { get; private set; } = new DebugAnalyticsService();
    //Analytics.SetService(new FirebaseAnalyticsService()); firebase Init callback içinde yap
}
