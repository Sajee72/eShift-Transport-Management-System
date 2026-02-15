using System.Collections.Generic;

public static class NotificationManager
{
    private static Dictionary<string, List<string>> notifications = new Dictionary<string, List<string>>();

    public static void AddNotification(string customerId, string message)
    {
        if (!notifications.ContainsKey(customerId))
        {
            notifications[customerId] = new List<string>();
        }
        notifications[customerId].Add(message);
    }

    public static List<string> GetNotifications(string customerId)
    {
        return notifications.ContainsKey(customerId) ? notifications[customerId] : new List<string>();
    }

    public static void ClearNotifications(string customerId)
    {
        if (notifications.ContainsKey(customerId))
        {
            notifications[customerId].Clear();
        }
    }


}
