using Microsoft.Maui.ApplicationModel;

namespace PoliPrestamos.Services
{
    public static class NativeFeedbackService
    {
        public static void ShowToast(string mensaje)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
#if ANDROID
                var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                Android.Widget.Toast.MakeText(
                    context,
                    mensaje,
                    Android.Widget.ToastLength.Short
                )?.Show();
#endif
            });
        }
    }
}