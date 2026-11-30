namespace App;

public sealed class Notification {
    static Notification() {
        // PushNotificationManager.Default.Register();
    }

    public static async void Initialize() {
        //if (PushNotificationManager.IsSupported()) {
        //    var channel = await PushNotificationManager.Default.CreateChannelAsync(Model.Constants.MsaAppId);
        //    Console.WriteLine($"Notification channel created: {channel.Channel.Uri}");
        //}
    }
}
